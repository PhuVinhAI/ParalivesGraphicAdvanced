namespace Setting;

public class ItemLocators : SettingBase
{
	public ItemLocatorTags[] Tags;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	[Tooltip("Tag to ignore when raycasting between locator and Root of item")]
	public UlongAndGuid[] TagsToIgnoreForRaycast;

	public ItemLocatorTags GetTagByGUID(ulong GUID)
	{
		ItemLocatorTags[] tags = Tags;
		foreach (ItemLocatorTags itemLocatorTags in tags)
		{
			if (itemLocatorTags.GUID == GUID)
			{
				return itemLocatorTags;
			}
		}
		return null;
	}

	public string GetLocatorDisplayName(ulong GUID)
	{
		ItemLocatorTags[] tags = Tags;
		foreach (ItemLocatorTags itemLocatorTags in tags)
		{
			if (itemLocatorTags.GUID == GUID)
			{
				return itemLocatorTags.DisplayName;
			}
		}
		return null;
	}
}
