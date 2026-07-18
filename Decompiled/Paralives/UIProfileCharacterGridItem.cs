public class UIProfileCharacterGridItem : UIListItemBase
{
	public CharacterThumbnail Thumbnail;

	public TooltipOpenerSimple Tooltip;

	public void Refresh(AssetCharacter assetCharacter, string label)
	{
		Thumbnail.InitCharacter(assetCharacter);
		Tooltip.TextToShow = assetCharacter.Data.FullName + ", " + label;
	}
}
