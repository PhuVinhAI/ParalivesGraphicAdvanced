using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class GoalObjective
{
	public ulong GUID;

	[TranslatedText("GoalObjective_", "")]
	public string DisplayName;

	public float4 DisplayNameParameters;

	public GoalObjectiveType ObjectiveType;

	public bool ShowProgressionBar = true;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 0 }, false, false)]
	[Tooltip("If multiple requirements, progress of all requirements will be added over the same goal value. /!\\ Values or MinutesValues to compare should be the same.")]
	public ContextRequirement[] FulfillmentRequirements;

	[Tooltip("If true, relationship labels as rewards that have UsesThisRequirementToGiveLabels to true will use this EvaluateCharacters to give this label to non-request NPCs (i.e. lifegoals)")]
	public bool UsesThisRequirementToGiveLabels;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 0 }, false, false)]
	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public ulong LotTypeToZoomIn;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 0 }, false, false)]
	[SettingItemReference(typeof(Occupations), "AllCompanies", true)]
	public ulong LotCompanyToZoomIn;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 0 }, false, false)]
	public ulong LotGUIDToZoomIn;

	public Outcome HelpOutcome;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 1, 2 }, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemGUID;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 2 }, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong SkinGUID;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 1, 2 }, false, false)]
	public int ItemAmount = 1;

	[Tooltip("Item objectives will display as {item amount} {item name}, check this boolean to display a custom objective string instead of the item name")]
	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 1, 2 }, false, false)]
	public bool UseObjectiveDisplayNameAsDescription;

	[VisibilityBasedOnEnumField("ObjectiveType", new int[] { 3 }, false, false)]
	public int MoneyAmount;

	public string TranslationKey => "GoalObjective_" + DisplayName;
}
