using Setting;

public class LaunchStoryboardProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Storyboard == 0L)
		{
			return _errorResult;
		}
		StoryboardManager.Instance.Play(outcome.Storyboard);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Storyboard == 0L)
		{
			return "Play storyboard: Not set";
		}
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(outcome.Storyboard);
		if (storyboardByGUID == null)
		{
			return "Play storyboard: null";
		}
		return "Play storyboard: " + storyboardByGUID.DisplayName;
	}
}
