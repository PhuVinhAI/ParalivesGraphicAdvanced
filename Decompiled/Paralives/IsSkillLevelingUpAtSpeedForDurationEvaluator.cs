using Setting;

public class IsSkillLevelingUpAtSpeedForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill && assetCharacterMemoryLogSaveData.Data.SkillGUID == requirement.Skill)
			{
				(bool IsLevelingSkill, float SkillLevelingSpeed, bool isSlowLearning) characterIsLevelingSkillAndSpeed = SkillManager.Instance.GetCharacterIsLevelingSkillAndSpeed(character, assetCharacterMemoryLogSaveData.Data.SkillGUID);
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				if (characterIsLevelingSkillAndSpeed.SkillLevelingSpeed == requirement.Value)
				{
					num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
					break;
				}
				assetCharacterMemoryLogSaveData.StartTime = assetCharacterMemoryLogSaveData.EndTime;
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.MinutesValue), progress: num / requirement.MinutesValue);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return "Is learning [NO SET SKILL]";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		return $"Is learning {skillByGUID.DisplayName} for {requirement.Rule} {requirement.MinutesValue} minutes at {requirement.Value} learning speed";
	}
}
