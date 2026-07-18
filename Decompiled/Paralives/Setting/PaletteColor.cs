using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PaletteColor
{
	public ulong GUID;

	[TranslatedText("PaletteColor_", "")]
	public string DisplayName;

	public Color Color;

	[SettingItemReference(typeof(Swatches), "Palettes", true)]
	public ulong Palette;

	public string TranslationKey => "PaletteColor_" + DisplayName;
}
