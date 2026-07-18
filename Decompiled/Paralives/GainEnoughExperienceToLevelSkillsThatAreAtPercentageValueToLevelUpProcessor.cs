public class GainEnoughExperienceToLevelSkillsThatAreAtPercentageValueToLevelUpProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		SkillManager instance = SkillManager.Instance;
		foreach (AssetCharacterSkillData skill in characterByGUID.Data.Skills)
		{
			float experienceNeededToLevelUp = instance.GetExperienceNeededToLevelUp(skill.Level);
			if (skill.CurrentLevelExperience >= experienceNeededToLevelUp * outcome.SkillPercentageValueToLevelUp)
			{
				instance.IncrementCharacterSkillBurst(characterByGUID, skill.Skill, experienceNeededToLevelUp - skill.CurrentLevelExperience);
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Level up skills that have {outcome.SkillPercentageValueToLevelUp * 100f}% of required experience to level";
	}
}
