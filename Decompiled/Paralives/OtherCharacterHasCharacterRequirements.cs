using Setting;

public class OtherCharacterHasCharacterRequirements : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return CharacterManager.Instance.CharacterHasCharacterRequirement(data.OtherCharacterGUID, requirement.CharacterRequirement);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		CharacterRequirement characterRequirementByGUID = Settings.Get<CharacterRequirements>().GetCharacterRequirementByGUID(requirement.CharacterRequirement);
		if (characterRequirementByGUID == null)
		{
			return "Other character has character requirements [Null]";
		}
		return "Other character has character requirements " + characterRequirementByGUID.DisplayName;
	}
}
