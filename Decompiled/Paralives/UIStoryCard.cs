using System;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStoryCard : UIListItemBase
{
	[Header("References")]
	public AnimationInOut[] AppearAnimations;

	public RectTransform Content;

	public TranslatedText LabelDescription;

	public CanvasGroup CanvasGroupToFadeOutWhenCardIsNotPicked;

	[Header("Is a card")]
	public GameObject PanelIsCard;

	public TranslatedText CardName;

	public CharacterThumbnail CharacterThumbnail;

	public SmallCharacterThumbnailList CharacterList;

	public TextMeshProUGUI LabelPageNumber;

	public Image ImageStoryCardPage;

	public Paralives.UIAnimations.AnimationUnit CardPickingAnimation;

	[Header("Is a Pack")]
	public GameObject PanelIsPack;

	public Image ImagePackBackground;

	public TranslatedText LabelPackName;

	private UIStoryCards _ui;

	private UIStoryCardOffer _uiStoryCardOffer;

	[NonSerialized]
	private AssetSavedGameStoryCardHandDataElement _elementData;

	private int _elementIndex;

	private float _currentAngle = 360f;

	public void Init(UIStoryCards uiParent, UIStoryCardOffer UIStoryCardOffer, AssetSavedGameStoryCardHandDataElement elementData, int elementIndex)
	{
		_ui = uiParent;
		_uiStoryCardOffer = UIStoryCardOffer;
		_elementData = elementData;
		_elementIndex = elementIndex;
		StoryCards storyCards = Settings.Get<StoryCards>();
		PanelIsCard.SetActive(_elementData.IsACard);
		PanelIsPack.SetActive(_elementData.IsAPack);
		AnimationInOut[] appearAnimations = AppearAnimations;
		for (int i = 0; i < appearAnimations.Length; i++)
		{
			appearAnimations[i].StartDelayIn = (float)_elementIndex * 0.2f;
		}
		float b = 360f + (float)((_elementData.IsACard ? _elementData.StoryCardGUID : _elementData.PackGUID) % 7) - 3f;
		_currentAngle = Mathf.Lerp(_currentAngle, b, Time.unscaledDeltaTime * 10f);
		Content.localEulerAngles = new Vector3(0f, 0f, _currentAngle);
		if (_elementData.IsACard)
		{
			StoryCard storyCardByGUID = storyCards.GetStoryCardByGUID(_elementData.StoryCardGUID);
			if (storyCardByGUID == null)
			{
				Debug.LogError($"Card with GUID {_elementData.StoryCardGUID} is null");
				return;
			}
			ImageStoryCardPage.sprite = AssetManager.Instance.GetSprite(storyCards.StoryCardPage);
			string[] array = new string[_elementData.CharactersAffected.Count];
			for (int j = 0; j < array.Length; j++)
			{
				AssetCharacter character = AssetManager.Instance.GetCharacter(_elementData.CharactersAffected[j]);
				if (character != null)
				{
					array[j] = character.Data.ShortName;
				}
			}
			CardName.Key = "StoryCard_" + storyCardByGUID.DisplayName;
			CardName.SetParameters(array);
			bool flag = false;
			string text = "";
			if (storyCardByGUID.Outcomes != null)
			{
				Outcome[] outcomes = storyCardByGUID.Outcomes;
				foreach (Outcome outcome in outcomes)
				{
					if (outcome.Type != OutcomeType.AddGoal)
					{
						continue;
					}
					Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(outcome.Goal);
					if (goalByGUID != null && goalByGUID.GoalType == GoalType.LifeGoal)
					{
						GoalObjective[] objectives = goalByGUID.Objectives;
						foreach (GoalObjective goalObjective in objectives)
						{
							text = text + "\n - " + TranslationManager.Get("GoalObjective_" + goalObjective.DisplayName, goalObjective.DisplayNameParameters, array);
						}
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				LabelDescription.Key = "StoryCard_Tooltip_LifeGoalsObjectives";
				LabelDescription.SetBaseParametersOff();
				LabelDescription.SetParameters("<color=#FFD43B>" + text + "</color>");
			}
			else
			{
				LabelDescription.Key = "StoryCardDescription_" + storyCardByGUID.DisplayName;
				LabelDescription.SetBaseParameters(storyCardByGUID.CardDescriptionParameters);
				LabelDescription.SetParameters(array);
			}
			CharacterList.gameObject.SetActive(_elementData.CharactersAffected.Count > 1);
			if (_elementData.CharactersAffected.Count > 1)
			{
				CharacterList.UpdateCharacters(_elementData.CharactersAffected);
			}
			CharacterThumbnail.gameObject.SetActive(_elementData.CharactersAffected.Count == 1);
			if (_elementData.CharactersAffected.Count == 1)
			{
				CharacterThumbnail.InitCharacter(_elementData.CharactersAffected[0]);
			}
			LabelPageNumber.text = Mathf.Clamp((int)(storyCardByGUID.GUID % 457), 2, 456).ToString();
		}
		else if (_elementData.IsAPack)
		{
			StoryCardPack storyCardPackByGUID = storyCards.GetStoryCardPackByGUID(_elementData.PackGUID);
			ImagePackBackground.sprite = AssetManager.Instance.GetSprite(storyCardPackByGUID.PackImage);
			LabelDescription.Key = "StoryCardPackDescription_" + storyCardPackByGUID.DisplayName;
			LabelPackName.Key = "StoryCardPack_" + storyCardPackByGUID.DisplayName;
		}
		LabelDescription.gameObject.SetActive(base.IsMouseHovered && !_elementData.Consumed);
		LabelPackName.gameObject.SetActive(_elementData.IsAPack && base.IsMouseHovered && !_elementData.Consumed);
		base.Interactable = !_elementData.Consumed && !uiParent.IsCurrentlyAnimatingPickedCard;
		if (!_elementData.Consumed && uiParent.IsCurrentlyAnimatingPickedCard)
		{
			CanvasGroupToFadeOutWhenCardIsNotPicked.alpha = Mathf.Lerp(CanvasGroupToFadeOutWhenCardIsNotPicked.alpha, 0f, Time.unscaledDeltaTime * 20f);
		}
		else
		{
			CanvasGroupToFadeOutWhenCardIsNotPicked.alpha = 1f;
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (_elementData.IsACard)
		{
			CardPickingAnimation.Play();
			_ui.OnCardSelected(_elementData);
		}
		else if (_elementData.IsAPack)
		{
			_ui.OnPackSelected(_elementData, _elementIndex);
		}
	}

	private void OnDisable()
	{
		CardPickingAnimation.Stop();
		base.IsMouseHovered = false;
	}

	public override void OnF12SearchReferences()
	{
		if (_elementData.IsACard)
		{
			SettingSearchManager.Instance.CreateDirectRequest(_elementData.StoryCardGUID, base.OnF12SearchCompleted);
		}
		else if (_elementData.IsAPack)
		{
			SettingSearchManager.Instance.CreateDirectRequest(_elementData.PackGUID, base.OnF12SearchCompleted);
		}
	}
}
