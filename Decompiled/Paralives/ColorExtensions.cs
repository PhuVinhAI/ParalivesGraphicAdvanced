using UnityEngine;

public static class ColorExtensions
{
	public static Color BiliniearInterpolateColor(Color color0, Color color1, Color color2, Color color3, Vector2 t)
	{
		Color b = Color.Lerp(color1, color2, t.x);
		return Color.Lerp(Color.Lerp(color0, color3, t.x), b, t.y);
	}
}
