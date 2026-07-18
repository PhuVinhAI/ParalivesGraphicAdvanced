namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AudioMaterial
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] MustHaveAnyTags;

	[SettingItemReference(typeof(Surfaces), "SurfaceGroups", true)]
	public UlongAndGuid[] MustHaveAnyGroup;
}
