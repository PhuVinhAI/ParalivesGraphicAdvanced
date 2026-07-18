public class CallCheatProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.CheatToCall == null || outcome.CheatToCall.Length == 0)
		{
			return _errorResult;
		}
		SystemManager.Instance.RegisterMessage(new MessageProcessCheatCommand
		{
			Command = outcome.CheatToCall,
			CommandID = 0,
			PlayerIndex = data.PlayerIndex
		});
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Call cheat " + outcome.CheatToCall;
	}
}
