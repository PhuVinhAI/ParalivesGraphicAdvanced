using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIHelpPageItem : UIListItemBase
{
	[Header("References")]
	public RectTransform ContentRectTransform;

	public TranslatedText LabelPageName;

	public Image ImageIcon;

	private UIHelp _uiHelp;

	private Page _page;

	public void Init(UIHelp uiHelp, Page page, int indentation)
	{
		_uiHelp = uiHelp;
		_page = page;
		LabelPageName.Key = page.DisplayName;
		Sprite sprite = AssetManager.Instance.GetSprite(page.PageIcon);
		if (sprite != null)
		{
			ImageIcon.sprite = sprite;
		}
		base.IsOn = _uiHelp.UIPage.CurrentPage == _page;
		ContentRectTransform.offsetMin = new Vector2(32f * (float)indentation, ContentRectTransform.offsetMin.y);
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		_uiHelp.OnPageClicked(_page);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(_page.GUID, base.OnF12SearchCompleted);
	}
}
