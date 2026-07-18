using Setting;

public class PurchaseItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		AssetLotDataItem assetLotDataItem = ItemManager.Instance.RootToAsset(itemRoot);
		if (itemRoot.IsForSale)
		{
			for (int num = assetLotDataItem.ItemStates.Count - 1; num >= 0; num--)
			{
				if (assetLotDataItem.ItemStates[num].GUID == Settings.Get<ItemStates>().ItemStateForSale)
				{
					assetLotDataItem.ItemStates.RemoveAt(num);
				}
			}
		}
		assetLotDataItem.InstanceID = InstanceIDManager.Get();
		int price = Settings.Get<Items>().GetItemByGUID(itemRoot.CatalogueGUID).GetPrice();
		if (MoneyManager.Instance.CanPurchase(price))
		{
			MoneyManager.Instance.ChangeMoney(-price, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 3331);
			InventoryManager.Instance.AddToInventory(assetLotDataItem);
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.ShopItemPurchased, new MemoryData
			{
				ItemGUID = itemRoot.CatalogueGUID,
				ItemInstanceID = assetLotDataItem.InstanceID
			});
			NotificationManager.Instance.ShowNotification(new NotificationData
			{
				CharacterGUIDs = new ulong[1] { data.CharacterGUID },
				NotificationGUID = Settings.Get<Items>().ItemPurchaseNotification,
				CatalogueItemGUID = itemRoot.CatalogueGUID
			});
			return _normalResult;
		}
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughMoney"));
		return _errorResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Purchase Interacted Item and Adding it to inventory";
	}
}
