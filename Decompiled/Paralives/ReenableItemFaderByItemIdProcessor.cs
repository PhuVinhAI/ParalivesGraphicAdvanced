public class ReenableItemFaderByItemIdProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (ItemFadingManager.Instance.ItemInstanceIDToIgnore.Contains(outcome.Value))
		{
			ItemFadingManager.Instance.ItemInstanceIDToIgnore.Remove(outcome.Value);
		}
		return _normalResult;
	}
}
