using Setting;

public class HasSkillEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		return SkillManager.Instance.HasSkill(character, requirement.Skill);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return "Has skill [Not set]";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		if (skillByGUID == null)
		{
			return "Has skill [Null]";
		}
		return "Has skill [" + skillByGUID.DisplayName + "]";
	}
}
