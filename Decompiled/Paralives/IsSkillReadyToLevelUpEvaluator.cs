using Setting;

public class IsSkillReadyToLevelUpEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Skill == 0L || data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(characterByGUID, requirement.Skill);
		float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
		float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(characterByGUID, requirement.Skill);
		if (experienceNeededToLevelUp - characterExperienceInCurrentLevel == 1f)
		{
			return true;
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "None";
		if (requirement.Skill != 0L)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
			text = ((skillByGUID != null) ? skillByGUID.DisplayName : "Null");
		}
		return "Skill " + text + " is ready to level up (missing 1 experience)";
	}
}
