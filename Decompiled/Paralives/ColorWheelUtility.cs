using System;
using UnityEngine;

public static class ColorWheelUtility
{
	public static Color GetColorWheelPixel(Vector2 normalizedCoords)
	{
		float num = Vector2.Distance(normalizedCoords, new Vector2(0.5f, 0.5f));
		if (num > 0.5f)
		{
			return new Color(0f, 0f, 0f, 0f);
		}
		Vector2 vector = normalizedCoords - new Vector2(0.5f, 0.5f);
		float num2 = Mathf.Atan2(vector.x, vector.y) / (float)Math.PI * 180f;
		if (num2 < 0f)
		{
			num2 += 360f;
		}
		float h = num2 / 360f;
		float s = num * 2f;
		float v = 1f;
		return Color.HSVToRGB(h, s, v);
	}

	public static Vector2 GetColorWheelNormalizedCoordsFromColor(Color color)
	{
		Color.RGBToHSV(color, out var H, out var S, out var _);
		float num = S * 0.5f;
		float z = (0f - H) * 360f;
		return ((Vector2)(Quaternion.Euler(0f, 0f, z) * Vector2.up)).normalized * num;
	}

	public static Vector2 GetColorWheelNormalizedCoordsFromColor(HSVColor color)
	{
		float num = color.S * 0.5f;
		float z = (0f - color.H) * 360f;
		return ((Vector2)(Quaternion.Euler(0f, 0f, z) * Vector2.up)).normalized * num;
	}

	public static float GetColorDarknessRatioFromColor(Color color)
	{
		Color.RGBToHSV(color, out var _, out var _, out var V);
		return V;
	}
}
