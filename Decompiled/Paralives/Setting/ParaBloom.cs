using UnityEngine;

namespace Setting;

public class ParaBloom
{
	public float Threshold = 0.9f;

	public float Intensity;

	[Slider(0f, 100f)]
	[Round(1)]
	public float Scatter = 0.7f;

	public Color Tint = Color.white;

	public int Clamp = 65472;

	public bool HighQualityFiltering;

	[Slider(0f, 16f)]
	public int SkipIterations = 1;

	[AssetInspector(AssetType.Texture)]
	public ulong LensDirtTexture;

	public float LensDirtIntensity;
}
