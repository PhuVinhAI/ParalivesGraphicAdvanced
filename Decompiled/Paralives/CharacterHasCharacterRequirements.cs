using Setting;

public class CharacterHasCharacterRequirements : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return CharacterManager.Instance.CharacterHasCharacterRequirement(data.CharacterGUID, requirement.CharacterRequirement);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		CharacterRequirement characterRequirementByGUID = Settings.Get<CharacterRequirements>().GetCharacterRequirementByGUID(requirement.CharacterRequirement);
		if (characterRequirementByGUID == null)
		{
			return "Caracter has character requirements [Null]";
		}
		return "Character has character requirements " + characterRequirementByGUID.DisplayName;
	}
}
