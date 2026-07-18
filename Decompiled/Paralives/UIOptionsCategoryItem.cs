using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIOptionsCategoryItem : UIListItemBase
{
	[Header("References")]
	public Image ImageBackground;

	public TranslatedText TranslatedTextCategoryName;

	public Image ImageCategoryIcon;

	private UIOptions _uiOptions;

	private SettingItem _settingItem;

	private ulong _lastSettingItemGUID;

	public void Init(UIOptions uiOptions, SettingItem settingItem, Color backgroundColor)
	{
		_uiOptions = uiOptions;
		_settingItem = settingItem;
		ImageBackground.color = backgroundColor;
		if (settingItem.GUID != _lastSettingItemGUID)
		{
			TranslatedTextCategoryName.Key = "UICategory_" + settingItem.DisplayName;
			ImageCategoryIcon.sprite = AssetManager.Instance.GetSprite(settingItem.IconTextureGUID);
			_lastSettingItemGUID = settingItem.GUID;
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		_uiOptions.SetCurrentCategory(_settingItem.GUID);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(_settingItem.GUID, base.OnF12SearchCompleted);
	}
}
