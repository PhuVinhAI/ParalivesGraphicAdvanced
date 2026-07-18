using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIControlPanelCategory : UIListItemBase
{
	public Image ImageIcon;

	public TextMeshProUGUI LabelCategoryName;

	public UIList ListSettingItems;

	public RectTransform RectTransform;

	public RectTransform GridRectTransform;

	public Sprite SpriteFavoriteCategory;

	private UIControlPanel _uiModSettings;

	private ControlPanelCategoryItem _controlPanelCategoryItem;

	public void Init(UIControlPanel uiModSettings, ControlPanelCategoryItem controlPanelCategoryItem)
	{
		_uiModSettings = uiModSettings;
		_controlPanelCategoryItem = controlPanelCategoryItem;
		int index = 0;
		SettingItem[] items = controlPanelCategoryItem.Items;
		foreach (SettingItem settingItem in items)
		{
			if (uiModSettings.SearchTerms == null || uiModSettings.SearchTerms.Length <= 0 || settingItem.DisplayName.ToLower().Contains(uiModSettings.SearchTerms))
			{
				ListSettingItems.GetItemAtIndex<UIControlPanelCategoryItem>(index++).Init(uiModSettings, settingItem);
			}
		}
		ListSettingItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ImageIcon.sprite = AssetManager.Instance.GetSprite(controlPanelCategoryItem.IconTextureGUID);
		LabelCategoryName.text = controlPanelCategoryItem.CategoryName.ToUpper();
		LayoutRebuilder.ForceRebuildLayoutImmediate(GridRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
	}

	public void InitAsFavoriteCategory(UIControlPanel uiModSettings)
	{
		_uiModSettings = uiModSettings;
		_controlPanelCategoryItem = null;
		int index = 0;
		ControlPanelCategoryItem[] categories = Settings.Get<ControlPanel>().Categories;
		for (int i = 0; i < categories.Length; i++)
		{
			SettingItem[] items = categories[i].Items;
			foreach (SettingItem settingItem in items)
			{
				if (uiModSettings.IsSettingItemFavorite(settingItem.GUID) && (uiModSettings.SearchTerms == null || uiModSettings.SearchTerms.Length <= 0 || settingItem.DisplayName.ToLower().Contains(uiModSettings.SearchTerms)))
				{
					ListSettingItems.GetItemAtIndex<UIControlPanelCategoryItem>(index++).Init(uiModSettings, settingItem);
				}
			}
		}
		ListSettingItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		LayoutRebuilder.ForceRebuildLayoutImmediate(GridRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
		ImageIcon.sprite = SpriteFavoriteCategory;
		LabelCategoryName.text = "Favorites";
	}
}
