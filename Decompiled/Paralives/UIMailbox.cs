using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMailbox : UIWindow
{
	[Header("References")]
	public UIList UIListLetterItems;

	public GameObject LabelNoLetters;

	public GameObject PanelUnreadCount;

	public TextMeshProUGUI LabelUnreadCount;

	public TextMeshProUGUI LabelMoney;

	public Paralives.UIAnimations.AnimationUnit AnimationMoneyAmountChanged;

	public UIContainer TutorialFirstBill;

	[Header("Letter")]
	public GameObject PanelLetter;

	public RectTransform PanelLetterContent;

	public UIMailGifts PanelGifts;

	public TranslatedText TranslatedTextLetterText;

	public TextMeshProUGUI LabelDate;

	public GameObject PanelImageWithLetter;

	public Image ImageWithLetter;

	public UIMailboxBill UIMailboxBill;

	public Paralives.UIAnimations.AnimationUnit AnimationSelectedLetterChanged;

	[Header("Stamp")]
	public Image ImageStampPostage;

	public RectTransform Stamp;

	public Image ImageStampCollectible;

	private MailboxLetterData _lastSelectedLetter;

	private bool _hasSelectedALetterOnUIOpened;

	private bool _canRemoveStamp;

	public MailboxLetterData SelectedLetter { get; set; }

	private void Start()
	{
		TutorialFirstBill.gameObject.SetActive(value: true);
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		bool flag = false;
		foreach (MailboxLetterData allSavedLetter in MailboxManager.Instance.GetAllSavedLetters())
		{
			if (allSavedLetter.BillGUID != 0L)
			{
				flag = true;
			}
		}
		TutorialFirstBill.IsVisible = flag && !SavedGameManager.Instance.CurrentSavedGame.Data.HasReceivedFirstBill;
		int numberOfUnreadLetters = MailboxManager.Instance.GetNumberOfUnreadLetters();
		PanelUnreadCount.SetActive(numberOfUnreadLetters > 0);
		LabelUnreadCount.text = numberOfUnreadLetters.ToString();
		UpdateLetterList();
		UpdateCurrentlySelectedLetter();
		if (_canRemoveStamp && Stamp.gameObject.GetComponent<AnimationPulseScale>().AnimationProgress == 1f)
		{
			RemoveStamp();
		}
	}

	private void UpdateLetterList()
	{
		List<MailboxLetterData> allSavedLetters = MailboxManager.Instance.GetAllSavedLetters();
		if (allSavedLetters != null)
		{
			int index = 0;
			for (int num = allSavedLetters.Count - 1; num >= 0; num--)
			{
				MailboxLetterData letterSaveData = allSavedLetters[num];
				UILetterListItem itemAtIndex = UIListLetterItems.GetItemAtIndex<UILetterListItem>(index++);
				itemAtIndex.Init(this, letterSaveData);
				itemAtIndex.IsOn = itemAtIndex.LetterSaveData == SelectedLetter;
			}
			UIListLetterItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			LabelNoLetters.SetActive(allSavedLetters == null || allSavedLetters.Count == 0);
		}
	}

	private void UpdateCurrentlySelectedLetter()
	{
		List<MailboxLetterData> allSavedLetters = MailboxManager.Instance.GetAllSavedLetters();
		if (SelectedLetter != null && !allSavedLetters.Contains(SelectedLetter))
		{
			SelectedLetter = null;
		}
		if (!_hasSelectedALetterOnUIOpened && allSavedLetters != null && allSavedLetters.Count > 0 && SelectedLetter == null)
		{
			int index = 0;
			for (int i = 0; i < allSavedLetters.Count; i++)
			{
				if (!allSavedLetters[i].MarkedAsRead)
				{
					index = i;
					break;
				}
			}
			if (!SavedGameManager.Instance.CurrentSavedGame.Data.HasReceivedFirstBill)
			{
				for (int j = 0; j < allSavedLetters.Count; j++)
				{
					MailboxLetterData mailboxLetterData = allSavedLetters[j];
					Letter letterByGUID = Settings.Get<Mailbox>().GetLetterByGUID(mailboxLetterData.LetterGUID);
					if (letterByGUID != null && letterByGUID.DisplayFormat == LetterDisplayFormat.Bill)
					{
						index = j;
						break;
					}
				}
			}
			SelectedLetter = allSavedLetters[index];
			SelectedLetter.MarkedAsRead = true;
			SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
			_hasSelectedALetterOnUIOpened = true;
		}
		bool flag = SelectedLetter != null;
		PanelLetter.SetActive(flag);
		if (!flag || SelectedLetter == _lastSelectedLetter)
		{
			return;
		}
		if (base.TimeVisible > 0.5f)
		{
			AnimationSelectedLetterChanged.Play();
		}
		_lastSelectedLetter = SelectedLetter;
		UpdateStamps();
		Letter letterByGUID2 = MailboxManager.Instance.GetLetterByGUID(SelectedLetter.LetterGUID);
		if (letterByGUID2 != null)
		{
			TranslatedTextLetterText.Key = "Letter_" + letterByGUID2.DisplayName;
			LabelDate.text = FormatService.GetDate(SelectedLetter.Timestamp, includeDayAndMonth: true, includeYear: true);
			if (letterByGUID2.MoneyGift == 0 && (letterByGUID2.Gifts == null || letterByGUID2.Gifts.Length == 0))
			{
				PanelGifts.gameObject.SetActive(value: false);
			}
			else
			{
				PanelGifts.gameObject.SetActive(value: true);
				PanelGifts.InitGifts(SelectedLetter);
			}
			bool active = letterByGUID2.Image != 0;
			PanelImageWithLetter.SetActive(active);
			ImageWithLetter.sprite = AssetManager.Instance.GetSprite(letterByGUID2.Image);
			bool flag2 = letterByGUID2.DisplayFormat == LetterDisplayFormat.Bill;
			if (flag2)
			{
				UIMailboxBill.Init(this, SelectedLetter.BillGUID, SelectedLetter.LotGUID);
			}
			UIMailboxBill.gameObject.SetActive(flag2);
			if (letterByGUID2.CustomLocalizationParameterOrder)
			{
				string[] parameters = SelectedLetter.StringParameters.ToArray();
				TranslatedTextLetterText.SetParameters(parameters);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(PanelLetterContent);
		}
	}

	public void UpdateMoney(float result)
	{
		LabelMoney.text = FormatService.GetMoney(MoneyManager.Instance.Money);
		AnimationMoneyAmountChanged.Play();
		UI.Get<UIFloatingText>(0).ShowAtScreenPosition(screenPosition: PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(LabelMoney.rectTransform.position), profileID: Settings.Get<FloatingText>().ProfileLoseMoney, text: FormatService.GetMoney(result));
	}

	public void OnClickStamp()
	{
		if (HouseholdManager.Instance.CurrentHousehold.Data.Collectibles.Contains(SelectedLetter.Stamp))
		{
			UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileCollectStamp, TranslationManager.Get("Notification_StampAlreadyCollected"), Input.mousePosition);
			Settings.Get<Audio>().General.AudioClickDenied.Play();
		}
		else
		{
			_canRemoveStamp = true;
			Settings.Get<Audio>().LiveMode.AudioFeedMailStamp.Play();
		}
	}

	private void RemoveStamp()
	{
		InventoryManager.Instance.AddToCollectibles(SelectedLetter.Stamp);
		UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileCollectStamp, TranslationManager.Get("Notification_NewStampCollected"), Input.mousePosition);
		SelectedLetter.StampHasCollected = true;
		UpdateStampVisibility(isStampVisible: false);
		_canRemoveStamp = false;
	}

	private void UpdateStamps()
	{
		Mailbox mailbox = Settings.Get<Mailbox>();
		ImageStampPostage.sprite = AssetManager.Instance.GetSprite(mailbox.ImageStamp);
		if (SelectedLetter.Stamp == 0L)
		{
			CollectibleElement randomStamp = MailboxManager.Instance.GetRandomStamp();
			if (randomStamp != null)
			{
				SelectedLetter.Stamp = randomStamp.GUID;
			}
		}
		Stamp.GetComponent<AnimationPulseScale>().Stop();
		Stamp.GetComponent<AnimationPulseRotation>().Stop();
		bool flag = HouseholdManager.Instance.CurrentHousehold.Data.Collectibles.Contains(SelectedLetter.Stamp);
		Stamp.GetComponent<AnimationPulseScale>().enabled = !flag;
		Stamp.GetComponent<AnimationPulseRotation>().enabled = !flag;
		CollectibleElement collectibleElementByGUID = Settings.Get<Collectibles>().GetCollectibleElementByGUID(SelectedLetter.Stamp);
		if (collectibleElementByGUID != null)
		{
			Sprite sprite = AssetManager.Instance.GetSprite(collectibleElementByGUID.Texture);
			ImageStampCollectible.sprite = sprite;
		}
		UpdateStampVisibility(!SelectedLetter.StampHasCollected);
	}

	private void UpdateStampVisibility(bool isStampVisible)
	{
		ImageStampCollectible.gameObject.SetActive(isStampVisible);
		Stamp.gameObject.SetActive(isStampVisible);
	}

	protected override void OnShow()
	{
		_hasSelectedALetterOnUIOpened = false;
		SelectedLetter = null;
		LabelMoney.text = FormatService.GetMoney(MoneyManager.Instance.Money);
		UI.Get<UISkillsInProgressAndUpcomingEvents>(0).ShowTutorialFirstBillOverlay(show: false);
	}

	public void OnClickTutorialBillsOk()
	{
		SavedGameManager.Instance.CurrentSavedGame.Data.HasReceivedFirstBill = true;
	}

	public override void Back()
	{
		Hide();
	}

	public override void Hide()
	{
		base.Hide();
	}
}
