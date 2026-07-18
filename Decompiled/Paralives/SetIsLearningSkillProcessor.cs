using Setting;

public class SetIsLearningSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Skill == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.IsLearningSkill, new MemoryData
		{
			SkillGUID = outcome.Skill
		});
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
		if (skillByGUID == null)
		{
			return _errorResult;
		}
		if (skillByGUID.ParentKnowledgeSkill != 0L)
		{
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.IsLearningSkill, new MemoryData
			{
				SkillGUID = skillByGUID.ParentKnowledgeSkill
			});
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Skill == 0L)
		{
			return "Set [No Skill Set] to learning";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
		if (skillByGUID == null)
		{
			return "Set [Null] to learning";
		}
		return "Set " + skillByGUID.DisplayName + " to learning";
	}
}
