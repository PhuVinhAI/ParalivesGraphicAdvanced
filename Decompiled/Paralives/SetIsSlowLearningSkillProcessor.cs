using Setting;

public class SetIsSlowLearningSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Skill == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.IsSlowLearningSkill, new MemoryData
		{
			SkillGUID = outcome.Skill
		});
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Skill == 0L)
		{
			return "Set [No Skill Set] to slow learning";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
		if (skillByGUID == null)
		{
			return "Set [Null] skill to slow learning";
		}
		return "Set [" + skillByGUID.DisplayName + "] skill to slow learning";
	}
}
