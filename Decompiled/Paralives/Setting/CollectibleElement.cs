namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CollectibleElement
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Texture;

	[SettingItemReference(typeof(Collectibles), "Categories", true)]
	public ulong CollectibleCategory;

	public int PageIndex;

	[SettingItemReference(typeof(ItemSpawnerGroups), "AllItemSpawnerRarityLevels", true)]
	public ulong Rarity;

	public bool ForceThisStamp;
}
