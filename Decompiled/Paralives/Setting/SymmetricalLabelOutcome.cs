namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SymmetricalLabelOutcome
{
	[AlwaysHidden]
	public ulong GUID;

	public SymmetricalLabelOutcomeType Type;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong LabelToAdd;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong LabelWithOtherCharacter;
}
