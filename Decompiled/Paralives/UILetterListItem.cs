using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILetterListItem : UIListItemBase
{
	[Header("References")]
	public Image ImageBackgroundPanel;

	public Image ImageIcon;

	public TextMeshProUGUI LabelSubject;

	public TextMeshProUGUI LabelDate;

	public TooltipOpenerSimple Tooltip;

	public TranslatedText TranslatedTextLetterTitle;

	[Header("Colors")]
	public Color ColorSelected;

	public Color ColorUnread;

	public Color ColorRead;

	public Color ColorBackgroundUnread;

	public Color ColorBackgroundRead;

	public UIMailbox UIMailbox { get; set; }

	public MailboxLetterData LetterSaveData { get; set; }

	public Letter Letter { get; set; }

	public void Init(UIMailbox uiMailbox, MailboxLetterData letterSaveData)
	{
		UIMailbox = uiMailbox;
		if (letterSaveData != LetterSaveData)
		{
			LetterSaveData = letterSaveData;
			Letter = MailboxManager.Instance.GetLetterByGUID(LetterSaveData.LetterGUID);
			if (Letter == null)
			{
				return;
			}
			TranslatedTextLetterTitle.Key = "Letter_Title_" + Letter.MailTitle;
			if (Letter.CustomLocalizationParameterOrder)
			{
				TranslatedTextLetterTitle.SetParameters(letterSaveData.StringParameters.ToArray());
			}
			LabelDate.text = FormatService.GetDate(letterSaveData.Timestamp, includeDayAndMonth: true, includeYear: true);
			Mailbox mailbox = Settings.Get<Mailbox>();
			ImageIcon.sprite = AssetManager.Instance.GetSprite((Letter.DisplayFormat == LetterDisplayFormat.Package) ? mailbox.IconPackage : ((Letter.DisplayFormat == LetterDisplayFormat.Bill) ? mailbox.IconBill : mailbox.IconLetterOrPostcard));
		}
		Color color = ColorUnread;
		if (base.IsOn)
		{
			color = ColorSelected;
		}
		else if (LetterSaveData.MarkedAsRead)
		{
			color = ColorRead;
		}
		LabelSubject.color = color;
		LabelDate.color = color;
		ImageIcon.color = color;
		ImageBackgroundPanel.color = (LetterSaveData.MarkedAsRead ? ColorBackgroundRead : ColorBackgroundUnread);
		LabelSubject.fontStyle = ((!LetterSaveData.MarkedAsRead) ? FontStyles.Bold : FontStyles.Normal);
		LabelDate.fontStyle = ((!LetterSaveData.MarkedAsRead) ? FontStyles.Bold : FontStyles.Normal);
	}

	protected override void OnClick()
	{
		base.OnClick();
		UIMailbox.SelectedLetter = LetterSaveData;
		LetterSaveData.MarkedAsRead = true;
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(LetterSaveData.LetterGUID, base.OnF12SearchCompleted);
	}
}
