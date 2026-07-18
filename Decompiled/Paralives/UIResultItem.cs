using System.Collections;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIResultItem : UIListItemBase
{
	public TooltipOpenerSimple Tooltip;

	public Paralives.UIAnimations.AnimationUnit Animation;

	[Header("Emotion")]
	public GameObject EmotionPanel;

	public Image EmotionBackground;

	public Image EmotionSprite;

	public TextMeshProUGUI EmotionLabel;

	[Header("Get To Know")]
	public GameObject GetToKnowPanel;

	public TextMeshProUGUI GetToKnowLabel;

	[Header("Relationship Label")]
	public GameObject RelationshipLabelPanel;

	public TextMeshProUGUI RelationshipLabelLabel;

	[Header("Skill Experience")]
	public GameObject SkillExperiencePanel;

	public UISkillsInProgressItem SkillProgressItem;

	[Header("Success Or Failure")]
	public GameObject SuccessOrFailurePanel;

	public TranslatedText SuccessOrFailureLabel;

	[Header("Need Relief")]
	public GameObject NeedReliefPanel;

	public Image NeedSprite;

	public UINeedsItemFillIcon NeedReliefIcon;

	[Header("Generic Text And Sprite")]
	public GameObject GenericTextAndSpritePanel;

	public Image GenericSprite;

	public TranslatedText GenericText;

	public void ShowResult(OutcomeResultData resultData, int index)
	{
		Animation.Play();
		if (resultData.ResultType != OutcomeResultDataTypes.Emotion && resultData.ResultType != OutcomeResultDataTypes.SuccessChance)
		{
			Settings.Get<Audio>().LiveMode.AudioTogetherCardsOutcomeSuccess.Play(new AudioUserActionData
			{
				Float = index
			});
		}
		if (resultData.ResultType == OutcomeResultDataTypes.Emotion)
		{
			EmotionPanel.SetActive(value: true);
			Emotions emotions = Settings.Get<Emotions>();
			Emotion emotionByGUID = emotions.GetEmotionByGUID(resultData.EmotionGUID);
			EmotionBackground.color = (emotionByGUID.OverridesBackgroundColor ? emotionByGUID.BackgroundColor : (emotionByGUID.IsPositiveEmotion ? emotions.PositiveEmotionColor : emotions.NegativeEmotionColor));
			EmotionSprite.sprite = AssetManager.Instance.GetSprite(emotionByGUID.Icon);
			EmotionLabel.text = string.Format("{0}{1}", (resultData.EmotionValue > 0f) ? "+" : "", resultData.EmotionValue);
			if (emotionByGUID.IsPositiveEmotion)
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsOutcomeSuccess.Play(new AudioUserActionData
				{
					Float = index
				});
				EmotionLabel.color = new Color(0f, 0.5f, 0f);
			}
			else
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsOutcomeFail.Play(new AudioUserActionData
				{
					Float = index
				});
				EmotionLabel.color = new Color(0.5f, 0f, 0f);
			}
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_EmotionGained";
			Tooltip.SetTranslationParameters(TranslationManager.Get("Emotion_" + emotionByGUID.DisplayName));
		}
		if (resultData.ResultType == OutcomeResultDataTypes.GetToKnow)
		{
			GetToKnowPanel.SetActive(value: true);
			GetToKnowLabel.text = resultData.GetToKnowData;
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_GetToKnowInformation";
		}
		if (resultData.ResultType == OutcomeResultDataTypes.RelationshipLabel)
		{
			RelationshipLabelPanel.SetActive(value: true);
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(resultData.RelationshipLabelGUID);
			string text = TranslationManager.Get("RelationshipLabel_" + labelByGUID.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(AssetManager.Instance.GetCharacter(resultData.CharacterGUID)));
			RelationshipLabelLabel.text = $"{text} +{resultData.RelationshipLabelLevels}";
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_RelationshipLabelGained";
			Tooltip.SetTranslationParameters(text);
		}
		if (resultData.ResultType == OutcomeResultDataTypes.SkillExperience)
		{
			SkillExperiencePanel.SetActive(value: true);
			SkillProgressItem.ShowSkillGainBurst(0, resultData.CharacterGUID, resultData.SkillGUID, resultData.SkillPreviousLevel, resultData.SkillPreviousExperience, resultData.SkillExperienceGained);
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(resultData.SkillGUID);
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_SkillExperienceGained";
			Tooltip.SetTranslationParameters(TranslationManager.Get("SkillName_" + skillByGUID.DisplayName));
		}
		if (resultData.ResultType == OutcomeResultDataTypes.StatusEffect)
		{
			GenericTextAndSpritePanel.SetActive(value: true);
			StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(resultData.StatusEffectGUID);
			GenericSprite.gameObject.SetActive(statusEffectByGUID.Icon != 0);
			GenericSprite.sprite = AssetManager.Instance.GetSprite(statusEffectByGUID.Icon);
			string key = "StatusEffect_" + statusEffectByGUID.DisplayName;
			GenericText.Key = key;
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_StatusEffectGained";
			Tooltip.SetTranslationParameters(TranslationManager.Get(key));
		}
		if (resultData.ResultType == OutcomeResultDataTypes.SuccessChance)
		{
			SuccessOrFailurePanel.SetActive(value: true);
			SuccessOrFailureLabel.Key = (resultData.IsSuccess ? "UIResultItem_Success" : "UIResultItem_Failure");
			SuccessOrFailureLabel.Text.color = (resultData.IsSuccess ? Color.green : Color.red);
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_SuccessChanceResult";
			if (resultData.IsSuccess)
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsOutcomeSuccess.Play(new AudioUserActionData
				{
					Float = index
				});
			}
			else
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsOutcomeFail.Play(new AudioUserActionData
				{
					Float = index
				});
			}
		}
		if (resultData.ResultType == OutcomeResultDataTypes.NeedRelieved)
		{
			Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(resultData.NeedGUID);
			NeedReliefPanel.SetActive(value: true);
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_NeedRelieved";
			Tooltip.SetTranslationParameters(TranslationManager.Get("Need_ " + needByGUID.DisplayName));
			NeedSprite.sprite = AssetManager.Instance.GetSprite(needByGUID.Icon);
			NeedReliefIcon.Fill.fillAmount = 0f;
			StartCoroutine(FillNeedIcon(NeedReliefIcon.Fill));
		}
		if (resultData.ResultType == OutcomeResultDataTypes.WantGained)
		{
			GenericTextAndSpritePanel.SetActive(value: true);
			Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(resultData.WantGUID);
			GenericSprite.gameObject.SetActive(wantByGUID.Icon != 0);
			GenericSprite.sprite = AssetManager.Instance.GetSprite(wantByGUID.Icon);
			string key2 = "Want_" + wantByGUID.DisplayName;
			GenericText.Key = key2;
			Tooltip.TranslationKeyOfTextToShow = "UIResultItem_WantGained";
			Tooltip.SetTranslationParameters(TranslationManager.Get(key2));
		}
		if (resultData.ResultType == OutcomeResultDataTypes.MoneyChanged)
		{
			GenericTextAndSpritePanel.SetActive(value: true);
			GenericSprite.gameObject.SetActive(value: false);
			GenericText.Key = FormatService.GetMoney(resultData.MoneyAmount);
			GenericText.TextColor = ((resultData.MoneyAmount > 0) ? Color.green : Color.red);
		}
		if (resultData.ResultType == OutcomeResultDataTypes.ItemAdded || resultData.ResultType == OutcomeResultDataTypes.ItemRemoved)
		{
			GenericTextAndSpritePanel.SetActive(value: true);
			GenericSprite.gameObject.SetActive(value: false);
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(resultData.ItemGUID);
			string skinnedDisplayName = ItemManager.Instance.GetSkinnedDisplayName(itemByGUID, resultData.ItemSkinGUID);
			GenericText.Key = skinnedDisplayName;
			GenericText.TextColor = ((resultData.ResultType == OutcomeResultDataTypes.ItemAdded) ? Color.green : Color.red);
		}
	}

	private IEnumerator FillNeedIcon(Image icon)
	{
		float fill = 0f;
		while (fill < 1f)
		{
			icon.fillAmount = fill;
			fill += Time.unscaledDeltaTime * 2f;
			yield return new WaitForEndOfFrame();
		}
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		EmotionPanel.SetActive(value: false);
		GetToKnowPanel.SetActive(value: false);
		RelationshipLabelPanel.SetActive(value: false);
		SkillExperiencePanel.SetActive(value: false);
		GenericTextAndSpritePanel.SetActive(value: false);
		SuccessOrFailurePanel.SetActive(value: false);
		NeedReliefPanel.SetActive(value: false);
	}
}
