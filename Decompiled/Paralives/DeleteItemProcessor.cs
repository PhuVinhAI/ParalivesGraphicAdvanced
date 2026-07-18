public class DeleteItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		ItemManager.Instance.RemoveAnimationItem(data.CharacterGUID, itemRoot.InstanceID);
		ItemManager.Instance.DestroyItem(itemRoot);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Delete item";
	}
}
