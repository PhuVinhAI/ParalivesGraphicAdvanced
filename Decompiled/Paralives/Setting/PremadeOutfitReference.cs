namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnAssetName("OutfitAsset")]
public class PremadeOutfitReference
{
	[AlwaysHidden]
	public ulong GUID;

	[AssetInspector(AssetType.Outfit)]
	public ulong OutfitAsset;

	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong OutfitType;

	[SettingItemReference(typeof(CharacterOutfits), "OutfitLifeStages", true)]
	public ulong LifeStage;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong Gender;
}
