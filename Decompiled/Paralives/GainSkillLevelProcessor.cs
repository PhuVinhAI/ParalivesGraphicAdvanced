using Setting;

public class GainSkillLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Skill == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, outcome.Skill);
		float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
		SkillManager.Instance.IncrementCharacterSkillBurst(character, outcome.Skill, experienceNeededToLevelUp);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Skill == 0L)
		{
			return "Gain skill level in [No Skill Set]";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
		if (skillByGUID == null)
		{
			return "Gain skill level in [Null]";
		}
		return "Gain skill level in " + skillByGUID.DisplayName;
	}
}
