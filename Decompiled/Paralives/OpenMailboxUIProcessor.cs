public class OpenMailboxUIProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UI.Get<UIMailbox>(0).Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Open Mailbox UI";
	}
}
