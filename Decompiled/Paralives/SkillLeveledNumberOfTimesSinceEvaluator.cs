using Setting;

public class SkillLeveledNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Skill))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SkillLevelUp && assetCharacterMemoryLogSaveData.Data.SkillGUID == requirement.Skill)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}
}
