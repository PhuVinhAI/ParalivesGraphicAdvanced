public class CharacterIsTogetherCardUserEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return data.CharacterGUID == data.OtherCharacterGUID;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is together card user";
	}
}
