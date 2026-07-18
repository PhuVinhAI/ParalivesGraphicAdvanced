public class CharacterIsHoldingItemEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return GetItem(data, requirement) != null;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Character is holding an item in {requirement.ItemTarget}";
	}
}
