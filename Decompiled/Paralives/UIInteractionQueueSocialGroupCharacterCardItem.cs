using UnityEngine;

public class UIInteractionQueueSocialGroupCharacterCardItem : UIListItemBase
{
	[Header("References")]
	public CharacterThumbnail Thumbnail;

	public GameObject XThumbnailOverlay;

	public Color SelectedCharacterColor;

	public Color UnselectedCharacterColor;

	private AssetCharacter _character;

	public void UpdateVisual(AssetCharacter character, bool isSelectedCharacter, bool showXOverlay = false)
	{
		_character = character;
		Thumbnail.InitCharacter(character);
		Thumbnail.BackgroundImage.color = (isSelectedCharacter ? SelectedCharacterColor : UnselectedCharacterColor);
		XThumbnailOverlay.SetActive(showXOverlay);
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		PlayerSelectionManager.TrySelect(0, _character.GUID);
	}
}
