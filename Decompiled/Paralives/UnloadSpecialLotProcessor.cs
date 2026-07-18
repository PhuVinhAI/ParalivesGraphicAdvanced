public class UnloadSpecialLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		LotManager.Instance.UnloadSpecialLot();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Unload special lot";
	}
}
