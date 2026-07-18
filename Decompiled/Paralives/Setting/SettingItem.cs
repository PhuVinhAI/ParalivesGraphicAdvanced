namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SettingItem
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong IconTextureGUID;

	public SettingClass[] ClassesToInclude;
}
