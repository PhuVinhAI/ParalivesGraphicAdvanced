using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ActionPerformedUniqueNumberOfTimesForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RecentActions == null || requirement.RecentActions.Length == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		List<ulong> list = new List<ulong>();
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && !assetCharacterMemoryLogSaveData.WasCancelled && requirement.RecentActions.Contains(assetCharacterMemoryLogSaveData.Data.ActionGUID))
			{
				if (!dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.ActionGUID))
				{
					dictionary.Add(assetCharacterMemoryLogSaveData.Data.ActionGUID, 0f);
				}
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
				dictionary[assetCharacterMemoryLogSaveData.Data.ActionGUID] += num;
				if (!list.Contains(assetCharacterMemoryLogSaveData.Data.ActionGUID) && dictionary[assetCharacterMemoryLogSaveData.Data.ActionGUID] >= requirement.MinutesValue)
				{
					list.Add(assetCharacterMemoryLogSaveData.Data.ActionGUID);
				}
			}
		}
		float item = (float)list.Count / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, list.Count, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Performing {requirement.Rule} {requirement.Value} different action(s) for {requirement.MinutesValue} minutes";
	}
}
