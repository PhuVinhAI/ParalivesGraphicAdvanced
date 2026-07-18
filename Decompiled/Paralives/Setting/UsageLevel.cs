namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class UsageLevel
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Bills), "BillableElements", true)]
	public ulong BillableElement;

	public float UnitUsagePerMinute;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] Tags;
}
