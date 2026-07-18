using Setting;

public class OpenHelpUIAtPageProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UIHelp uIHelp = UI.Get<UIHelp>(data.PlayerIndex);
		if (uIHelp == null)
		{
			return _errorResult;
		}
		Page pageByGUID = Settings.Get<Pages>().GetPageByGUID(outcome.PageToOpen);
		if (pageByGUID == null)
		{
			return _errorResult;
		}
		uIHelp.IsVisible = true;
		uIHelp.OnPageClicked(pageByGUID);
		return _normalResult;
	}
}
