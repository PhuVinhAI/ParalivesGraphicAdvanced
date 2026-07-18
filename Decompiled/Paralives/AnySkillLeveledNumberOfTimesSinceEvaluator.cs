using Setting;

public class AnySkillLeveledNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		float num2 = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num3 = character.Data.MemoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SkillLevelUp && assetCharacterMemoryLogSaveData.StartTime < num2)
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SkillLevelUp)
			{
				num++;
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Any skill leveled up {requirement.Rule} {requirement.Value} times";
	}
}
