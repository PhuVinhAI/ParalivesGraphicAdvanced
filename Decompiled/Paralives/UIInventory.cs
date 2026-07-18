using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIInventory : UIWindow
{
	public UIList ListItems;

	public GameObject ButtonCollectibles;

	public UICollectibles PanelCollectibles;

	public GameObject LabelEmptyInventory;

	public GameObject SellButton;

	public GameObject PlaceButton;

	private bool _isDonationMode;

	private bool _isMuseum;

	private ulong _currentCommunityBundleGroup;

	public UserSelectedSkin GiftingCallback { get; set; }

	public bool RefreshInventoryItems { get; set; }

	public override void Show()
	{
		ListItems.CanMultiSelect = true;
		_isDonationMode = false;
		GiftingCallback = null;
		PanelCollectibles.gameObject.SetActive(value: false);
		ButtonCollectibles.SetActive(value: true);
		base.Show();
		RefreshInventoryItems = true;
		Update();
	}

	public void InitGifting(UserSelectedSkin callback)
	{
		ListItems.CanMultiSelect = false;
		_isDonationMode = false;
		GiftingCallback = callback;
		ButtonCollectibles.SetActive(value: false);
		RefreshInventoryItems = true;
		Update();
	}

	public void InitDonation(bool isMuseum, ulong bundleGroupGUID = 0uL)
	{
		ListItems.CanMultiSelect = true;
		_isDonationMode = true;
		_isMuseum = isMuseum;
		_currentCommunityBundleGroup = bundleGroupGUID;
		ButtonCollectibles.SetActive(value: false);
		RefreshInventoryItems = true;
		Update();
	}

	public void Update()
	{
		if (!base.IsVisible || HouseholdManager.Instance.CurrentHousehold == null)
		{
			return;
		}
		AssetHouseholdData data = HouseholdManager.Instance.CurrentHousehold.Data;
		List<AssetLotDataItem> inventory = data.Inventory;
		int num = 0;
		int num2 = 0;
		Items items = Settings.Get<Items>();
		foreach (AssetLotDataItem item in inventory)
		{
			UIBuildModeItem itemAtIndex = ListItems.GetItemAtIndex<UIBuildModeItem>(num++);
			if (RefreshInventoryItems || data.IsInventoryDirty)
			{
				itemAtIndex.InitInventoryItem(item);
			}
			if (_isDonationMode)
			{
				CatalogueItem itemByGUID = items.GetItemByGUID(item.CatalogueGUID);
				if (_isMuseum)
				{
					itemAtIndex.Interactable = itemByGUID.CollectibleCollection != 0L && !DonationsManager.Instance.IsItemDonatedToMuseum(item.CatalogueGUID);
				}
				else
				{
					int itemModifiedPrice = ItemManager.Instance.GetItemModifiedPrice(ItemManager.Instance.GetItemBasePrice(itemByGUID.GUID, item.SkinGUID), item.ItemStates);
					bool flag = DonationsManager.Instance.IsItemCurrentlyOfferableInCommunityBundleGroup(item.CatalogueGUID, item.SkinGUID, _currentCommunityBundleGroup, itemModifiedPrice);
					bool flag2 = DonationsManager.Instance.WasItemOfferedToBundle(item.CatalogueGUID, item.SkinGUID, itemModifiedPrice);
					itemAtIndex.Interactable = flag && !flag2;
				}
			}
			else
			{
				itemAtIndex.Interactable = true;
			}
			itemAtIndex.CanvasGroup.alpha = (itemAtIndex.Interactable ? 1f : 0.3f);
			itemAtIndex.TooltipOpenerBuildModeCatalogItem.enabled = itemAtIndex.Interactable;
			if (itemAtIndex.IsOn)
			{
				num2++;
			}
		}
		ListItems.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		LabelEmptyInventory.SetActive(num == 0);
		SellButton.SetActive(!_isDonationMode && GiftingCallback == null && num2 > 0);
		PlaceButton.SetActive(!_isDonationMode && GiftingCallback == null && num2 == 1);
		PanelCollectibles.Refresh();
		RefreshInventoryItems = false;
		data.IsInventoryDirty = false;
	}

	public void OnClickCollection()
	{
		PanelCollectibles.gameObject.SetActive(value: true);
	}

	public void OnClickSell()
	{
		int num = 0;
		foreach (UIBuildModeItem currentItem in ListItems.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				int price = currentItem.Price;
				if (price == 0)
				{
					price = currentItem.ItemData.GetPrice();
				}
				num += price;
				InventoryManager.Instance.RemoveFromInventory(currentItem.InventoryItem);
			}
		}
		if (num != 0)
		{
			MoneyManager.Instance.ChangeMoney(num, 0, "OnClickSell", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\UIInventory.cs", 135);
			Settings.Get<Audio>().BuildMode.AudioDeleteItem.Play();
			PlayerManager.Instance.Players[0].ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfileDeleteItem);
			ListItems.DeselectAllItems();
			RefreshInventoryItems = true;
		}
	}

	public void OnClickPlace()
	{
		UIBuildModeItem uIBuildModeItem = null;
		foreach (UIBuildModeItem currentItem in ListItems.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				uIBuildModeItem = currentItem;
				break;
			}
		}
		if (uIBuildModeItem == null)
		{
			return;
		}
		AssetLotDataItem inventoryItem = uIBuildModeItem.InventoryItem;
		if (inventoryItem.InstanceID == -1)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(inventoryItem.CatalogueGUID);
			ulong num = itemByGUID.DefaultSwatch;
			if (num == 0L)
			{
				num = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(itemByGUID.SwatchGroup).GUID;
			}
			SystemManager.Instance.RegisterMessage(new MessageCreateItemForPlacement
			{
				CatalogueItemGUID = inventoryItem.CatalogueGUID,
				NeedToConsumeMouseUp = false,
				PlayerIndex = 0,
				SizeVariantIndex = uIBuildModeItem.VariantIndex,
				InventoryItem = inventoryItem,
				SwatchGUID = num
			});
		}
		else
		{
			if (inventoryItem.Colors.Length == 0 || inventoryItem.Colors == SwatchManager.Instance.GetNullColors())
			{
				CatalogueItem itemByGUID2 = Settings.Get<Items>().GetItemByGUID(inventoryItem.CatalogueGUID);
				Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(itemByGUID2.DefaultSwatch);
				if (itemByGUID2.DefaultSwatch != 0L && swatchByGUID != null)
				{
					inventoryItem.Colors = swatchByGUID.GetColors();
				}
				else if (itemByGUID2.SwatchGroup != 0L)
				{
					inventoryItem.Colors = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(itemByGUID2.SwatchGroup).GetColors();
				}
			}
			inventoryItem.InstanceID = InstanceIDManager.Get();
			ItemManager.Instance.AssetToRoot(inventoryItem, 0uL, fromLoad: false);
			PlayerManager.Instance.Players[0].ItemInPlacement.InventoryItem = inventoryItem;
		}
		ListItems.DeselectAllItems();
		RefreshInventoryItems = true;
	}

	public override void Hide()
	{
		UI.GetOrNull<UIDonateToMuseum>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIDonateToCommunityBundle>(base.PlayerOwnerIndex)?.Hide();
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}
}
