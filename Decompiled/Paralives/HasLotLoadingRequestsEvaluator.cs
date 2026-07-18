public class HasLotLoadingRequestsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return GameLoadingManager.Instance.HasRequests;
	}
}
