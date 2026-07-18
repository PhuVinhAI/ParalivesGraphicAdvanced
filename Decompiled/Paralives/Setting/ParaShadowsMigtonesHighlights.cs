using Unity.Mathematics;

namespace Setting;

public class ParaShadowsMigtonesHighlights
{
	[Slider(0f, 5f)]
	[Round(2)]
	public float4 Shadows;

	[Slider(0f, 5f)]
	[Round(2)]
	public float4 Midtones;

	[Slider(0f, 5f)]
	[Round(2)]
	public float4 Highlights;

	public float ShadowStart;

	public float ShadowEnd;

	public float HighlightStart;

	public float HighlightEnd;
}
