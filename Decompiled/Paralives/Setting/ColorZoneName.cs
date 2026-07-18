namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ColorZoneName
{
	public ulong GUID;

	[TranslatedText("ColorZoneName_", "")]
	public string DisplayName;

	public string TranslationKey => "ColorZoneName_" + DisplayName;
}
