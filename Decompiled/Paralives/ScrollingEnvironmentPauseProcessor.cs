public class ScrollingEnvironmentPauseProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ScrollingEnvironmentManager.Instance.PauseScrollingEnvironment();
		return _normalResult;
	}
}
