namespace Setting;

public class ItemSlots : SettingBase
{
	public ItemSlotType[] ItemSlotTypes;

	[Tooltip("The GUID of the slot that will be used for generic items that don't have a specific slot assigned.")]
	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong GenericSlotGUID;

	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong InteractionOnCharacterRestrictedOnItemSlotGUID;

	public ItemSlotType GetSlotByGUID(ulong GUID)
	{
		ItemSlotType[] itemSlotTypes = ItemSlotTypes;
		foreach (ItemSlotType itemSlotType in itemSlotTypes)
		{
			if (itemSlotType.GUID == GUID)
			{
				return itemSlotType;
			}
		}
		return null;
	}

	public string GetSlotDisplayName(ulong GUID)
	{
		ItemSlotType[] itemSlotTypes = ItemSlotTypes;
		foreach (ItemSlotType itemSlotType in itemSlotTypes)
		{
			if (itemSlotType.GUID == GUID)
			{
				return itemSlotType.DisplayName;
			}
		}
		return null;
	}
}
