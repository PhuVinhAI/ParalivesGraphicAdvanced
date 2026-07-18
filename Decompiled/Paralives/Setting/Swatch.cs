using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
public class Swatch
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	public SwatchColor[] SwatchColors;

	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	[SettingItemReference(typeof(Patterns), "PatternItems", true)]
	public ulong Pattern;

	[SettingItemReference(typeof(Genetics), "AllPhenotypes", true)]
	public ulong Phenotype;

	public bool UserCreated;

	public Color[] GetColors()
	{
		if (SwatchColors == null || SwatchColors.Length == 0)
		{
			return SwatchManager.Instance.GetNullColors();
		}
		Color[] array = new Color[SwatchColors.Length];
		for (int i = 0; i < SwatchColors.Length; i++)
		{
			array[i] = SwatchColors[i].GetColor();
		}
		return array;
	}

	public ulong[] GetSurfaceOverrides()
	{
		if (SwatchColors == null || SwatchColors.Length == 0)
		{
			return new ulong[4];
		}
		ulong[] array = new ulong[4];
		for (int i = 0; i < SwatchColors.Length; i++)
		{
			if (i < array.Length)
			{
				array[i] = SwatchColors[i].SurfaceOverride;
			}
		}
		return array;
	}

	public bool HasSameColors(Color[] colors)
	{
		if (SwatchColors == null || colors == null || SwatchColors.Length != colors.Length)
		{
			return false;
		}
		Color[] colors2 = GetColors();
		for (int i = 0; i < colors2.Length; i++)
		{
			if (colors2[i] != colors[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool HasSameSurfaceOverrides(ulong[] surfaces)
	{
		if (SwatchColors == null || SwatchColors.Length == 0)
		{
			return false;
		}
		ulong[] surfaceOverrides = GetSurfaceOverrides();
		for (int i = 0; i < surfaceOverrides.Length; i++)
		{
			if (surfaceOverrides[i] != surfaces[i])
			{
				return false;
			}
		}
		return true;
	}
}
