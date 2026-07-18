using System;
using UnityEngine;

[Serializable]
public struct LABColor
{
	public float L;

	public float A;

	public float B;

	public static float Distance(LABColor a, LABColor b)
	{
		return Mathf.Sqrt(Mathf.Pow(a.L - b.L, 2f) + Mathf.Pow(a.A - b.A, 2f) + Mathf.Pow(a.B - b.B, 2f));
	}

	public static LABColor RGBtoLab(Color c)
	{
		float num = 0.9505f;
		float num2 = 1f;
		float num3 = 1.089f;
		float r = c.r;
		float g = c.g;
		float b = c.b;
		float num4 = ((r > 0.04045f) ? Mathf.Pow((r + 0.055f) / 1.055f, 2.2f) : (r / 12.92f));
		float num5 = ((g > 0.04045f) ? Mathf.Pow((g + 0.055f) / 1.055f, 2.2f) : (g / 12.92f));
		float num6 = ((b > 0.04045f) ? Mathf.Pow((b + 0.055f) / 1.055f, 2.2f) : (b / 12.92f));
		float num7 = num4 * 0.4124f + num5 * 0.3576f + num6 * 0.1805f;
		float num8 = num4 * 0.2126f + num5 * 0.7152f + num6 * 0.0722f;
		float num9 = num4 * 0.0193f + num5 * 0.1192f + num6 * 0.9505f;
		num7 = ((num7 > 0.9505f) ? 0.9505f : ((num7 < 0f) ? 0f : num7));
		num8 = ((num8 > 1f) ? 1f : ((num8 < 0f) ? 0f : num8));
		num9 = ((num9 > 1.089f) ? 1.089f : ((num9 < 0f) ? 0f : num9));
		LABColor result = default(LABColor);
		float num10 = num7 / num;
		float num11 = num8 / num2;
		float num12 = num9 / num3;
		num10 = ((num10 > 0.008856f) ? Mathf.Pow(num10, 1f / 3f) : (7.787f * num10 + 0.13793103f));
		num11 = ((num11 > 0.008856f) ? Mathf.Pow(num11, 1f / 3f) : (7.787f * num11 + 0.13793103f));
		num12 = ((num12 > 0.008856f) ? Mathf.Pow(num12, 1f / 3f) : (7.787f * num12 + 0.13793103f));
		result.L = 116f * num11 - 16f;
		result.A = 500f * (num10 - num11);
		result.B = 200f * (num11 - num12);
		return result;
	}

	public static Color LabToRGB(LABColor lab)
	{
		float num = 0.9505f;
		float num2 = 1f;
		float num3 = 1.089f;
		float num4 = 0.20689656f;
		float num5 = (lab.L + 16f) / 116f;
		float num6 = num5 + lab.A / 500f;
		float num7 = num5 - lab.B / 200f;
		float num8 = ((num6 > num4) ? (num * (num6 * num6 * num6)) : ((num6 - 0.13793103f) * 3f * (num4 * num4) * num));
		float num9 = ((num5 > num4) ? (num2 * (num5 * num5 * num5)) : ((num5 - 0.13793103f) * 3f * (num4 * num4) * num2));
		float num10 = ((num7 > num4) ? (num3 * (num7 * num7 * num7)) : ((num7 - 0.13793103f) * 3f * (num4 * num4) * num3));
		float num11 = num8 * 3.241f - num9 * 1.5374f - num10 * 0.4986f;
		float num12 = (0f - num8) * 0.9692f + num9 * 1.876f - num10 * 0.0416f;
		float num13 = num8 * 0.0556f - num9 * 0.204f + num10 * 1.057f;
		num11 = ((num11 <= 0.0031308f) ? (12.92f * num11) : (1.055f * Mathf.Pow(num11, 5f / 12f) - 0.055f));
		num12 = ((num12 <= 0.0031308f) ? (12.92f * num12) : (1.055f * Mathf.Pow(num12, 5f / 12f) - 0.055f));
		num13 = ((num13 <= 0.0031308f) ? (12.92f * num13) : (1.055f * Mathf.Pow(num13, 5f / 12f) - 0.055f));
		num11 = ((num11 < 0f) ? 0f : num11);
		num12 = ((num12 < 0f) ? 0f : num12);
		num13 = ((num13 < 0f) ? 0f : num13);
		return new Color(num11, num12, num13);
	}

	public Color ToColor()
	{
		return LabToRGB(this);
	}
}
