using System.Collections.Generic;
using UnityEngine;

public class SmallCharacterThumbnailList : UIList
{
	[Header("Leave at 0 for no limit")]
	public int CharactersShownLimit;

	[Header("Tooltip")]
	public bool GetLiveModeDebugCharacterTooltip;

	public void UpdateCharacters(List<AssetCharacter> characters)
	{
		int num = characters.Count;
		if (CharactersShownLimit > 0)
		{
			num = ((characters.Count > CharactersShownLimit) ? CharactersShownLimit : characters.Count);
		}
		for (int i = 0; i < num; i++)
		{
			SmallCharacterThumbnailListItem orReplaceItemAtIndex = GetOrReplaceItemAtIndex<SmallCharacterThumbnailListItem>(i);
			orReplaceItemAtIndex.Thumbnail.InitCharacter(characters[i]);
			if (orReplaceItemAtIndex.Tooltip != null)
			{
				orReplaceItemAtIndex.Tooltip.enabled = GetLiveModeDebugCharacterTooltip;
				if (GetLiveModeDebugCharacterTooltip && orReplaceItemAtIndex.IsMouseHovered)
				{
					orReplaceItemAtIndex.Tooltip.TextToShow = CharacterManager.Instance.GetLiveModeDebugCharacterTooltip(characters[i]);
				}
			}
		}
		if (CharactersShownLimit > 0 && characters.Count > CharactersShownLimit)
		{
			GetOrReplaceItemAtIndex<UIOverflowExtraCharacters>(num).Init(characters.GetRange(num, characters.Count - num));
			num++;
		}
		DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public void UpdateCharacter(AssetCharacter character)
	{
		if (character == null)
		{
			DeactivateAndPoolAllItems();
			return;
		}
		GetItemAtIndex<SmallCharacterThumbnailListItem>(0).Thumbnail.InitCharacter(character);
		DeactivateAndPoolAllItemsAtIndexAndAfter(1);
	}

	public void UpdateCharacter(ulong character)
	{
		if (character == 0L)
		{
			DeactivateAndPoolAllItems();
		}
		else
		{
			UpdateCharacter(AssetManager.Instance.GetCharacter(character));
		}
	}

	public void UpdateCharacters(List<ulong> characters)
	{
		if (characters == null)
		{
			DeactivateAndPoolAllItems();
			return;
		}
		List<AssetCharacter> list = new List<AssetCharacter>();
		foreach (ulong character in characters)
		{
			list.Add(AssetManager.Instance.GetCharacter(character));
		}
		UpdateCharacters(list);
	}
}
