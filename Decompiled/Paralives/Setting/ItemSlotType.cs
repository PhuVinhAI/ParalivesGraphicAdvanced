namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemSlotType
{
	public ulong GUID;

	public string DisplayName;

	public bool SlotUsedForBedDeformation;

	public ItemAdditionalSlotRules[] AdditionalSlotRules;
}
