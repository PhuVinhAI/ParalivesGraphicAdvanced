namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ScrollingEnvironmentUnit
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItem;

	[Tooltip("A value of 0 makes it not spawn randomly")]
	public int RandomSpawnWeight;
}
