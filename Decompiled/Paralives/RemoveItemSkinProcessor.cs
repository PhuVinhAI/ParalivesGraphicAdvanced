public class RemoveItemSkinProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.ItemTarget == ItemTargetType.ClickedItem && data.ItemInstanceID == 0)
		{
			return _errorResult;
		}
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		itemRoot.CurrentSkinGUID = 0uL;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Remove item skin";
	}
}
