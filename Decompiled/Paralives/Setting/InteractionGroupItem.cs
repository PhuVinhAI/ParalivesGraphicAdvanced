namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("Interaction", "Group")]
public class InteractionGroupItem
{
	[AlwaysHidden]
	public ulong GUID;

	public InteractionItemType Type;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong Group;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong Interaction;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public bool IsNestedNameDifferentThanInteractionName;

	[VisibilityBasedOnBoolField("IsNestedNameDifferentThanInteractionName", true)]
	[TranslatedText("NestedInteraction_", "")]
	public string DisplayNameOfNestedInteraction;

	public string NestedNameTranslationKey => "NestedInteraction_" + DisplayNameOfNestedInteraction;
}
