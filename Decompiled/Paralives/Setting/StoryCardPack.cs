namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StoryCardPack
{
	public ulong GUID;

	[TranslatedText("StoryCardPack_", "")]
	public string DisplayName;

	[TranslatedText("StoryCardPackDescription_", "DisplayName")]
	public ulong PackDescription;

	[AssetInspector(AssetType.Texture)]
	public ulong PackImage;

	public int NumberOfCardsInPack;
}
