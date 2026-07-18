using Setting;

public class NumberOfSkillsAboveLevelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (!character.IsInHousehold)
		{
			return false;
		}
		Skill[] allSkills = Settings.Get<Skills>().AllSkills;
		foreach (Skill skill in allSkills)
		{
			if (SkillManager.Instance.GetCharacterSkillLevel(character, skill.GUID) >= requirement.MinLevel)
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (!character.IsInHousehold)
		{
			return 0f;
		}
		Skill[] allSkills = Settings.Get<Skills>().AllSkills;
		foreach (Skill skill in allSkills)
		{
			if (SkillManager.Instance.GetCharacterSkillLevel(character, skill.GUID) >= requirement.MinLevel)
			{
				num++;
			}
		}
		return num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of skills above level {requirement.MinLevel} {requirement.Rule} {requirement.Value}";
	}
}
