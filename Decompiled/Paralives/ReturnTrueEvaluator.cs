public class ReturnTrueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Returns true";
	}
}
