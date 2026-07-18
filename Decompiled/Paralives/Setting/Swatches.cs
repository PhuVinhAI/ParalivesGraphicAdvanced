namespace Setting;

[GenerateSettingAPI]
public class Swatches : SettingBase
{
	public SwatchGroup[] SwatchGroups;

	public Swatch[] AllSwatches;

	public Palette[] Palettes;

	public PaletteColor[] PaletteColors;

	public ColorZoneName[] ColorZoneNames;

	public AutoRecoloringRule[] AutoColoingRules;

	public static bool SwatchListModDirty;

	public static bool PaletteModDirty;

	public static bool AutoColoringModDirty;

	public override void OnCompiled()
	{
		SwatchListModDirty = true;
	}

	public Swatch GetSwatchByGUID(ulong GUID)
	{
		Swatch[] allSwatches = AllSwatches;
		foreach (Swatch swatch in allSwatches)
		{
			if (swatch.GUID == GUID)
			{
				return swatch;
			}
		}
		return null;
	}

	public (Swatch swatch, int index) GetSwatchAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < AllSwatches.Length; i++)
		{
			if (AllSwatches[i].GUID == GUID)
			{
				return (swatch: AllSwatches[i], index: i);
			}
		}
		return (swatch: null, index: -1);
	}

	public (SwatchGroup swatchGroup, int index) GetSwatchGroupAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < SwatchGroups.Length; i++)
		{
			if (SwatchGroups[i].GUID == GUID)
			{
				return (swatchGroup: SwatchGroups[i], index: i);
			}
		}
		return (swatchGroup: null, index: -1);
	}

	public Palette GetPaletteByGUID(ulong GUID)
	{
		Palette[] palettes = Palettes;
		foreach (Palette palette in palettes)
		{
			if (palette.GUID == GUID)
			{
				return palette;
			}
		}
		return null;
	}

	public PaletteColor GetPaletteColorByGUID(ulong GUID)
	{
		PaletteColor[] paletteColors = PaletteColors;
		foreach (PaletteColor paletteColor in paletteColors)
		{
			if (paletteColor.GUID == GUID)
			{
				return paletteColor;
			}
		}
		return null;
	}

	public ColorZoneName GetColorZoneNameByGUID(ulong GUID)
	{
		ColorZoneName[] colorZoneNames = ColorZoneNames;
		foreach (ColorZoneName colorZoneName in colorZoneNames)
		{
			if (colorZoneName.GUID == GUID)
			{
				return colorZoneName;
			}
		}
		return null;
	}

	public (AutoRecoloringRule autoColoringRule, int index) GetAutoRecoloringRuleByGUID(ulong GUID)
	{
		for (int i = 0; i < AutoColoingRules.Length; i++)
		{
			if (AutoColoingRules[i].GUID == GUID)
			{
				return (autoColoringRule: AutoColoingRules[i], index: i);
			}
		}
		return (autoColoringRule: null, index: -1);
	}
}
