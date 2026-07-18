using System;
using Setting;

public class InventoryManager
{
	private static readonly Lazy<InventoryManager> lazy = new Lazy<InventoryManager>(() => new InventoryManager());

	public static InventoryManager Instance => lazy.Value;

	public void AddToInventory(AssetLotDataItem item)
	{
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
			currentHousehold.Data.Inventory.Add(item);
			currentHousehold.IsSaveDirty = true;
			currentHousehold.Data.IsInventoryDirty = true;
		}
	}

	public void AddToInventory(ulong itemGUID, ulong skinGUID = 0uL)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold || Settings.Get<Items>().GetItemByGUID(itemGUID) == null)
		{
			return;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(skinGUID);
		float timer = 0f;
		if (skinByGUID != null && skinByGUID.GetProperties() != null)
		{
			SkinProperty[] properties = skinByGUID.GetProperties();
			foreach (SkinProperty skinProperty in properties)
			{
				if (skinProperty.Tag == Settings.Get<Skins>().SpoilingTimePropertyTag)
				{
					timer = skinProperty.FloatValue;
				}
			}
		}
		AssetLotDataItem item = new AssetLotDataItem
		{
			InstanceID = -1,
			CatalogueGUID = itemGUID,
			SkinGUID = skinGUID,
			Timer = timer
		};
		AddToInventory(item);
	}

	public void RemoveFromInventory(AssetLotDataItem item)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		currentHousehold.Data.Inventory.Remove(item);
		currentHousehold.IsSaveDirty = true;
		currentHousehold.Data.IsInventoryDirty = true;
	}

	public void RemoveFromInventory(ulong itemGUID, ulong skinGUID = 0uL)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		for (int i = 0; i < currentHousehold.Data.Inventory.Count; i++)
		{
			if (currentHousehold.Data.Inventory[i].CatalogueGUID == itemGUID && (skinGUID == 0L || currentHousehold.Data.Inventory[i].SkinGUID == skinGUID))
			{
				currentHousehold.Data.Inventory.RemoveAt(i);
				currentHousehold.IsSaveDirty = true;
				currentHousehold.Data.IsInventoryDirty = true;
				break;
			}
		}
	}

	public void AddToCollectibles(ulong collectibleElementGUID)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		foreach (ulong collectible in currentHousehold.Data.Collectibles)
		{
			if (collectible == collectibleElementGUID)
			{
				return;
			}
		}
		currentHousehold.Data.Collectibles.Add(collectibleElementGUID);
		currentHousehold.IsSaveDirty = true;
	}

	public int GetItemInInventoryQuantity(ulong itemGUID, ulong skinGUID = 0uL)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return 0;
		}
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		int num = 0;
		foreach (AssetLotDataItem item in currentHousehold.Data.Inventory)
		{
			if ((itemGUID == 0L || item.CatalogueGUID == itemGUID) && (skinGUID == 0L || item.SkinGUID == skinGUID))
			{
				num++;
			}
		}
		return num;
	}

	public bool HasItemInInventory(ulong itemGUID, ulong skinGUID = 0uL)
	{
		return GetItemInInventoryQuantity(itemGUID, skinGUID) > 0;
	}
}
