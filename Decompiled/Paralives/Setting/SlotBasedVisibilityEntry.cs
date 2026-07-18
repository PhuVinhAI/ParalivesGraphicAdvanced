namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("EquipmentSlot", "")]
public class SlotBasedVisibilityEntry
{
	public ulong GUID;

	[SettingItemReference(typeof(Equipment), "EquipmentSlots", true)]
	public ulong EquipmentSlot;

	public bool MustBeOccupied;
}
