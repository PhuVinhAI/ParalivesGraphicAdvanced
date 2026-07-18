using Setting;
using UnityEngine;

public class CollectSpawnedItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null || itemRoot.SpawnedBy == null)
		{
			return _errorResult;
		}
		Items items = Settings.Get<Items>();
		ItemSpawnerGroup spawnerGroupByGUID = Settings.Get<ItemSpawnerGroups>().GetSpawnerGroupByGUID(itemRoot.SpawnedBy.ItemSpawnerGroupGUID);
		CatalogueItem itemByGUID = items.GetItemByGUID(itemRoot.CatalogueGUID);
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = Settings.Get<Collectibles>().ItemFoundInsideChestNotification
		};
		ulong[] characterGUIDs = ((data.OtherCharacterGUID != 0L) ? new ulong[2] { data.CharacterGUID, data.OtherCharacterGUID } : new ulong[1] { data.CharacterGUID });
		notificationData.CharacterGUIDs = characterGUIDs;
		if (spawnerGroupByGUID.ItemToSpawnIfSpawnerIsOccupied == itemRoot.CatalogueGUID)
		{
			Random.InitState(itemRoot.SpawnedBy.InstanceID + ParaTime.Day);
			ulong itemToSpawn = ItemManager.Instance.GetItemToSpawn(itemRoot.SpawnedBy.ItemSpawnerGroupGUID);
			InventoryManager.Instance.AddToInventory(itemToSpawn, 0uL);
			notificationData.CatalogueItemGUID = itemToSpawn;
			NotificationManager.Instance.ShowNotification(notificationData);
			Random.InitState(ParaTime.DateTimeNowTicks);
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.CollectableCollected, new MemoryData
			{
				ItemGUID = itemToSpawn
			});
		}
		else if (itemByGUID.CollectibleCollection != 0L)
		{
			notificationData.CatalogueItemGUID = itemRoot.CatalogueGUID;
			NotificationManager.Instance.ShowNotification(notificationData);
			InventoryManager.Instance.AddToInventory(itemRoot.CatalogueGUID, 0uL);
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.CollectableCollected, new MemoryData
			{
				ItemGUID = itemRoot.CatalogueGUID,
				ItemInstanceID = itemRoot.InstanceID
			});
		}
		else
		{
			int price = itemByGUID.GetPrice();
			int num = price;
			if (spawnerGroupByGUID.HasRebate && spawnerGroupByGUID.RebateRatio > 0f)
			{
				num = Mathf.RoundToInt((float)price - (float)price * spawnerGroupByGUID.RebateRatio);
			}
			if (!MoneyManager.Instance.CanPurchase(num))
			{
				UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughMoney"));
				return _errorResult;
			}
			MoneyManager.Instance.ChangeMoney(-num, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 7203);
			InventoryManager.Instance.AddToInventory(itemRoot.CatalogueGUID, 0uL);
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.ShopItemPurchased, new MemoryData
			{
				ItemGUID = itemRoot.CatalogueGUID,
				ItemInstanceID = itemRoot.InstanceID
			});
		}
		SavedGameManager.Instance.CurrentSavedGame.Data.SpawnersCollectedToday.Add(itemRoot.SpawnedBy.InstanceID);
		ItemManager.Instance.DirtySpawnerObjects.AddRange(ItemManager.Instance.SpawnerObjects);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Collect spawned item";
	}
}
