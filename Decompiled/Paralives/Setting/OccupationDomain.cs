namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OccupationDomain
{
	public ulong GUID;

	[TranslatedText("OccupationDomain_", "")]
	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	public UsefulExpertise[] UsefulClassesForApplication;
}
