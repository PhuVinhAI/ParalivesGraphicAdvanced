using System.Collections.Generic;
using Setting;
using UnityEngine;

public static class UIGeneticsColorUtils
{
	public static Dictionary<ulong, Color[]> CreatePalette(ulong[] phenotypeIDs)
	{
		Genetics genetics = Settings.Get<Genetics>();
		Dictionary<ulong, Color[]> dictionary = new Dictionary<ulong, Color[]>();
		Swatches swatchSettings = SwatchManager.SwatchSettings;
		foreach (ulong num in phenotypeIDs)
		{
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(num);
			ulong[] swatchesGUIDOfPhenotype = genetics.GetSwatchesGUIDOfPhenotype(num);
			if (swatchesGUIDOfPhenotype == null)
			{
				continue;
			}
			int num2 = swatchesGUIDOfPhenotype.Length;
			num2 = ((phenotypeByGUID.ExtraColorsForAlgorithm == null || phenotypeByGUID.ExtraColorsForAlgorithm.Length == 0) ? num2 : (num2 + phenotypeByGUID.ExtraColorsForAlgorithm.Length));
			Color[] array = new Color[num2];
			for (int j = 0; j < swatchesGUIDOfPhenotype.Length; j++)
			{
				array[j] = swatchSettings.GetSwatchByGUID(swatchesGUIDOfPhenotype[j]).SwatchColors[0].GetColor();
			}
			if (phenotypeByGUID.ExtraColorsForAlgorithm != null && phenotypeByGUID.ExtraColorsForAlgorithm.Length != 0)
			{
				for (int k = 0; k < phenotypeByGUID.ExtraColorsForAlgorithm.Length; k++)
				{
					array[swatchesGUIDOfPhenotype.Length + k] = phenotypeByGUID.ExtraColorsForAlgorithm[k];
				}
			}
			dictionary[num] = array;
		}
		return dictionary;
	}

	public static ClosestColor FindClosestColor(Color color, Dictionary<ulong, Color[]> presetPhenotypeColors, ColorSpace colorSpace)
	{
		ClosestColor result = default(ClosestColor);
		float num = float.PositiveInfinity;
		float num2 = 0f;
		foreach (KeyValuePair<ulong, Color[]> presetPhenotypeColor in presetPhenotypeColors)
		{
			Color[] value = presetPhenotypeColor.Value;
			foreach (Color color2 in value)
			{
				switch (colorSpace)
				{
				case ColorSpace.LAB:
					num2 = LABColor.Distance(LABColor.RGBtoLab(color), LABColor.RGBtoLab(color2));
					break;
				case ColorSpace.RGB:
					num2 = RGBDistance(color, color2);
					break;
				case ColorSpace.HSV:
					num2 = HSVDistance(color, color2);
					break;
				}
				if (num2 < num)
				{
					num = num2;
					result.Color = color2;
					result.PhenotypeID = presetPhenotypeColor.Key;
					result.Distance = num;
				}
			}
		}
		return result;
	}

	private static float RGBDistance(Color c1, Color c2)
	{
		return Mathf.Sqrt(Mathf.Pow(c1.r - c2.r, 2f) + Mathf.Pow(c1.g - c2.g, 2f) + Mathf.Pow(c1.b - c2.b, 2f));
	}

	private static float HSVDistance(Color c1, Color c2)
	{
		Color.RGBToHSV(c1, out var H, out var S, out var V);
		Color.RGBToHSV(c2, out var H2, out var S2, out var V2);
		return Mathf.Sqrt(Mathf.Pow(H - H2, 2f) + Mathf.Pow(S - S2, 2f) + Mathf.Pow(V - V2, 2f));
	}
}
