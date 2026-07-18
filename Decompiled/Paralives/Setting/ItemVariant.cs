namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemVariant
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemVariantGUID;

	public bool UseSurfaceThumbnailTexture;

	[VisibilityBasedOnBoolField("UseSurfaceThumbnailTexture", true)]
	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong VariantSurface;
}
