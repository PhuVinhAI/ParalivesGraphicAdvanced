public class TogetherCardSuccessEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return data.TogetherCardSuccess != OutcomeResultTypes.Failure;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Together card is success";
	}
}
