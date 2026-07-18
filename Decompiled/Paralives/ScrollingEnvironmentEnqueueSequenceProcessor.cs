using Setting;

public class ScrollingEnvironmentEnqueueSequenceProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.ScrollingEnvironmentSquence == 0L)
		{
			return _errorResult;
		}
		ScrollingEnvironmentSquence scrollingEnvironmentSquenceByGUID = Settings.Get<ScrollingEnvironment>().GetScrollingEnvironmentSquenceByGUID(outcome.ScrollingEnvironmentSquence);
		if (scrollingEnvironmentSquenceByGUID == null)
		{
			return _errorResult;
		}
		ScrollingEnvironmentManager.Instance.Enqueue(scrollingEnvironmentSquenceByGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.ScrollingEnvironmentSquence == 0L)
		{
			return "Enqueue Scrolling Environment Sequence [NULL]";
		}
		ScrollingEnvironmentSquence scrollingEnvironmentSquenceByGUID = Settings.Get<ScrollingEnvironment>().GetScrollingEnvironmentSquenceByGUID(outcome.ScrollingEnvironmentSquence);
		if (scrollingEnvironmentSquenceByGUID == null)
		{
			return "Enqueue Scrolling Environment Sequence [MISSING DATA]";
		}
		return "Enqueue Scrolling Environment Sequence [" + scrollingEnvironmentSquenceByGUID.DisplayName + "]";
	}
}
