namespace Setting;

public class ItemPlacementSlots : SettingBase
{
	public ItemPlacementSlotTag[] Tags;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong[] UniversalInvalidTags;

	public ItemPlacementSlotTag GetTagByGUID(ulong GUID)
	{
		ItemPlacementSlotTag[] tags = Tags;
		foreach (ItemPlacementSlotTag itemPlacementSlotTag in tags)
		{
			if (itemPlacementSlotTag.GUID == GUID)
			{
				return itemPlacementSlotTag;
			}
		}
		return null;
	}

	public string GetSlotDisplayName(ulong GUID)
	{
		ItemPlacementSlotTag[] tags = Tags;
		foreach (ItemPlacementSlotTag itemPlacementSlotTag in tags)
		{
			if (itemPlacementSlotTag.GUID == GUID)
			{
				return itemPlacementSlotTag.DisplayName;
			}
		}
		return null;
	}
}
