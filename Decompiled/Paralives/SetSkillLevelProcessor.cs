using Setting;

public class SetSkillLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || outcome.Skill == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		SkillManager.Instance.SetCharacterSkillLevel(characterByGUID, outcome.Skill, outcome.SkillLevelToSet);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Skill == 0L)
		{
			return $"Set skill [No Skill Set] to level {outcome.SkillLevelToSet}";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
		if (skillByGUID == null)
		{
			return $"Set skill [NULL] to level {outcome.SkillLevelToSet}";
		}
		return $"Set skill [{skillByGUID.DisplayName}] to level {outcome.SkillLevelToSet}";
	}
}
