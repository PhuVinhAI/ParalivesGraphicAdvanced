using Setting;

public class RemoveItemFromInventoryProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong catalogueItemGUID = outcome.CatalogueItemGUID;
		if (!InventoryManager.Instance.HasItemInInventory(catalogueItemGUID, 0uL))
		{
			return _errorResult;
		}
		InventoryManager.Instance.RemoveFromInventory(catalogueItemGUID, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.CatalogueItemGUID == 0L)
		{
			return "Remove item from inventory: [Not set]";
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(outcome.CatalogueItemGUID);
		if (itemByGUID == null)
		{
			return "Remove item from: [null]";
		}
		return "Remove item from: " + itemByGUID.DisplayName;
	}
}
