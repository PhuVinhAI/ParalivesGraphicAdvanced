using Setting;
using UnityEngine;

public static class ColorArrayExtensions
{
	public static SwatchColor[] ToSwatchColors(this Color[] colors)
	{
		SwatchColor[] array = new SwatchColor[colors.Length];
		for (int i = 0; i < colors.Length; i++)
		{
			array[i] = new SwatchColor
			{
				GUID = AssetManager.GetNewGUID(),
				Color = colors[i]
			};
		}
		return array;
	}
}
