using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class VoiceOverManager
{
	private static readonly Lazy<VoiceOverManager> _lazy = new Lazy<VoiceOverManager>(() => new VoiceOverManager());

	public static VoiceOverManager Instance => _lazy.Value;

	public Dictionary<(string animationName, int actorIdentifier), List<ulong>> AllVoiceOverAudioAssets { get; private set; } = new Dictionary<(string, int), List<ulong>>();

	private VoiceOverManager()
	{
	}

	public void RefreshVoiceOverAudioList()
	{
		AllVoiceOverAudioAssets.Clear();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetAudio>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			RegisterVoiceOverAudioAsset(assetsOfType.Item1[i]);
		}
	}

	private void RegisterVoiceOverAudioAsset(AssetData asset)
	{
		if (!(asset is AssetAudio) || !asset.FileNameNoExtension.CustomStartsWith("VO_"))
		{
			return;
		}
		string[] array = asset.FileNameNoExtension.Split('_');
		if (array.Length < 3 || !int.TryParse(array[2].Replace("Actor", ""), out var result))
		{
			return;
		}
		string empty = string.Empty;
		if (array[1].Length > 0)
		{
			empty = array[1];
			if (!AllVoiceOverAudioAssets.ContainsKey((empty, result)))
			{
				AllVoiceOverAudioAssets[(empty, result)] = new List<ulong>();
			}
			AllVoiceOverAudioAssets[(empty, result)].Add(asset.GUID);
		}
	}

	public Actor GetCharacterVoiceActorOrDefault(AssetCharacter characterAsset)
	{
		if (characterAsset == null)
		{
			return null;
		}
		VoiceOvers voiceOvers = Settings.Get<VoiceOvers>();
		LifeStages lifeStages = Settings.Get<LifeStages>();
		Actor result = null;
		if (characterAsset.Data.Age < (float)lifeStages.GetLifeStageByGUID(lifeStages.TeenLifeStage).StartAge)
		{
			return voiceOvers.GetActorByGUID(voiceOvers.ChildActor);
		}
		Actor[] actors = voiceOvers.Actors;
		foreach (Actor actor in actors)
		{
			if (actor.GUID == voiceOvers.DefaultActor)
			{
				result = actor;
			}
			if (actor.GUID == characterAsset.Data.VoiceActor)
			{
				result = actor;
				break;
			}
		}
		return result;
	}

	public Actor GetVoiceActorByGUID(ulong GUID)
	{
		Actor[] actors = Settings.Get<VoiceOvers>().Actors;
		foreach (Actor actor in actors)
		{
			if (actor.GUID == GUID)
			{
				return actor;
			}
		}
		return null;
	}

	public ulong GetVoiceOverAudioAssetToPlay(AudioUnit audioUnit, AudioUserActionData userData)
	{
		int item = userData?.ActorIdentifier ?? GetVoiceActorByGUID(Settings.Get<VoiceOvers>().DefaultActor).ActorIdentifier;
		string animationName = audioUnit.AnimationName;
		if (!AllVoiceOverAudioAssets.ContainsKey((animationName, item)))
		{
			return 0uL;
		}
		List<ulong> list = AllVoiceOverAudioAssets[(animationName, item)];
		if (list == null || list.Count == 0)
		{
			return 0uL;
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}
}
