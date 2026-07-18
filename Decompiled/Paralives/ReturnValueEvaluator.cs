public class ReturnValueEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		return requirement.Value;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Evaluates to " + requirement.Value;
	}
}
