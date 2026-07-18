namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemThumbnailOverrideCameraSettings
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] OverrideTags;

	public ItemThumbnailCameraSettings CameraSettings;
}
