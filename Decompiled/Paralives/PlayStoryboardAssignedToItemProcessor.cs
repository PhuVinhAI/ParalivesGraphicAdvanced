public class PlayStoryboardAssignedToItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.ItemInstanceID == -1)
		{
			return _errorResult;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID == null || itemByInstanceID.StoryboardGUID == 0L)
		{
			return _errorResult;
		}
		StoryboardManager.Instance.Play(itemByInstanceID.StoryboardGUID);
		return _normalResult;
	}
}
