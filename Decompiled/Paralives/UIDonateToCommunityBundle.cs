using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIDonateToCommunityBundle : UIWindow
{
	[Header("References")]
	public TextMeshProUGUI LabelHeader;

	public UIList UIListBundleItems;

	public GameObject DonateButton;

	private ulong _bundleGroupGUID;

	public bool RefreshAllBundles { get; set; }

	public void InitBundleGroup(ulong bundleGroupGUID)
	{
		RefreshAllBundles = true;
		_bundleGroupGUID = bundleGroupGUID;
		Update();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Collectibles collectibles = Settings.Get<Collectibles>();
		CommunityBundleGroup communityBundleGroupByGUID = collectibles.GetCommunityBundleGroupByGUID(_bundleGroupGUID);
		if (communityBundleGroupByGUID == null)
		{
			return;
		}
		LabelHeader.text = TranslationManager.Get("CommunityBundleGroup_" + communityBundleGroupByGUID.DisplayName);
		int index = 0;
		CommunityBundle[] communityBundles = collectibles.CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (communityBundle.BundleGroup == _bundleGroupGUID)
			{
				UIListBundleItems.GetItemAtIndex<UIDonateToCommunityBundleItem>(index++).Init(communityBundle, this);
			}
		}
		UIListBundleItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		if (RefreshAllBundles)
		{
			RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
			}
		}
		int num = 0;
		foreach (UIBuildModeItem currentItem in UI.Get<UIInventory>(base.PlayerOwnerIndex).ListItems.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				num++;
			}
		}
		DonateButton.SetActive(num > 0);
		RefreshAllBundles = false;
	}

	public void CloseClicked()
	{
		UIListBundleItems.DeactivateAndPoolAllItems();
		UI.Get<UIInventory>(base.PlayerOwnerIndex).Hide();
		Hide();
	}

	public void DonateClicked()
	{
		UIInventory uIInventory = UI.Get<UIInventory>(base.PlayerOwnerIndex);
		foreach (UIBuildModeItem currentItem in uIInventory.ListItems.CurrentItems)
		{
			if (currentItem.IsOn)
			{
				CatalogueItem itemData = currentItem.ItemData;
				ulong itemSkin = currentItem.ItemSkin;
				int itemModifiedPrice = ItemManager.Instance.GetItemModifiedPrice(ItemManager.Instance.GetItemBasePrice(itemData.GUID, itemSkin), currentItem.InventoryItem.ItemStates);
				if (DonationsManager.Instance.IsItemCurrentlyOfferableInCommunityBundleGroup(itemData.GUID, itemSkin, _bundleGroupGUID, itemModifiedPrice))
				{
					DonationsManager.Instance.OfferItemToCommunityBundles(itemData.GUID, itemSkin, _bundleGroupGUID, itemModifiedPrice, base.PlayerOwner.Player.GetSelectedCharacterGUID());
					InventoryManager.Instance.RemoveFromInventory(currentItem.InventoryItem);
				}
			}
		}
		uIInventory.RefreshInventoryItems = true;
		uIInventory.ListItems.DeselectAllItems();
		UIListBundleItems.DeactivateAndPoolAllItems();
		RefreshAllBundles = true;
		Settings.Get<Audio>().LiveMode.AudioInventoryDonateToBundle.Play();
	}

	public override void Back()
	{
		UIInventory uIInventory = UI.Get<UIInventory>(base.PlayerOwnerIndex);
		if (uIInventory.IsVisible)
		{
			uIInventory.Back();
		}
		Hide();
	}
}
