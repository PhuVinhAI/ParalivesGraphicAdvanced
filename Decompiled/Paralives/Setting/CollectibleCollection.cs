namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CollectibleCollection
{
	public ulong GUID;

	[TranslatedText("CollectibleCollection_", "")]
	public string DisplayName;

	[Tooltip("If true, these items will be formatted as proper nouns in certain languages")]
	public bool NeedsNameFormatting;
}
