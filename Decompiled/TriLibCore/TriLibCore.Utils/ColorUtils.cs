using UnityEngine;

namespace TriLibCore.Utils;

public static class ColorUtils
{
	public static float SpecularToGlossiness(Color specularBase, float shinninessExponent)
	{
		float num = specularBase.r * 0.2125f + specularBase.g * 0.7154f + specularBase.b * 0.0721f;
		return 1f - Mathf.Sqrt(2f / (shinninessExponent * num + 2f));
	}

	public static float SpecularToMetallic(Color specularBase, Color defaultDiffuse)
	{
		Color color = defaultDiffuse;
		float num = 0.299f * Mathf.Pow(color.r, 2f) + 0.587f * Mathf.Pow(color.g, 2f) + 0.114f * Mathf.Pow(color.b, 2f);
		float num2 = 0.299f * Mathf.Pow(specularBase.r, 2f) + 0.587f * Mathf.Pow(specularBase.g, 2f) + 0.114f * Mathf.Pow(specularBase.b, 2f);
		float num3 = Mathf.Max(specularBase.r, Mathf.Max(specularBase.g, specularBase.b));
		float num4 = 1f - num3;
		float num5 = 0.04f;
		float num6 = num * (num4 / (1f - num5)) + num2 - 2f * num5;
		float num7 = num5 - num2;
		float num8 = Mathf.Sqrt(Mathf.Max(0f, num6 * num6 - 4f * num5 * num7));
		return Mathf.Clamp((0f - num6 + num8) / (2f * num5), 0f, 1f);
	}
}
