namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CatalogueItemRope
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong RopeItem;

	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong ItemLocator;
}
