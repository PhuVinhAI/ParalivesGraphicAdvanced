using Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class BuildModeItemLayer
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] TagsInLayer;
}
