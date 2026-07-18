public class OpenOfferedRequestsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UI.Get<UIOfferedRequests>(0).Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Open Townie Request UI";
	}
}
