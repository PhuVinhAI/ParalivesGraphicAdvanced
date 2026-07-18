using Setting;
using UnityEngine;

public class UpdateOpenPriceEditingPopup : ParaSystemBase
{
	private ulong _tag;

	private UITooltipBuildModeCatalogData _itemData;

	private BuildModeTooltipTypes _tooltipType;

	public override void UpdateForPlayer(Player player)
	{
		bool num = InputManager.ControlOrCommand && Input.GetKeyDown(KeyCode.I);
		bool flag = InputManager.ControlOrCommand && Input.GetKey(KeyCode.I);
		if (!num && !flag)
		{
			return;
		}
		UITooltipBuildModeCatalogItem uITooltipBuildModeCatalogItem = UI.Get<UITooltipBuildModeCatalogItem>(player.PlayerIndex);
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		UIGenericCategoriesButton[] array = Object.FindObjectsOfType<UIGenericCategoriesButton>(includeInactive: false);
		UIGenericCategoriesData uIGenericCategoriesData = null;
		UIGenericCategoriesButton[] array2 = array;
		foreach (UIGenericCategoriesButton uIGenericCategoriesButton in array2)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(uIGenericCategoriesButton.GetComponent<RectTransform>(), Input.mousePosition, hybridPlayer.UIManager.GetComponent<Canvas>().worldCamera))
			{
				uIGenericCategoriesData = uIGenericCategoriesButton.Data;
			}
		}
		if (uIGenericCategoriesData != null)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(uIGenericCategoriesData.Tag);
			_tag = uIGenericCategoriesData.Tag;
			UI.Get<UIForm>(player.PlayerIndex).Show("Edit price base for " + tagByGUID.DisplayName + ": ", new UIFormItemData
			{
				InputFieldText = (tagByGUID.BasePrice.ToString() ?? ""),
				SetAction = OnChangeTagBasePrice
			});
		}
		else if (uITooltipBuildModeCatalogItem.IsVisible)
		{
			_itemData = uITooltipBuildModeCatalogItem.Data;
			string titleKey = "";
			string text = "";
			bool flag2 = false;
			_tooltipType = uITooltipBuildModeCatalogItem.TooltipType;
			switch (uITooltipBuildModeCatalogItem.TooltipType)
			{
			case BuildModeTooltipTypes.BuildModeItem:
			case BuildModeTooltipTypes.LiveModeItem:
			case BuildModeTooltipTypes.InventoryItem:
				titleKey = "Edit price multiplier for " + _itemData.Item.DisplayName;
				text += _itemData.Item.PriceMultiplier;
				break;
			case BuildModeTooltipTypes.Surface:
				flag2 = true;
				break;
			case BuildModeTooltipTypes.Fence:
				titleKey = "Edit price per meter for " + _itemData.Fence.DisplayName;
				text += _itemData.Fence.CostPerMeter;
				break;
			case BuildModeTooltipTypes.Molding:
				titleKey = "Edit price per meter for " + _itemData.Molding.DisplayName;
				text += _itemData.Molding.PricePerMeter;
				break;
			case BuildModeTooltipTypes.TerrainMeshItem:
				flag2 = true;
				break;
			}
			if (!flag2)
			{
				UI.Get<UIForm>(player.PlayerIndex).Show(titleKey, new UIFormItemData
				{
					InputFieldText = text,
					SetAction = OnChangeItemPriceMultiplier
				});
			}
		}
	}

	private void OnChangeItemPriceMultiplier(int field, string newText)
	{
		if (float.TryParse(newText, out var result))
		{
			switch (_tooltipType)
			{
			case BuildModeTooltipTypes.BuildModeItem:
			case BuildModeTooltipTypes.LiveModeItem:
			case BuildModeTooltipTypes.InventoryItem:
			{
				(CatalogueItem, int) itemAndIndexByGUID = Settings.Get<Items>().GetItemAndIndexByGUID(_itemData.Item.GUID);
				Settings.ItemsSetterAPI.AllItems_GetArrayElement(itemAndIndexByGUID.Item2, _itemData.Item.GUID).SetPriceMultiplier(result);
				break;
			}
			case BuildModeTooltipTypes.Fence:
			{
				(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(_itemData.Fence.GUID);
				Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, _itemData.Item.GUID).SetCostPerMeter((int)result);
				break;
			}
			case BuildModeTooltipTypes.Molding:
			{
				(MoldingElement, int) moldingAndIndexByGUID = Settings.Get<Moldings>().GetMoldingAndIndexByGUID(_itemData.Molding.GUID);
				Settings.MoldingsSetterAPI.AllMoldings_GetArrayElement(moldingAndIndexByGUID.Item2, _itemData.Item.GUID).SetPricePerMeter(result);
				break;
			}
			case BuildModeTooltipTypes.Surface:
				break;
			}
		}
	}

	private void OnChangeTagBasePrice(int field, string newText)
	{
		if (int.TryParse(newText, out var result))
		{
			(BuildModeCatalogTag, int) tagAndIndexByGUID = Settings.Get<BuildModeCatalogTags>().GetTagAndIndexByGUID(_tag);
			Settings.BuildModeCatalogTagsSetterAPI.Tags_GetArrayElement(tagAndIndexByGUID.Item2, tagAndIndexByGUID.Item1.GUID).SetBasePrice(result);
		}
	}
}
