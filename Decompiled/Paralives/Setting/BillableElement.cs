namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class BillableElement
{
	public ulong GUID;

	[TranslatedText("BillableElement_", "")]
	public string DisplayName;

	public BillableElementType BillType;

	[VisibilityBasedOnEnumField("BillType", 1, false, false)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong[] StatesForActive;

	[VisibilityBasedOnEnumField("BillType", new int[] { 1, 2 }, false, false)]
	public float CostPerUnit;

	[TranslatedText("BillUnit_", "")]
	[VisibilityBasedOnEnumField("BillType", new int[] { 1, 2 }, false, false)]
	public string BillUnitDisplayName;

	[TranslatedText("BillUnitDescription_", "DisplayName")]
	[VisibilityBasedOnEnumField("BillType", new int[] { 2 }, false, false)]
	public ulong BillUnitDescription;

	[TranslatedText("BillLine_", "")]
	[VisibilityBasedOnEnumField("BillType", 0, false, false)]
	public string BillLineFormat;

	[VisibilityBasedOnEnumField("BillType", 0, false, false)]
	public ContextRequirement ContextRequirement;

	public bool UniquePerHousehold;

	public bool IsMasterState;
}
