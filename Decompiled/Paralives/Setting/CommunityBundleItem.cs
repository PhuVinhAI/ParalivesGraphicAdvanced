namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CommunityBundleItem
{
	public ulong GUID;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemToDonate;

	[VisibilityBasedOnUndefinedUlongField("ItemToDonate", false)]
	public bool ItemHasSkinRequirement;

	[VisibilityBasedOnBoolField("ItemHasSkinRequirement", true)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong ItemSkin;

	[VisibilityBasedOnUndefinedUlongField("ItemToDonate", false)]
	public bool ItemHasSellValueRequirement;

	[VisibilityBasedOnBoolField("ItemHasSellValueRequirement", true)]
	public int SellValueRequirement;

	[VisibilityBasedOnBoolField("ItemHasSellValueRequirement", true)]
	public ComparaisonOperator SellValueRule;

	[VisibilityBasedOnUndefinedUlongField("ItemToDonate", true)]
	public int MoneyAmountToDonate;

	public bool ItemMeetsRequirements(ulong itemGUID, ulong skinGUID, int price)
	{
		if (itemGUID != ItemToDonate)
		{
			return false;
		}
		if (ItemHasSkinRequirement && skinGUID != ItemSkin)
		{
			return false;
		}
		if (ItemHasSellValueRequirement && !ComparaisonService.Compare(SellValueRule, price, SellValueRequirement))
		{
			return false;
		}
		return true;
	}
}
