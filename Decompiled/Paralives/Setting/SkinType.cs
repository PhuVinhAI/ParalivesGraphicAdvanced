namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SkinType
{
	public ulong GUID;

	public string DisplayName;

	[TranslatedText("Skin_Menu_Title_", "DisplayName")]
	public ulong TitleLabel;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public UlongAndGuid[] ShownProperties;

	public bool OneStepSelect;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SortByProperty;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong GroupByProperty;
}
