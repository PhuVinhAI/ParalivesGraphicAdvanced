namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Page
{
	public ulong GUID;

	[TranslatedText(null, "")]
	public string DisplayName;

	public PageElement[] Elements;

	[AssetInspector(AssetType.Texture)]
	public ulong PageIcon;

	[SettingItemReference(typeof(Pages), "AllPages", true)]
	public ulong ParentPage;
}
