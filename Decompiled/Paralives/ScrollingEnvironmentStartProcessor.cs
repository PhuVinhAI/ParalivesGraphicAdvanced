public class ScrollingEnvironmentStartProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ScrollingEnvironmentManager.Instance.StartScrollingEnvironment();
		return _normalResult;
	}
}
