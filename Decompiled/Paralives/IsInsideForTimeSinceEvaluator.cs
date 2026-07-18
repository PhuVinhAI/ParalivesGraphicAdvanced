using Setting;
using UnityEngine;

public class IsInsideForTimeSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsInside && ((assetCharacterMemoryLogSaveData.Data.IsTrue && requirement.CheckInside) || (!assetCharacterMemoryLogSaveData.Data.IsTrue && !requirement.CheckInside)))
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
			}
		}
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CheckInside)
		{
			return "Has Been Inside For " + requirement.Rule.ToString() + " " + FormatService.GetElapsedTimeFromMinutes(requirement.Value);
		}
		return "Has Been Outside For " + requirement.Rule.ToString() + " " + FormatService.GetElapsedTimeFromMinutes(requirement.Value);
	}
}
