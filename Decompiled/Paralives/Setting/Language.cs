namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Language
{
	public ulong GUID;

	public string DisplayName;

	public string Locale;

	[AssetInspector(AssetType.Mod)]
	public ulong LanguageModPackage;

	public bool NeedsToFormatArtworkNames;
}
