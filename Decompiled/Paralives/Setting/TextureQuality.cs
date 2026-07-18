namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TextureQuality
{
	public ulong GUID;

	[TranslatedText("Settings_VideoOptions_TextureQuality_", "")]
	public string DisplayName;

	public float TextureSizeRatio;
}
