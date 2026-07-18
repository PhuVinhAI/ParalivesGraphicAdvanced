namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("MustHaveTag", "")]
public class ItemFinderSubRule
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong MustHaveTag;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] ExtraMustHaveTags;

	public ContextRequirement[] Requirements;
}
