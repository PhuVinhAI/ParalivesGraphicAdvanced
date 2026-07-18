public class DisableItemFaderByItemIdProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemFadingManager.Instance.ItemInstanceIDToIgnore.AddUnique(outcome.Value);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Disable Item Fader for item with instance id " + outcome.Value;
	}
}
