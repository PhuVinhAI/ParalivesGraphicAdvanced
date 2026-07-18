using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UINewspaper : UIWindow
{
	[Header("References")]
	public UIList UIListOfNewspaper;

	public Image ImageContentBlackSemiTransparentBackground;

	public ScrollRect ArticleScrollView;

	[Header("Selected newspaper issue")]
	public GameObject PanelNewspaper;

	public GameObject LabelNoNewspaperToRead;

	public TextMeshProUGUI LabelNewspaperName;

	public TextMeshProUGUI LabelNewspaperIssueNumber;

	public TextMeshProUGUI LabelNewspaperDate;

	public Image ImageNewspaperIcon;

	public Paralives.UIAnimations.AnimationUnit AnimationSelectedLetterChanged;

	public RectTransform LayoutToRebuild;

	[Header("Articles")]
	public UIList ListOfArticles;

	private bool _hasSelectedANewspaperOnUIOpened;

	public AssetSavedGameNewspaperData SelectedNewspaperIssue { get; set; }

	public AssetSavedGameNewspaperData LastSelectedNewspaperIssue { get; set; }

	private void Update()
	{
		if (base.IsVisible)
		{
			UpdateNewspaperList();
			UpdateCurrentNewspaper();
		}
	}

	private void UpdateNewspaperList()
	{
		int index = 0;
		List<AssetSavedGameNewspaperData> newspapers = SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers;
		if (newspapers != null)
		{
			for (int num = newspapers.Count - 1; num >= 0; num--)
			{
				AssetSavedGameNewspaperData newspaperIssue = newspapers[num];
				UINewspaperItem itemAtIndex = UIListOfNewspaper.GetItemAtIndex<UINewspaperItem>(index++);
				itemAtIndex.Init(this, newspaperIssue);
				itemAtIndex.IsOn = itemAtIndex.NewspaperIssue == SelectedNewspaperIssue;
			}
			UIListOfNewspaper.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			LabelNoNewspaperToRead.SetActive(newspapers == null || newspapers.Count == 0);
		}
	}

	private void UpdateCurrentNewspaper()
	{
		Newspapers newspapers = Settings.Get<Newspapers>();
		List<AssetSavedGameNewspaperData> newspapers2 = SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers;
		if (SelectedNewspaperIssue != null && !newspapers2.Contains(SelectedNewspaperIssue))
		{
			SelectedNewspaperIssue = null;
		}
		if (!_hasSelectedANewspaperOnUIOpened && newspapers2 != null && newspapers2.Count > 0 && (SelectedNewspaperIssue == null || !NewspaperManager.Instance.GetLatestNewspaperIssue().MarkedAsRead))
		{
			SelectedNewspaperIssue = NewspaperManager.Instance.GetLatestNewspaperIssue();
			SelectedNewspaperIssue.MarkedAsRead = true;
			SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
			_hasSelectedANewspaperOnUIOpened = true;
		}
		bool flag = SelectedNewspaperIssue != null;
		PanelNewspaper.SetActive(flag);
		if (flag && SelectedNewspaperIssue != LastSelectedNewspaperIssue)
		{
			LastSelectedNewspaperIssue = SelectedNewspaperIssue;
			if (base.TimeVisible > 0.5f)
			{
				AnimationSelectedLetterChanged.Play();
			}
			Newspaper newspaperByGUID = newspapers.GetNewspaperByGUID(SelectedNewspaperIssue.NewspaperGUID);
			LabelNewspaperName.text = TranslationManager.Get("Newspaper_" + newspaperByGUID.DisplayName);
			LabelNewspaperIssueNumber.text = FormatService.GetIssueNumber(SelectedNewspaperIssue.IssueNumber);
			LabelNewspaperDate.text = FormatService.GetDate(SelectedNewspaperIssue.Timestamp, includeDayAndMonth: true, includeYear: true);
			ImageNewspaperIcon.sprite = AssetManager.Instance.GetSprite(newspaperByGUID.Icon);
			int num = 0;
			bool flag2 = true;
			foreach (AssetSavedGameNewspaperArticleData article in SelectedNewspaperIssue.Articles)
			{
				Article articleByGUID = newspapers.GetArticleByGUID(article.ArticleGUID);
				if (((articleByGUID.Image == 0L) ? null : AssetManager.Instance.GetSprite(articleByGUID.Image)) != null)
				{
					flag2 = !flag2;
				}
				ListOfArticles.GetOrReplaceItemAtIndex<UINewspaperArticleItem>(num++).Init(this, article, num, SelectedNewspaperIssue.Timestamp, flag2);
			}
			ListOfArticles.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
			LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutToRebuild);
			ArticleScrollView.verticalNormalizedPosition = 1f;
		}
		UICharacters uICharacters = UI.Get<UICharacters>(base.PlayerOwnerIndex);
		ImageContentBlackSemiTransparentBackground.enabled = uICharacters == null || !uICharacters.IsInTargetCharacterSelectionMode;
	}

	protected override void OnShow()
	{
		_hasSelectedANewspaperOnUIOpened = false;
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHide()
	{
		ArticleScrollView.verticalNormalizedPosition = 1f;
		UICharacters uICharacters = UI.Get<UICharacters>(base.PlayerOwnerIndex);
		if (uICharacters != null)
		{
			uICharacters.OnCancelCharacterSelection();
		}
	}
}
