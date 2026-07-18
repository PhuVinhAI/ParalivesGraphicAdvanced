using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UINewspaperItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI LabelName;

	public Image ImageIcon;

	public TooltipOpenerSimple Tooltip;

	[Header("Colors")]
	public Color ColorSelected;

	public Color ColorUnread;

	public Color ColorRead;

	public UINewspaper UINewspaper { get; set; }

	public AssetSavedGameNewspaperData NewspaperIssue { get; set; }

	public void Init(UINewspaper uiNewspaper, AssetSavedGameNewspaperData newspaperIssue)
	{
		UINewspaper = uiNewspaper;
		Newspapers newspapers = Settings.Get<Newspapers>();
		if (newspaperIssue != NewspaperIssue)
		{
			NewspaperIssue = newspaperIssue;
			Newspaper newspaperByGUID = newspapers.GetNewspaperByGUID(NewspaperIssue.NewspaperGUID);
			LabelName.text = FormatService.GetDate(NewspaperIssue.Timestamp, includeDayAndMonth: true, includeYear: true);
			ImageIcon.sprite = AssetManager.Instance.GetSprite(newspaperByGUID.Icon);
			Tooltip.TextToShow = TranslationManager.Get("Newspaper_" + newspaperByGUID.DisplayName) + "  " + FormatService.GetIssueNumber(NewspaperIssue.IssueNumber);
		}
		Color color = ColorUnread;
		if (base.IsOn)
		{
			color = ColorSelected;
		}
		else if (NewspaperIssue.MarkedAsRead)
		{
			color = ColorRead;
		}
		LabelName.color = color;
		ImageIcon.color = color;
	}

	protected override void OnClick()
	{
		base.OnClick();
		UINewspaper.SelectedNewspaperIssue = NewspaperIssue;
		UINewspaper.SelectedNewspaperIssue.MarkedAsRead = true;
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
	}
}
