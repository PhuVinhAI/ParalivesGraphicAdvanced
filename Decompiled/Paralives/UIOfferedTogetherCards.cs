using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIOfferedTogetherCards : MonoBehaviour
{
	public UIList TogetherCardsList;

	public bool CardsShown { get; set; }

	public void ShowOfferedCards(ulong character, SocialGroup socialGroup)
	{
		List<TogetherCardChoice> offeredCards = socialGroup.CharacterChoices[character];
		CreateCards(offeredCards, character, socialGroup.GUID);
	}

	public void ShowStorytellerCards(SocialGroup socialGroup)
	{
		List<TogetherCardChoice> storytellerChoices = socialGroup.StorytellerChoices;
		CreateCards(storytellerChoices, 0uL, socialGroup.GUID);
	}

	private void CreateCards(List<TogetherCardChoice> offeredCards, ulong characterGUID, ulong socialGroupGUID)
	{
		if (CardsShown)
		{
			return;
		}
		CardsShown = true;
		int num = 0;
		foreach (TogetherCardChoice offeredCard in offeredCards)
		{
			UITogetherCard itemAtIndex = TogetherCardsList.GetItemAtIndex<UITogetherCard>(num);
			itemAtIndex.Canvas.alpha = 1f;
			itemAtIndex.Init(offeredCard.CardGUID, offeredCards.Count - num, characterGUID, socialGroupGUID, offeredCard.Characters, offeredCard.SkinGUID, offeredCard.RequestGUID);
			num++;
		}
		TogetherCardsList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public IEnumerator OnCardPicked(bool hideAll, ulong cardToKeep)
	{
		if (!CardsShown)
		{
			yield break;
		}
		float timer = 0f;
		while (timer <= 1f)
		{
			foreach (UITogetherCard currentItem in TogetherCardsList.CurrentItems)
			{
				currentItem.Interactable = false;
				if (hideAll)
				{
					currentItem.Canvas.alpha = 1f - timer;
				}
				else if (currentItem.CardGUID != cardToKeep)
				{
					currentItem.Canvas.alpha = 1f - timer;
				}
				else
				{
					currentItem.Canvas.alpha = 1f;
				}
			}
			timer += Time.unscaledDeltaTime * 5f;
			yield return new WaitForEndOfFrame();
		}
		foreach (UITogetherCard currentItem2 in TogetherCardsList.CurrentItems)
		{
			currentItem2.Interactable = false;
			if (hideAll)
			{
				currentItem2.Canvas.alpha = 0f;
			}
			else if (currentItem2.CardGUID != cardToKeep)
			{
				currentItem2.Canvas.alpha = 0f;
			}
			else
			{
				currentItem2.Canvas.alpha = 1f;
			}
		}
	}
}
