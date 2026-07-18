using System.Collections.Generic;
using System.Diagnostics;
using Setting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
	private List<AudioInstance> _activeAudioInstance = new List<AudioInstance>();

	private int _instanceCount;

	private int _audioUnitPlayedCount;

	public static AudioManager Instance { get; set; }

	public List<ActiveAudioUnit> ActiveAudioUnits { get; set; } = new List<ActiveAudioUnit>();

	public List<AudioInstance> ActiveAudioInstance => _activeAudioInstance;

	public Dictionary<ulong, AudioUserActionData> LastPlayedData { get; set; } = new Dictionary<ulong, AudioUserActionData>();

	public List<AudioUnitLog> AudioUnitLogs { get; set; } = new List<AudioUnitLog>();

	public Dictionary<ulong, AudioChannelDuckingData> ChannelDuckingData { get; set; } = new Dictionary<ulong, AudioChannelDuckingData>();

	private void Awake()
	{
		Instance = this;
	}

	public void Play(ulong rootAudioUnitToPlay, AudioUserActionData audioUserActionData = null)
	{
		Play(GetAudioUnitByGUID(rootAudioUnitToPlay), audioUserActionData);
	}

	public void Play(AudioUnit rootAudioUnitToPlay, AudioUserActionData audioUserActionData = null)
	{
		PlayAt(rootAudioUnitToPlay, Vector3.zero, audioUserActionData, null, 0uL);
	}

	public void PlayAt(ulong rootAudioUnitToPlay, Vector3 position, AudioUserActionData audioUserActionData = null, ItemObjectRoot item = null, ulong instanceGUID = 0uL)
	{
		PlayAt(GetAudioUnitByGUID(rootAudioUnitToPlay), position, audioUserActionData, item, instanceGUID);
	}

	public void PlayAt(AudioUnit rootAudioUnitToPlay, Vector3 position, AudioUserActionData audioUserActionData = null, ItemObjectRoot item = null, ulong instanceGUID = 0uL)
	{
		if (rootAudioUnitToPlay == null)
		{
			return;
		}
		AudioChannel audioChannel = null;
		AudioChannel[] audioChannels = Settings.Get<Audio>().AudioChannels;
		foreach (AudioChannel audioChannel2 in audioChannels)
		{
			if (rootAudioUnitToPlay.DisplayName.StartsWith(audioChannel2.PrefixToDetect))
			{
				audioChannel = audioChannel2;
			}
		}
		AudioSpatialization audioSpatialization = null;
		CanPlayIfTooFar canPlayIfTooFar;
		int num;
		object obj;
		if (position != default(Vector3))
		{
			audioSpatialization = Settings.Get<Audio>().DefaultAudioSpatialization;
			if (audioChannel != null && audioChannel.HasCustomSpatialization)
			{
				audioSpatialization = audioChannel.AudioSpatialization;
			}
			canPlayIfTooFar = rootAudioUnitToPlay.CanPlayIfTooFar;
			if (rootAudioUnitToPlay.Effects.HasFlag(AudioEffects.CopyEffectsFromOtherAudioUnit))
			{
				num = ((rootAudioUnitToPlay.CopyEffects != null) ? 1 : 0);
				if (num != 0)
				{
					obj = GetAudioUnitByGUID(rootAudioUnitToPlay.CopyEffects.AudioUnitToCopyEffectsFrom);
					goto IL_00bc;
				}
			}
			else
			{
				num = 0;
			}
			obj = null;
			goto IL_00bc;
		}
		goto IL_00fe;
		IL_00fe:
		ActiveAudioUnit item2 = new ActiveAudioUnit(rootAudioUnitToPlay, position, audioSpatialization, audioUserActionData, audioChannel, _audioUnitPlayedCount++, item, instanceGUID);
		ActiveAudioUnits.Add(item2);
		return;
		IL_00bc:
		AudioUnit audioUnit = (AudioUnit)obj;
		if (num != 0 && audioUnit != null)
		{
			canPlayIfTooFar = audioUnit.CanPlayIfTooFar;
		}
		if (canPlayIfTooFar == CanPlayIfTooFar.No && Vector3.Distance(PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.transform.position, position) > audioSpatialization.MaxDistance)
		{
			return;
		}
		goto IL_00fe;
	}

	public void Stop(ulong rootAudioUnitToStop)
	{
		for (int i = 0; i < ActiveAudioUnits.Count; i++)
		{
			ActiveAudioUnit activeAudioUnit = ActiveAudioUnits[i];
			if (activeAudioUnit.RootBranch.AudioUnit.GUID == rootAudioUnitToStop)
			{
				Stop(activeAudioUnit);
				ActiveAudioUnits.RemoveAt(i);
				i--;
			}
		}
	}

	public void Stop(ulong rootAudioUnitToStop, ulong instanceGUID)
	{
		for (int i = 0; i < ActiveAudioUnits.Count; i++)
		{
			ActiveAudioUnit activeAudioUnit = ActiveAudioUnits[i];
			if (activeAudioUnit.RootBranch.AudioUnit.GUID == rootAudioUnitToStop && activeAudioUnit.InstanceGUID == instanceGUID)
			{
				Stop(activeAudioUnit);
				ActiveAudioUnits.RemoveAt(i);
				i--;
			}
		}
	}

	public void StopAll()
	{
		int num;
		for (num = 0; num < ActiveAudioUnits.Count; num++)
		{
			ActiveAudioUnit activeAudioUnitToStop = ActiveAudioUnits[num];
			Stop(activeAudioUnitToStop);
			ActiveAudioUnits.RemoveAt(num);
			num--;
		}
	}

	public ActiveAudioUnit Stop(ActiveAudioUnit activeAudioUnitToStop)
	{
		ActiveAudioUnit result = null;
		foreach (ActiveAudioUnit activeAudioUnit in ActiveAudioUnits)
		{
			if (activeAudioUnit == activeAudioUnitToStop)
			{
				TerminateBranches(activeAudioUnit.RootBranch.Branches);
				if (activeAudioUnit.RootBranch.AudioInstance != null)
				{
					TerminateAndPoolAudioInstance(activeAudioUnit.RootBranch.AudioInstance);
				}
				activeAudioUnit.RootBranch.State = ActiveAudioUnitState.Ended;
				result = activeAudioUnit;
			}
		}
		return result;
	}

	public bool IsPlaying(ulong rootAudioUnit)
	{
		return IsPlaying(GetActiveAudioUnitByGUID(rootAudioUnit));
	}

	public bool IsPlaying(ActiveAudioUnit activeAudioUnit)
	{
		if (activeAudioUnit == null || activeAudioUnit.RootBranch == null || activeAudioUnit.RootBranch.AudioInstance == null)
		{
			return false;
		}
		return activeAudioUnit.RootBranch.AudioInstance.IsPlaying;
	}

	public void ClearActiveAudiosWithItem()
	{
		for (int num = ActiveAudioUnits.Count - 1; num >= 0; num--)
		{
			ActiveAudioUnit activeAudioUnit = ActiveAudioUnits[num];
			if (activeAudioUnit.UsesItem)
			{
				Stop(activeAudioUnit);
				ActiveAudioUnits.Remove(activeAudioUnit);
			}
		}
	}

	public AudioUnit GetAudioUnitByGUID(ulong guid, bool searchChildren = false)
	{
		AudioUnit[] audioContainers = Settings.Get<Audio>().AudioContainers;
		foreach (AudioUnit audioUnit in audioContainers)
		{
			if (audioUnit.GUID == guid)
			{
				return audioUnit;
			}
			if (searchChildren)
			{
				AudioUnit audioUnit2 = SearchChildren(audioUnit, guid);
				if (audioUnit2 != null)
				{
					return audioUnit2;
				}
			}
		}
		return null;
		static AudioUnit SearchChildren(AudioUnit currentAudioUnit, ulong num)
		{
			if (currentAudioUnit.Type == AudioUnitType.Single)
			{
				return null;
			}
			if (currentAudioUnit.Container != null)
			{
				AudioUnit[] container = currentAudioUnit.Container;
				foreach (AudioUnit audioUnit3 in container)
				{
					if (audioUnit3.GUID == num)
					{
						return audioUnit3;
					}
					AudioUnit audioUnit4 = SearchChildren(audioUnit3, num);
					if (audioUnit4 != null)
					{
						return audioUnit4;
					}
				}
			}
			return null;
		}
	}

	public ActiveAudioUnit GetActiveAudioUnitByGUID(ulong guid)
	{
		foreach (ActiveAudioUnit activeAudioUnit in ActiveAudioUnits)
		{
			if (activeAudioUnit.RootBranch.AudioUnit.GUID == guid)
			{
				return activeAudioUnit;
			}
		}
		return null;
	}

	public AudioChannel GetAudioChannelByGUID(ulong guid)
	{
		AudioChannel[] audioChannels = Settings.Get<Audio>().AudioChannels;
		foreach (AudioChannel audioChannel in audioChannels)
		{
			if (audioChannel.GUID == guid)
			{
				return audioChannel;
			}
		}
		return null;
	}

	public AudioInstance CreateAudioInstance(AudioUnit audioUnit, int activeAudioUnitInstanceID, ulong assetAudioToPlay, ulong rootGUID)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AudioInstance audioInstance = null;
		audioInstance = AudioInstance.Instantiate(base.transform, ref _instanceCount);
		_activeAudioInstance.Add(audioInstance);
		audioInstance.Init(audioUnit, activeAudioUnitInstanceID, assetAudioToPlay, rootGUID);
		stopwatch.Stop();
		AssetAudio assetOfType = AssetManager.Instance.GetAssetOfType<AssetAudio>(assetAudioToPlay);
		if (assetOfType != null && stopwatch.ElapsedMilliseconds >= Settings.Get<Audio>().MSThreshold && Settings.Get<Audio>().LogAudioTime)
		{
			Logging.Log($"<color=#6c88c4>{assetOfType.FileName}</color> str: <color=#FFBF65>{assetOfType.StreamAudio}</color> - time: <color=#FF5768>{stopwatch.ElapsedMilliseconds}</color> ms", "CreateAudioInstance", 249, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MusicAndAudio\\AudioManager.cs");
		}
		return audioInstance;
	}

	public void TerminateBranches(List<AudioUnitSolvingBranch> branches)
	{
		if (branches == null)
		{
			return;
		}
		for (int num = branches.Count - 1; num >= 0; num--)
		{
			if (branches[num].Branches != null)
			{
				TerminateBranches(branches[num].Branches);
			}
			else if (branches[num].AudioInstance != null)
			{
				TerminateAndPoolAudioInstance(branches[num].AudioInstance);
			}
		}
	}

	public void TerminateAndPoolAudioInstance(AudioInstance audioInstance)
	{
		if (!(audioInstance == null))
		{
			_activeAudioInstance.Remove(audioInstance);
			Object.Destroy(audioInstance.gameObject);
		}
	}

	public void SetAudioSystemGameMode(Player player, AudioSystemGameMode gameModeToSet, bool newValue)
	{
		if (newValue)
		{
			player.AudioSystemGameMode |= gameModeToSet;
		}
		else
		{
			player.AudioSystemGameMode &= ~gameModeToSet;
		}
	}

	public AudioUnit GetCurrentlyPlayingMusicAudioUnit()
	{
		foreach (AudioInstance item in ActiveAudioInstance)
		{
			AudioUnit audioUnitByGUID = GetAudioUnitByGUID(item.RootGUID);
			if (audioUnitByGUID != null && audioUnitByGUID.DisplayName.StartsWith("Music"))
			{
				return item.AudioUnit;
			}
		}
		return null;
	}

	public void SkipToNextMusicTrack()
	{
		foreach (AudioInstance item in ActiveAudioInstance)
		{
			AudioUnit audioUnitByGUID = GetAudioUnitByGUID(item.RootGUID);
			if (audioUnitByGUID.DisplayName.StartsWith("Music"))
			{
				audioUnitByGUID.GUID.Stop();
				audioUnitByGUID.GUID.Play();
				break;
			}
		}
	}

	public void DuckChannel(ulong channelGUID, ulong uniqueDuckingSourceID, float volumeChangeInDecibels)
	{
		if (channelGUID == 0L && GetAudioChannelByGUID(channelGUID) == null)
		{
			return;
		}
		AudioChannelDuckingData audioChannelDuckingData = (ChannelDuckingData.ContainsKey(channelGUID) ? ChannelDuckingData[channelGUID] : null);
		if (audioChannelDuckingData == null)
		{
			audioChannelDuckingData = new AudioChannelDuckingData();
			ChannelDuckingData.Add(channelGUID, audioChannelDuckingData);
		}
		bool flag = false;
		for (int i = 0; i < audioChannelDuckingData.DuckingSources.Count; i++)
		{
			if (audioChannelDuckingData.DuckingSources[i].uniqueSourceID == uniqueDuckingSourceID)
			{
				audioChannelDuckingData.DuckingSources[i] = (uniqueDuckingSourceID, Time.frameCount, volumeChangeInDecibels);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			audioChannelDuckingData.DuckingSources.Add((uniqueDuckingSourceID, Time.frameCount, volumeChangeInDecibels));
		}
	}

	public void LogAudioUnitAsCurrentlyPlaying(int instanceID, ulong audioUnit)
	{
		for (int num = AudioUnitLogs.Count - 1; num >= 0; num--)
		{
			AudioUnitLog audioUnitLog = AudioUnitLogs[num];
			if (audioUnitLog.InstanceID == instanceID)
			{
				audioUnitLog.EndTime = Time.unscaledTime;
				return;
			}
		}
		AudioUnitLogs.Add(new AudioUnitLog
		{
			InstanceID = instanceID,
			AudioUnitGUID = audioUnit,
			StartTime = Time.unscaledTime,
			EndTime = Time.unscaledTime
		});
	}

	public void LogAudioSoundAsCurrentlyPlaying(int audioUnitInstanceID, ulong soundUniqueID, ulong audioAssetGUID)
	{
		AudioUnitLog audioUnitLog = null;
		for (int num = AudioUnitLogs.Count - 1; num >= 0; num--)
		{
			AudioUnitLog audioUnitLog2 = AudioUnitLogs[num];
			if (audioUnitLog2.InstanceID == audioUnitInstanceID)
			{
				audioUnitLog = audioUnitLog2;
				break;
			}
		}
		if (audioUnitLog == null)
		{
			return;
		}
		for (int num2 = audioUnitLog.Sounds.Count - 1; num2 >= 0; num2--)
		{
			AudioSoundLog audioSoundLog = audioUnitLog.Sounds[num2];
			if (audioSoundLog.UniqueID == soundUniqueID)
			{
				audioSoundLog.EndTime = Time.unscaledTime;
				audioSoundLog.AudioAssetGUID = audioAssetGUID;
				return;
			}
		}
		audioUnitLog.Sounds.Add(new AudioSoundLog
		{
			UniqueID = soundUniqueID,
			StartTime = Time.unscaledTime,
			EndTime = Time.unscaledTime,
			AudioAssetGUID = audioAssetGUID
		});
	}
}
