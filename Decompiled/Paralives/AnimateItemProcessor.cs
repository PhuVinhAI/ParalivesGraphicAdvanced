using Setting;

public class AnimateItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return _errorResult;
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemByInstanceID.CatalogueGUID);
		ItemManager.Instance.AnimatedItems.AddUnique(new ItemAnimation
		{
			Item = itemByInstanceID,
			Tween = itemByGUID.GetAnimationTween(),
			StartingPosition = itemByInstanceID.transform.localPosition,
			StartingRotation = itemByInstanceID.transform.rotation,
			StartingScale = itemByInstanceID.transform.localScale
		});
		return _normalResult;
	}
}
