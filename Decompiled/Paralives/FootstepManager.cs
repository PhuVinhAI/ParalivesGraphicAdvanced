using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Setting;
using UnityEngine;

public sealed class FootstepManager
{
	private static readonly Lazy<FootstepManager> _lazy = new Lazy<FootstepManager>(() => new FootstepManager());

	private const string FOOTSTEPPREFIX = "FoleyFootstepsAdult";

	private Regex _regexPattern = new Regex("(?<=FoleyFootstepsAdult)([A-Za-z]+)(?=_)");

	private Dictionary<string, ulong> _audioUnitReference = new Dictionary<string, ulong>();

	public static FootstepManager Instance => _lazy.Value;

	public Dictionary<ulong, Dictionary<(ulong audioEquipment, ulong audioMaterial), List<ulong>>> AllFootstepAudioAssets { get; private set; } = new Dictionary<ulong, Dictionary<(ulong, ulong), List<ulong>>>();

	private FootstepManager()
	{
		AudioUnit[] audioContainers = Settings.Get<Audio>().AudioContainers;
		foreach (AudioUnit audioUnit in audioContainers)
		{
			if (audioUnit.Type == AudioUnitType.Footstep)
			{
				string key = audioUnit.DisplayName.Remove(0, "FoleyFootstepsAdult".Length);
				if (!_audioUnitReference.ContainsKey(key))
				{
					_audioUnitReference[key] = audioUnit.GUID;
				}
				if (!AllFootstepAudioAssets.ContainsKey(audioUnit.GUID))
				{
					AllFootstepAudioAssets[audioUnit.GUID] = new Dictionary<(ulong, ulong), List<ulong>>();
				}
			}
		}
	}

	public void RefreshFootstepAudioList()
	{
		foreach (Dictionary<(ulong, ulong), List<ulong>> value in AllFootstepAudioAssets.Values)
		{
			value.Clear();
		}
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetAudio>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			RegisterFootstepAudioAsset(assetsOfType.Item1[i]);
		}
	}

	private void RegisterFootstepAudioAsset(AssetData asset)
	{
		if (!(asset is AssetAudio) || !asset.FileNameNoExtension.Contains("FoleyFootstepsAdult"))
		{
			return;
		}
		Match match = _regexPattern.Match(asset.FileNameNoExtension);
		if (!match.Success)
		{
			return;
		}
		string value = match.Value;
		if (!_audioUnitReference.ContainsKey(value))
		{
			Debug.LogError(value + " was not found in the dictionary from " + asset.FileNameNoExtension);
			return;
		}
		ulong key = _audioUnitReference[value];
		if (!AllFootstepAudioAssets.ContainsKey(key))
		{
			AllFootstepAudioAssets[key] = new Dictionary<(ulong, ulong), List<ulong>>();
		}
		string[] array = asset.FileNameNoExtension.Split('_');
		if (array.Length < 2)
		{
			return;
		}
		string text = array[1];
		string text2 = string.Empty;
		if (array.Length > 2)
		{
			text2 = array[2];
		}
		Audio audio = Settings.Get<Audio>();
		ulong item = 0uL;
		AudioEquipment[] audioEquipments = audio.AudioEquipments;
		foreach (AudioEquipment audioEquipment in audioEquipments)
		{
			if (audioEquipment.DisplayName == text)
			{
				item = audioEquipment.GUID;
				break;
			}
		}
		ulong item2 = 0uL;
		AudioMaterial[] audioMaterials = audio.AudioMaterials;
		foreach (AudioMaterial audioMaterial in audioMaterials)
		{
			if (audioMaterial.DisplayName == text2)
			{
				item2 = audioMaterial.GUID;
				break;
			}
		}
		if (!AllFootstepAudioAssets[key].ContainsKey((item, item2)))
		{
			AllFootstepAudioAssets[key][(item, item2)] = new List<ulong>();
		}
		AllFootstepAudioAssets[key][(item, item2)].Add(asset.GUID);
	}

	public ulong GetFootstepAudioAssetToPlay(ulong audioUnitGUID, AudioUserActionData userData)
	{
		if (userData == null)
		{
			return 0uL;
		}
		ulong item = ((userData.AudioEquipments.Count > 0) ? userData.AudioEquipments[0] : 0);
		ulong audioMaterial = userData.AudioMaterial;
		if (!AllFootstepAudioAssets.ContainsKey(audioUnitGUID) || !AllFootstepAudioAssets[audioUnitGUID].ContainsKey((item, audioMaterial)))
		{
			return 0uL;
		}
		List<ulong> list = AllFootstepAudioAssets[audioUnitGUID][(item, audioMaterial)];
		if (list == null || list.Count == 0)
		{
			return 0uL;
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}
}
