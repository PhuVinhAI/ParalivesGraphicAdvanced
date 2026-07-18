namespace Setting;

[ClassGUID("GUID", "CategoryName", "")]
public class ControlPanelCategoryItem
{
	public ulong GUID;

	public string CategoryName;

	[AssetInspector(AssetType.Texture)]
	public ulong IconTextureGUID;

	public SettingItem[] Items;
}
