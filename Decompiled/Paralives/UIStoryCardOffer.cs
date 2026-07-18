using UnityEngine;

public class UIStoryCardOffer : UIListItemBase
{
	[Header("References")]
	public UIContainer UIContainer;

	public UIList UIListCardsOffered;

	private UIStoryCards _uiStoryCards;

	public void Init(UIStoryCards uiStoryCards, AssetSavedGameStoryCardHandDataElement[] elementsToShow, ulong inPack)
	{
		_uiStoryCards = uiStoryCards;
		int index = 0;
		for (int i = 0; i < elementsToShow.Length; i++)
		{
			AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement = elementsToShow[i];
			if (assetSavedGameStoryCardHandDataElement.InPackGUID == inPack)
			{
				UIListCardsOffered.GetOrReplaceItemAtIndex<UIStoryCard>(index++).Init(_uiStoryCards, this, assetSavedGameStoryCardHandDataElement, i);
			}
		}
		UIListCardsOffered.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}
}
