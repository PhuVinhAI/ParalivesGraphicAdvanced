namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class EquipmentConflict
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Equipment), "EquipmentSlots", true)]
	public UlongAndGuid[] SlotsProcessingOrder;

	public EnumAndGuid<BodySides>[] SidesToConsider;
}
