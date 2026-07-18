namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class NeedAlternatePresentation
{
	public ulong GUID;

	[TranslatedText("NeedDescription_Alternate_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;

	[AssetInspector(AssetType.Texture)]
	public ulong AlternateIcon;
}
