using Setting;

public class OfferSkillWantForSkillWithPercentageExperienceValueToLevelUpProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, outcome.Emotion))
		{
			return _errorResult;
		}
		ulong num = 0uL;
		SkillManager instance = SkillManager.Instance;
		foreach (AssetCharacterSkillData skill in character.Data.Skills)
		{
			float experienceNeededToLevelUp = instance.GetExperienceNeededToLevelUp(skill.Level);
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(skill.Skill);
			if (CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, skillByGUID.RestrictedToRequirements) && skill.CurrentLevelExperience >= experienceNeededToLevelUp * outcome.ExperienceToLevelUpPercentage)
			{
				num = skill.Skill;
			}
		}
		if (num == 0L)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, outcome.Emotion, 0uL, num, 0uL, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return $"Offer Want [...] With Skill >= {outcome.ExperienceToLevelUpPercentage * 100f}% exp to level";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return $"Offer Want [NULL] With Skill >= {outcome.ExperienceToLevelUpPercentage * 100f}% exp to level";
		}
		return $"Offer Want [{wantByGUID.DisplayName}] With Skill >= {outcome.ExperienceToLevelUpPercentage * 100f}% exp to level";
	}
}
