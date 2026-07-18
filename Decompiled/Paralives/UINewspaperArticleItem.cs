using System.Collections.Generic;
using System.Linq;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UINewspaperArticleItem : UIListItemBase
{
	[Header("References")]
	public HorizontalLayoutGroup HorizontalLayout;

	public TextMeshProUGUI LabelTitle;

	public TranslatedText TranslatedTextTitle;

	public Image ImageFakeText;

	public Image ImageOfArticle;

	public GameObject ButtonContainer;

	public GameObject ButtonAction;

	public TranslatedText TranslatedTextButtonAction;

	public TranslatedText TranslatedTextClaimedOrExpired;

	public AnimationFade AnimationArticleAppear;

	private float _newspaperTimestamp;

	private UINewspaper _ui;

	public Article Article { get; set; }

	public AssetSavedGameNewspaperArticleData ArticleData { get; set; }

	public void Init(UINewspaper ui, AssetSavedGameNewspaperArticleData articleData, int articleIndex, float newspaperTimestamp, bool isImageReversed)
	{
		_ui = ui;
		Newspapers newspapers = Settings.Get<Newspapers>();
		Article = newspapers.GetArticleByGUID(articleData.ArticleGUID);
		ArticleData = articleData;
		_newspaperTimestamp = newspaperTimestamp;
		TranslatedTextTitle.Key = "Article_" + Article.DisplayName;
		TranslatedTextTitle.SetParameters(articleData.ArticleParameters);
		if (Article.OverrideClaimButtonText)
		{
			TranslatedTextButtonAction.Key = "NewspaperArticleClaimButton_" + Article.ArticleButtonText;
		}
		else
		{
			TranslatedTextButtonAction.Key = "ArticleActionText_NewspaperClaim";
		}
		HorizontalLayout.reverseArrangement = isImageReversed;
		float fontSizeMax = ((Article.DisplayDimensions == NewspaperArticleDisplayDimensions.Standard) ? newspapers.TextSizeStandard : newspapers.TextSizeBig);
		LabelTitle.fontSizeMax = fontSizeMax;
		float y = ((Article.DisplayDimensions == NewspaperArticleDisplayDimensions.Standard) ? newspapers.HeightFakeTextStandard : newspapers.HeightFakeTextBig);
		ImageFakeText.rectTransform.sizeDelta = new Vector2(ImageFakeText.rectTransform.sizeDelta.x, y);
		AnimationArticleAppear.StartDelayIn = (float)articleIndex * 0.1f;
		AnimationArticleAppear.Play();
		RefreshArticleContent();
	}

	private void RefreshArticleContent()
	{
		Sprite sprite = ArticleData.Sprite;
		ImageOfArticle.gameObject.SetActive(sprite != null);
		if (ImageOfArticle.gameObject.activeInHierarchy)
		{
			ImageOfArticle.sprite = sprite;
		}
		ButtonContainer.SetActive(Article.HasActionButton);
		TranslatedTextClaimedOrExpired.gameObject.SetActive(value: false);
		if (Article.HasActionButton)
		{
			int expirationDays = Article.GetExpirationDays();
			bool flag = expirationDays != 0 && ParaTime.TotalMinutes > _newspaperTimestamp + (float)(expirationDays * 1440);
			if (Article.ExpirationRequirements != null && Article.ExpirationRequirements.Length != 0)
			{
				bool flag2 = ContextEvaluationManager.Instance.Evaluate(Article.ExpirationRequirements, default(ContextData));
				flag = flag || flag2;
			}
			if (Article.CanOnlyClaimOnce && ArticleData.NumberOfTimeActionWasClaimed > 0)
			{
				ButtonAction.SetActive(value: false);
				TranslatedTextClaimedOrExpired.gameObject.SetActive(value: true);
				TranslatedTextClaimedOrExpired.Key = "UINewspaper_OfferClaimed";
			}
			else if (flag)
			{
				ButtonAction.SetActive(value: false);
				TranslatedTextClaimedOrExpired.gameObject.SetActive(value: true);
				TranslatedTextClaimedOrExpired.Key = "UINewspaper_OfferExpired";
			}
			else
			{
				ButtonAction.SetActive(value: true);
				TranslatedTextClaimedOrExpired.gameObject.SetActive(value: false);
			}
		}
	}

	public void OnActionButtonClicked()
	{
		if (Article.OnClickOutcomes == null)
		{
			return;
		}
		if (Article.ApplyOnCharactersThatMeetRequirements)
		{
			if (!HouseholdManager.Instance.HasCurrentHousehold)
			{
				return;
			}
			List<ulong> list = new List<ulong>();
			List<ulong> list2 = new List<ulong>();
			if (Article.ApplyOutcomeToCharacterWithRequirements == null)
			{
				list = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
			}
			else
			{
				foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
				{
					if (ContextEvaluationManager.Instance.Evaluate(Article.ApplyOutcomeToCharacterWithRequirements, new ContextData
					{
						CharacterGUID = character
					}))
					{
						list.Add(character);
					}
					else
					{
						list2.Add(character);
					}
				}
			}
			if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count == list2.Count)
			{
				UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UINewspaper_NoValidCharacterForOutcome"));
			}
			else
			{
				UI.Get<UICharacters>(_ui.PlayerOwnerIndex).SetCharacterSelectionModeFromNewspaper(list, list2, OnSelectTargetCharacterForOutcome, OnCancelSelectTargetCharacterForOutcome);
			}
		}
		else
		{
			ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_ui.PlayerOwnerIndex).Player.GetSelectedCharacterGUID();
			OnSelectTargetCharacterForOutcome(selectedCharacterGUID);
		}
	}

	public void OnSelectTargetCharacterForOutcome(ulong characterGUID)
	{
		List<float> list = ((ArticleData.TimestampsClaimed == null) ? new List<float>() : ArticleData.TimestampsClaimed.ToList());
		list.Add(ParaTime.TotalMinutes);
		ArticleData.TimestampsClaimed = list.ToArray();
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
		RefreshArticleContent();
		Outcome[] onClickOutcomes = Article.OnClickOutcomes;
		foreach (Outcome outcome in onClickOutcomes)
		{
			OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
			{
				CharacterGUID = characterGUID,
				SkinGUID = NewspaperManager.Instance.GetRecipeOfTheWeekSkinGUID()
			});
		}
	}

	public void OnCancelSelectTargetCharacterForOutcome()
	{
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(ArticleData.ArticleGUID, base.OnF12SearchCompleted);
	}
}
