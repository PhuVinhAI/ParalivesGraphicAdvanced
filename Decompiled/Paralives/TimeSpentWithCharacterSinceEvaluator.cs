using Setting;
using UnityEngine;

public class TimeSpentWithCharacterSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		float num = 0f;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float a = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.InGroupWithCharacter && assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == data.OtherCharacterGUID)
			{
				float num3 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(a, assetCharacterMemoryLogSaveData.StartTime);
				if (num3 > 0f)
				{
					num += num3;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		float num = 0f;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.InGroupWithCharacter && assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == data.OtherCharacterGUID)
			{
				float num3 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
				if (num3 > 0f)
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
					num += num3;
				}
			}
		}
		num = Mathf.Min(num, ParaTime.TotalMinutes - data.TimeSince);
		float item = num / requirement.TimePeriodSinceInMinutes;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.TimePeriodSinceInMinutes), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Value == 0f)
		{
			return $"Time spent with character since {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
		}
		return $"Has spent {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)} with character in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
	}
}
