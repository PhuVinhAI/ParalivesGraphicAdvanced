using System.Collections.Generic;
using TMPro;

public class UIOverflowExtraCharacters : UIListItemBase
{
	public TextMeshProUGUI ExtraLabel;

	public TooltipOpenerCharacterList TooltipOpener;

	public void Init(List<ulong> characters)
	{
		ExtraLabel.text = $"+{characters.Count}";
		TooltipOpener.CharacterGUIDs = characters;
	}

	public void Init(List<AssetCharacter> characters)
	{
		ExtraLabel.text = $"+{characters.Count}";
		TooltipOpener.Characters = characters;
	}
}
