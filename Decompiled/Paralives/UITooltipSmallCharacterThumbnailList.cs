using System.Collections.Generic;
using UnityEngine;

public class UITooltipSmallCharacterThumbnailList : UIWindow
{
	public SmallCharacterThumbnailList CharacterList;

	public RectTransformPlacement TooltipPlacement;

	public void Show(RectTransform sourceRectTransform, List<ulong> characters)
	{
		if (characters != null)
		{
			CharacterList.UpdateCharacters(characters);
			Show();
			TooltipPlacement.Place(sourceRectTransform, 0.5f);
		}
	}

	public void Show(RectTransform sourceRectTransform, List<AssetCharacter> characters)
	{
		if (characters != null)
		{
			CharacterList.UpdateCharacters(characters);
			Show();
			TooltipPlacement.Place(sourceRectTransform, 0.5f);
		}
	}
}
