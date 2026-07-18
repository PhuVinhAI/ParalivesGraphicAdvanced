using UnityEngine;

public class HSVColor
{
	public float H;

	public float S;

	public float V;

	public float A = 1f;

	public HSVColor(float h, float s, float v, float a = 1f)
	{
		H = h;
		S = s;
		V = v;
		A = a;
	}

	public Color AsRGB()
	{
		return Color.HSVToRGB(H, S, V);
	}

	public HSVColor(Color color)
	{
		Color.RGBToHSV(color, out H, out S, out V);
	}
}
