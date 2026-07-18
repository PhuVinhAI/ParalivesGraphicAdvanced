public class ScrollingEnvironmentDestroyAndClearProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ScrollingEnvironmentManager.Instance.DestroyAndClearAll();
		return _normalResult;
	}
}
