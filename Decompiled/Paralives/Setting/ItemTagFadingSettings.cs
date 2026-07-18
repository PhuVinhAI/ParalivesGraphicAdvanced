namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemTagFadingSettings
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong TagGUID;

	public bool CanOnlyFadeIfFacingItem;

	public bool OverrideFadeDistance;

	[VisibilityBasedOnBoolField("OverrideFadeDistance", true)]
	[Tooltip("This value can only be smaller than FreeCamera.DistanceToFadeInOwnedLot and FreeCamera.DistandeToFadeOutsideOwnedLot")]
	public float FadeDistance;
}
