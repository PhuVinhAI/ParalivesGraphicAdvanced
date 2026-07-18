using Setting;
using UnityEngine;

public class AnyActionPerformedForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RecentActions == null || requirement.RecentActions.Length == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && !(assetCharacterMemoryLogSaveData.EndTime >= ParaTime.TotalMinutes) && (requirement.LotType == 0L || assetCharacterMemoryLogSaveData.Data.LotTypeGUID == requirement.LotType) && requirement.RecentActions.Contains(assetCharacterMemoryLogSaveData.Data.ActionGUID))
			{
				float num3 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
				if (num3 > 0f)
				{
					num += num3;
				}
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Perform any action for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
	}
}
