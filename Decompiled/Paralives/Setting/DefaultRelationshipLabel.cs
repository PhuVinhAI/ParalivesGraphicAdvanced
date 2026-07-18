namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("Label", "")]
public class DefaultRelationshipLabel
{
	[AlwaysHidden]
	public ulong GUID;

	public ContextRequirement[] Requirements;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong Label;
}
