using System.Collections.Generic;
using Setting;
using UnityEngine;

public class AudioUnitSolvingBranch
{
	public AudioUnit AudioUnit;

	public ActiveAudioUnitState State;

	public List<AudioUnitSolvingBranch> Branches;

	public Vector3 Position;

	public AudioSpatialization AudioSpatialization;

	public AudioUserActionData UserData;

	public int CurrentSequenceContainerIndex;

	public AudioInstance AudioInstance;

	private int _numberOfTimeThisAudioUnitWasStarted;

	private int _randomLoopCount = -1;

	private int _randomContainerIndex = -1;

	private static Dictionary<ulong, ActiveAudioUnitRandomGrabBagData> _randomContainerGrabBagsDataByAudioUnitGUIDs = new Dictionary<ulong, ActiveAudioUnitRandomGrabBagData>();

	private float _randomStartDelay = -1f;

	private float _lastTimeGeneratedRandomDelay = -1f;

	public int StaticSwitchContainerIndex = -1;

	public bool Completed => State == ActiveAudioUnitState.Completed;

	public int LastSwitchContainerIndex { get; set; } = -1;

	public List<float> ActiveSwitchContainerTimers { get; set; }

	public bool HasPickedRandomVolume { get; set; }

	public float RandomVolumeIncrease { get; set; }

	public bool HasPickedRandomPitch { get; set; }

	public float RandomPitchIncrease { get; set; }

	public bool IsInRandomStartDelayPeriod()
	{
		if (_randomStartDelay == -1f)
		{
			if (!AudioUnit.Effects.HasFlag(AudioEffects.StartDelay) || AudioUnit.StartDelay == null)
			{
				return false;
			}
			_lastTimeGeneratedRandomDelay = Time.unscaledTime;
			_randomStartDelay = Random.Range(AudioUnit.StartDelay.RandomDelayMin, AudioUnit.StartDelay.RandomDelayMax);
		}
		return Time.unscaledTime - _lastTimeGeneratedRandomDelay < _randomStartDelay;
	}

	public void Start()
	{
		_numberOfTimeThisAudioUnitWasStarted++;
		State = ActiveAudioUnitState.Playing;
		if (AudioUnit.Type == AudioUnitType.SwitchContainer)
		{
			StaticSwitchContainerIndex = GetCurrentSwitchContainerIndex();
		}
		if (AudioUnit.Effects.HasFlag(AudioEffects.PlayRestriction) || AudioUnit.Type == AudioUnitType.SwitchContainer)
		{
			AudioManager.Instance.LastPlayedData[AudioUnit.GUID] = new AudioUserActionData
			{
				UnscaledTime = Time.unscaledTime,
				Float = ((UserData == null) ? 0f : UserData.Float),
				Vector2 = ((UserData == null) ? default(Vector2) : UserData.Vector2),
				Vector3 = ((UserData == null) ? default(Vector3) : UserData.Vector3)
			};
		}
	}

	public void End(bool allowAttemptToLoop = true)
	{
		if (allowAttemptToLoop && AttemptToLoop())
		{
			State = ActiveAudioUnitState.ReadyToPlay;
		}
		else
		{
			State = ActiveAudioUnitState.Completed;
		}
		Branches = null;
		CurrentSequenceContainerIndex = 0;
		_randomContainerIndex = -1;
		StaticSwitchContainerIndex = -1;
		LastSwitchContainerIndex = -1;
		if (ActiveSwitchContainerTimers != null)
		{
			ActiveSwitchContainerTimers.Clear();
		}
		HasPickedRandomVolume = false;
		HasPickedRandomPitch = false;
		_randomStartDelay = -1f;
		_lastTimeGeneratedRandomDelay = -1f;
	}

	public int GetRandomLoopCount(int min, int max)
	{
		if (_randomLoopCount == -1)
		{
			_randomLoopCount = Random.Range(min, max);
		}
		return _randomLoopCount;
	}

	public int GetRandomContainerIndex()
	{
		if (_randomContainerIndex == -1)
		{
			if (AudioUnit.RandomMode == RandomContainerMode.SimpleRandom)
			{
				_randomContainerIndex = Random.Range(0, Branches.Count);
			}
			else if (AudioUnit.RandomMode == RandomContainerMode.DrawFromBag)
			{
				ActiveAudioUnitRandomGrabBagData activeAudioUnitRandomGrabBagData = null;
				if (_randomContainerGrabBagsDataByAudioUnitGUIDs.ContainsKey(AudioUnit.GUID))
				{
					activeAudioUnitRandomGrabBagData = _randomContainerGrabBagsDataByAudioUnitGUIDs[AudioUnit.GUID];
				}
				else
				{
					activeAudioUnitRandomGrabBagData = new ActiveAudioUnitRandomGrabBagData();
					_randomContainerGrabBagsDataByAudioUnitGUIDs.Add(AudioUnit.GUID, activeAudioUnitRandomGrabBagData);
				}
				if (activeAudioUnitRandomGrabBagData.RandomContainerIndexesInBag.Count == 0)
				{
					for (int i = 0; i < Branches.Count; i++)
					{
						activeAudioUnitRandomGrabBagData.RandomContainerIndexesInBag.Add(i);
					}
				}
				int num = Mathf.Clamp(AudioUnit.MinimumIntervalBeforeRepetition, 0, Branches.Count - 1);
				int num2 = 0;
				foreach (int item in activeAudioUnitRandomGrabBagData.RandomContainerIndexesInBag)
				{
					if (!activeAudioUnitRandomGrabBagData.LastPlayedAudioUnits.Contains(Branches[item].AudioUnit.GUID))
					{
						num2++;
					}
				}
				int num3 = Random.Range(0, num2);
				int num4 = 0;
				foreach (int item2 in activeAudioUnitRandomGrabBagData.RandomContainerIndexesInBag)
				{
					if (!activeAudioUnitRandomGrabBagData.LastPlayedAudioUnits.Contains(Branches[item2].AudioUnit.GUID))
					{
						if (num4 == num3)
						{
							_randomContainerIndex = item2;
							break;
						}
						num4++;
					}
				}
				if (_randomContainerIndex == -1)
				{
					Debug.LogError("Should not happen");
				}
				else
				{
					activeAudioUnitRandomGrabBagData.RandomContainerIndexesInBag.Remove(_randomContainerIndex);
					activeAudioUnitRandomGrabBagData.LastPlayedAudioUnits.Add(Branches[_randomContainerIndex].AudioUnit.GUID);
					while (activeAudioUnitRandomGrabBagData.LastPlayedAudioUnits.Count > num)
					{
						activeAudioUnitRandomGrabBagData.LastPlayedAudioUnits.RemoveAt(0);
					}
				}
			}
		}
		return _randomContainerIndex;
	}

	public int GetCurrentSwitchContainerIndex()
	{
		int num = -1;
		if (Branches.Count == 0)
		{
			num = -1;
		}
		else if (AudioUnit.SwitchCondition == AudioVariableTypes.GameMode)
		{
			AudioSystemGameMode audioSystemGameMode = PlayerManager.Instance.Players[0].AudioSystemGameMode;
			for (int i = 0; i < AudioUnit.SwitchConditionGameModes.Length; i++)
			{
				if (audioSystemGameMode.HasFlag((AudioSystemGameMode)AudioUnit.SwitchConditionGameModes[i]))
				{
					num = i;
				}
			}
		}
		else if (AudioUnit.SwitchCondition == AudioVariableTypes.AudioMaterial)
		{
			ulong num2 = 0uL;
			if (UserData != null)
			{
				num2 = UserData.AudioMaterial;
			}
			if (num2 == 0L)
			{
				num2 = Settings.Get<Audio>().DefaultAudioMaterial;
			}
			for (int j = 0; j < AudioUnit.SwitchConditionAudioMaterials.Length; j++)
			{
				if (AudioUnit.SwitchConditionAudioMaterials[j] == num2)
				{
					num = j;
				}
			}
		}
		else if (AudioUnit.SwitchCondition == AudioVariableTypes.AudioEquipment)
		{
			List<ulong> list = new List<ulong>();
			if (UserData != null)
			{
				list = UserData.AudioEquipments;
			}
			for (int k = 0; k < AudioUnit.SwitchConditionAudioEquipments.Length; k++)
			{
				if (list.Contains(AudioUnit.SwitchConditionAudioEquipments[k]))
				{
					num = k;
				}
			}
		}
		else if (AudioUnit.SwitchCondition == AudioVariableTypes.ContextRequirement)
		{
			ContextData data = default(ContextData);
			for (int l = 0; l < AudioUnit.ContextRequirement.Length; l++)
			{
				if (ContextEvaluationManager.Instance.Evaluate(AudioUnit.ContextRequirement[l], data))
				{
					num = l;
					break;
				}
			}
		}
		else
		{
			float num3 = 0f;
			if (AudioUnit.SwitchCondition == AudioVariableTypes.TimeSinceLastPlayed)
			{
				num3 = (AudioManager.Instance.LastPlayedData.ContainsKey(AudioUnit.GUID) ? (Time.unscaledTime - AudioManager.Instance.LastPlayedData[AudioUnit.GUID].UnscaledTime) : 0f);
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.Float)
			{
				num3 = ((UserData == null) ? 0f : UserData.Float);
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.Float2)
			{
				num3 = ((UserData == null) ? 0f : UserData.Float2);
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.DayNightRatio)
			{
				num3 = ParaTime.DayNightRatio;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.HourOfDay)
			{
				num3 = ParaTime.MinutesOfDay / 60f;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.CameraZoomRatio)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemCameraZoomRatio;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.CameraZoomDistance)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemCameraZoomDistance;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.IsInsideHouse)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemCameraIsInsideHouse;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.TimeSpeed)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemTimeSpeed;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.DiegeticTransitionInStoryboards)
			{
				num3 = StoryboardManager.Instance.CurrentlyPlayingStoryboardSpatialBlendForAudioDiegeticTransition;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.CameraPositionX)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemCameraPositionX;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.CameraPositionZ)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemCameraPositionZ;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.IsMouseCursorMoving)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemIsMouseCursorMoving;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.MouseCursorSpeed)
			{
				num3 = PlayerManager.Instance.Players[0].AudioSystemMouseCursorSpeed;
			}
			else if (AudioUnit.SwitchCondition == AudioVariableTypes.MouseCursorXPositionRatio)
			{
				num3 = PlayerManager.Instance.Players[0].MouseCursorXPositionRatio;
			}
			else
			{
				if (AudioUnit.SwitchCondition != AudioVariableTypes.MouseCursorYPositionRatio)
				{
					return -1;
				}
				num3 = PlayerManager.Instance.Players[0].MouseCursorYPositionRatio;
			}
			for (int num4 = AudioUnit.SwitchRanges.Length - 1; num4 >= 0; num4--)
			{
				FloatAndGuid floatAndGuid = AudioUnit.SwitchRanges[num4];
				if (num3 >= (float)floatAndGuid)
				{
					num = num4;
					break;
				}
			}
		}
		if (num >= 0 && num < Branches.Count)
		{
			return num;
		}
		return -1;
	}

	public bool AttemptToLoop()
	{
		if (!AudioUnit.Effects.HasFlag(AudioEffects.Loop) || AudioUnit.Loop == null || AudioUnit.Loop.LoopType == AudioLoopType.DoNotLoop)
		{
			return false;
		}
		if (AudioUnit.Loop.LoopType == AudioLoopType.FixedLoopCount)
		{
			return _numberOfTimeThisAudioUnitWasStarted < AudioUnit.Loop.LoopCount;
		}
		if (AudioUnit.Loop.LoopType == AudioLoopType.RandomLoopCount)
		{
			return _numberOfTimeThisAudioUnitWasStarted < GetRandomLoopCount(AudioUnit.Loop.MinLoopCount, AudioUnit.Loop.MaxLoopCount + 1);
		}
		if (AudioUnit.Loop.LoopType == AudioLoopType.LoopForever)
		{
			return true;
		}
		return false;
	}
}
