namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CompanyTag
{
	public ulong GUID;

	[TranslatedText("CompanyTagName_", "")]
	public string DisplayName;

	[TranslatedText("CompanyTagDescription_", "DisplayName")]
	public ulong Description;
}
