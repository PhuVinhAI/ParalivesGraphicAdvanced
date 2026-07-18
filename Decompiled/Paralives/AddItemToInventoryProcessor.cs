using Setting;

public class AddItemToInventoryProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong num = outcome.CatalogueItemGUID;
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot != null && !outcome.DoNotAttemptToAddDataItem)
		{
			num = itemRoot.CatalogueGUID;
		}
		if (num == 0L)
		{
			return _errorResult;
		}
		InventoryManager.Instance.AddToInventory(num, outcome.InteractionSkinGUID);
		if (outcome.ShowNotification)
		{
			NotificationManager.Instance.ShowNotification(new NotificationData
			{
				CharacterGUIDs = new ulong[1] { data.CharacterGUID },
				NotificationGUID = Settings.Get<Items>().ItemAddedToInventoryNotification,
				CatalogueItemGUID = num
			});
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.CatalogueItemGUID == 0L)
		{
			return "Add interacted item to inventory";
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(outcome.CatalogueItemGUID);
		if (itemByGUID == null)
		{
			return "Add item: [null]";
		}
		return "Add item: " + itemByGUID.DisplayName;
	}
}
