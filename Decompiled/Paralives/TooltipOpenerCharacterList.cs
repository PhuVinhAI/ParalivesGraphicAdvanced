using System.Collections.Generic;
using UnityEngine;

public class TooltipOpenerCharacterList : TooltipOpenerBase
{
	public List<ulong> CharacterGUIDs { get; set; }

	public List<AssetCharacter> Characters { get; set; }

	protected override void OnShowTooltip()
	{
		if ((CharacterGUIDs == null || CharacterGUIDs.Count == 0) && (Characters == null || Characters.Count == 0))
		{
			return;
		}
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			if (Characters == null || Characters.Count == 0)
			{
				UI.Get<UITooltipSmallCharacterThumbnailList>(playerIndex).Show(GetComponent<RectTransform>(), CharacterGUIDs);
			}
			else
			{
				UI.Get<UITooltipSmallCharacterThumbnailList>(playerIndex).Show(GetComponent<RectTransform>(), Characters);
			}
		}
		else
		{
			Debug.Log("Could not open tooltip with TooltipOpenerSimple because a parent UIWindow could not be found.");
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipSmallCharacterThumbnailList>(playerIndex)?.Hide();
		}
	}
}
