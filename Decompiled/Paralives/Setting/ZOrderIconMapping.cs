namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("ZOrderGUID", "")]
public class ZOrderIconMapping
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Equipment), "ZOrderLayers", true)]
	public ulong ZOrderGUID;

	[AssetInspector(AssetType.Texture)]
	public ulong TextureIconGUID;
}
