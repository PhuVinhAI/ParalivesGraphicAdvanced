using Setting;
using TMPro;

public class UIControlPanelCategoryItem : UIListItemBase
{
	public TextMeshProUGUI LabelName;

	public ParaToggle ToggleIsFavorite;

	private UIControlPanel _uiModSettings;

	private SettingItem _settingOptionItem;

	public void Init(UIControlPanel uiModSettings, SettingItem settingItem)
	{
		_uiModSettings = uiModSettings;
		_settingOptionItem = settingItem;
		LabelName.text = settingItem.DisplayName;
		bool flag = _uiModSettings.IsSettingItemFavorite(settingItem.GUID);
		ToggleIsFavorite.gameObject.SetActive(base.IsMouseHovered || flag);
		ToggleIsFavorite.SetIsOnNoCallback(flag);
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		_uiModSettings.SetCurrentSettingItem(_settingOptionItem);
	}

	public void ToggleAsFavorite()
	{
		_uiModSettings.ToggleSettingItemAsFavorite(_settingOptionItem.GUID);
	}
}
