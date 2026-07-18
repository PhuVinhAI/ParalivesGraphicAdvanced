using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;

public class UIStoryCards : UIWindow
{
	[Header("References")]
	public TranslatedText TranslatedTextHeaderText;

	public TextMeshProUGUI LabelHeaderText;

	public UIStorytellerPortrait UIStorytellerPortrait;

	public UIList UIListCardOffers;

	public UIContainer TutorialOverlay;

	private int _currentHandIndex;

	private int _currentPackIndex = -1;

	private bool _tutorialInProgress;

	private float _lastTimePickedACard;

	private const float _pickedAnimationDuration = 1f;

	public bool IsCurrentlyAnimatingPickedCard => Time.unscaledTime - _lastTimePickedACard <= 1f;

	public override void Show()
	{
		base.Show();
		_currentHandIndex = 0;
		_currentPackIndex = -1;
		UISkillsInProgressAndUpcomingEvents uISkillsInProgressAndUpcomingEvents = UI.Get<UISkillsInProgressAndUpcomingEvents>(base.PlayerOwnerIndex);
		if (uISkillsInProgressAndUpcomingEvents.UITutorialOverlayStorycard.IsVisible)
		{
			uISkillsInProgressAndUpcomingEvents.ShowTutorialStorycardOverlay(show: false);
			_tutorialInProgress = true;
		}
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		TutorialOverlay.IsVisible = _tutorialInProgress && _currentPackIndex == -1;
		LabelHeaderText.gameObject.SetActive(!_tutorialInProgress);
		StoryCards storyCards = Settings.Get<StoryCards>();
		List<AssetSavedGameStoryCardHandData> storyCards2 = HouseholdManager.Instance.CurrentHousehold.Data.StoryCards;
		if (_currentHandIndex >= storyCards2.Count)
		{
			HouseholdManager.Instance.CurrentHousehold.Data.StoryCardsReady = false;
			HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
			storyCards2.Clear();
			Hide();
			return;
		}
		AssetSavedGameStoryCardHandData assetSavedGameStoryCardHandData = storyCards2[_currentHandIndex];
		if (_currentPackIndex != -1)
		{
			AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement = assetSavedGameStoryCardHandData.ElementsInHand[_currentPackIndex];
			List<AssetSavedGameStoryCardHandDataElement> cardsInPack = StoryCardManager.Instance.GetCardsInPack(assetSavedGameStoryCardHandData.ElementsInHand, assetSavedGameStoryCardHandDataElement.PackGUID);
			int num = 0;
			foreach (AssetSavedGameStoryCardHandDataElement item in cardsInPack)
			{
				if (item.Consumed)
				{
					num++;
				}
			}
			int num2 = 1;
			if ((num >= num2 || num >= cardsInPack.Count) && !IsCurrentlyAnimatingPickedCard)
			{
				_currentPackIndex = -1;
			}
		}
		else
		{
			int num3 = 0;
			AssetSavedGameStoryCardHandDataElement[] elementsInHand = assetSavedGameStoryCardHandData.ElementsInHand;
			for (int i = 0; i < elementsInHand.Length; i++)
			{
				if (elementsInHand[i].Consumed)
				{
					num3++;
				}
			}
			int num4 = 1;
			if ((num3 >= num4 || num3 >= assetSavedGameStoryCardHandData.ElementsInHand.Length) && !IsCurrentlyAnimatingPickedCard)
			{
				_currentHandIndex++;
			}
		}
		if (_currentPackIndex != -1)
		{
			AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement2 = assetSavedGameStoryCardHandData.ElementsInHand[_currentPackIndex];
			TranslatedTextHeaderText.Key = "StoryCardPack_" + storyCards.GetStoryCardPackByGUID(assetSavedGameStoryCardHandDataElement2.PackGUID).DisplayName;
		}
		else
		{
			TranslatedTextHeaderText.Key = "StoryCardHand_" + storyCards.GetStoryCardHandByGUID(assetSavedGameStoryCardHandData.HandGUID).DisplayName;
		}
		int index = 0;
		int num5 = 0;
		foreach (AssetSavedGameStoryCardHandData item2 in storyCards2)
		{
			UIStoryCardOffer orReplaceItemAtIndex = UIListCardOffers.GetOrReplaceItemAtIndex<UIStoryCardOffer>(index++);
			orReplaceItemAtIndex.Init(this, item2.ElementsInHand, 0uL);
			orReplaceItemAtIndex.UIContainer.IsVisible = _currentHandIndex == num5 && _currentPackIndex == -1;
			int num6 = 0;
			AssetSavedGameStoryCardHandDataElement[] elementsInHand = item2.ElementsInHand;
			foreach (AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement3 in elementsInHand)
			{
				if (assetSavedGameStoryCardHandDataElement3.IsAPack)
				{
					List<AssetSavedGameStoryCardHandDataElement> cardsInPack2 = StoryCardManager.Instance.GetCardsInPack(item2.ElementsInHand, assetSavedGameStoryCardHandDataElement3.PackGUID);
					UIStoryCardOffer orReplaceItemAtIndex2 = UIListCardOffers.GetOrReplaceItemAtIndex<UIStoryCardOffer>(index++);
					orReplaceItemAtIndex2.Init(this, cardsInPack2.ToArray(), assetSavedGameStoryCardHandDataElement3.PackGUID);
					orReplaceItemAtIndex2.UIContainer.IsVisible = _currentHandIndex == num5 && _currentPackIndex == num6;
				}
				num6++;
			}
			num5++;
		}
		UIListCardOffers.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		TutorialOverlay.transform.SetAsLastSibling();
	}

	public void OnCardSelected(AssetSavedGameStoryCardHandDataElement elementData)
	{
		_lastTimePickedACard = Time.unscaledTime;
		elementData.Consumed = true;
		StoryCardManager.Instance.ProcessCardOutcomes(elementData);
		Settings.Get<Audio>().LiveMode.AudioStoryCardsPicked.Play();
	}

	public void OnPackSelected(AssetSavedGameStoryCardHandDataElement elementData, int packIndex)
	{
		elementData.Consumed = true;
		_currentPackIndex = packIndex;
		Settings.Get<Audio>().LiveMode.AudioStoryCardsPackOpen.Play();
	}

	public override void Back()
	{
		if (!_tutorialInProgress && _currentPackIndex == -1)
		{
			Hide();
		}
	}

	public override void Hide()
	{
		base.Hide();
		_tutorialInProgress = false;
	}
}
