using System;
using UnityEngine;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class SwatchColor
{
	public ulong GUID;

	[Tooltip("Palette Color will be prioritized over the direct color")]
	[SettingItemReference(typeof(Swatches), "PaletteColors", true)]
	public ulong PaletteColor;

	[VisibilityBasedOnUndefinedUlongField("PaletteColor", true)]
	public Color Color;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong SurfaceOverride;

	public Color GetColor()
	{
		if (PaletteColor != 0L)
		{
			return SwatchManager.SwatchSettings.GetPaletteColorByGUID(PaletteColor).Color;
		}
		return Color;
	}
}
