using Setting;

public class AddCollectibleElementToCollectionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		bool flag = false;
		foreach (ulong collectible in HouseholdManager.Instance.CurrentHousehold.Data.Collectibles)
		{
			if (collectible == outcome.CollectibleElement)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			InventoryManager.Instance.AddToCollectibles(outcome.CollectibleElement);
			Collectibles collectibles = Settings.Get<Collectibles>();
			CollectibleElement collectibleElementByGUID = collectibles.GetCollectibleElementByGUID(outcome.CollectibleElement);
			CollectibleCategory categoryByGUID = collectibles.GetCategoryByGUID(collectibleElementByGUID.CollectibleCategory);
			NotificationData notificationData = new NotificationData();
			notificationData.NotificationGUID = categoryByGUID.NotificationCollected;
			notificationData.CharacterGUIDs = new ulong[1] { data.CharacterGUID };
			notificationData.CollectibleElementGUID = outcome.CollectibleElement;
			NotificationData notificationData2 = notificationData;
			NotificationManager.Instance.ShowNotification(notificationData2);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.CollectibleElement == 0L)
		{
			return "Add collectible [Not set] to collection";
		}
		CollectibleElement collectibleElementByGUID = Settings.Get<Collectibles>().GetCollectibleElementByGUID(outcome.CollectibleElement);
		if (collectibleElementByGUID == null)
		{
			return "Add collectible [null] to collection";
		}
		return "Add collectible " + collectibleElementByGUID.DisplayName + " to collection";
	}
}
