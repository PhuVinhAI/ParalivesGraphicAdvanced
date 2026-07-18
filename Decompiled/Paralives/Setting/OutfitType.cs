namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OutfitType
{
	public ulong GUID;

	[TranslatedText("OutfitType_", "")]
	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] Tags;

	public string TranslationKey => "OutfitType_" + DisplayName;
}
