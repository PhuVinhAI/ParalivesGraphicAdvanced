public class CharacterIsTogetherCardTargetEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return data.CharacterGUID == data.TogetherCardTargetGUID;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is together card target";
	}
}
