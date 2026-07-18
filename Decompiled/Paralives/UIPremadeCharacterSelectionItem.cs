using UnityEngine;

public class UIPremadeCharacterSelectionItem : UIListItemBase
{
	public CharacterThumbnail CharacterThumbnail;

	public GameObject PatreonLabel;

	private UIPremadeCharacterSelection _premadeCharacterSelection;

	private ulong _characterGUID;

	public void Init(UIPremadeCharacterSelection premadeCharacterSelection, AssetCharacter character)
	{
		_premadeCharacterSelection = premadeCharacterSelection;
		if (character.IsDummy)
		{
			CharacterThumbnail.InitCharacter(null);
		}
		else
		{
			CharacterThumbnail.InitCharacter(character);
		}
		_characterGUID = character.GUID;
		PatreonLabel.SetActive(character.PatreonKey != "");
	}

	protected override void OnClick()
	{
		base.ParentUIList.DeselectAllItems();
		base.OnClick();
		base.IsOn = true;
		_premadeCharacterSelection.OnItemSelected(_characterGUID);
		ClickedAudio.PlayAudioContainer();
	}
}
