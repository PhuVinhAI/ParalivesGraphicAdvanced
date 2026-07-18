namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemAdditionalSlotRules
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong SlotType;

	public bool NeedsAllSlotsToBeFree;

	public bool NeedsContiguousSlots;

	[VisibilityBasedOnBoolField("NeedsContiguousSlots", true)]
	public int NbContiguousSlotsRequired;
}
