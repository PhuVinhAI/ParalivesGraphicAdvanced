using System.Collections.Generic;
using Setting;

public class ActionsPerformedToUniqueNumberOfCharactersEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RecentActions == null || requirement.RecentActions.Length == 0)
		{
			return false;
		}
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && requirement.RecentActions.Contains(assetCharacterMemoryLogSaveData.Data.ActionGUID))
			{
				if (dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID))
				{
					dictionary[assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID]++;
				}
				else
				{
					dictionary.Add(assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID, 1);
				}
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, dictionary.Count, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RecentActions == null || requirement.RecentActions.Length == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && requirement.RecentActions.Contains(assetCharacterMemoryLogSaveData.Data.ActionGUID))
			{
				if (dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID))
				{
					dictionary[assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID]++;
				}
				else
				{
					dictionary.Add(assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID, 1);
				}
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, dictionary.Count, requirement.Value), progress: (float)dictionary.Count / requirement.Value);
	}
}
