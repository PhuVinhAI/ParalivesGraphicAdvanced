using Unity.Mathematics;

namespace Setting;

public class ParaLensDistortion
{
	[Slider(-1f, 1f)]
	[Round(3)]
	public float Intensity;

	[Slider(0f, 1f)]
	[Round(3)]
	public float XMultiplier = 1f;

	[Slider(0f, 1f)]
	[Round(3)]
	public float YMultiplier = 1f;

	public float2 Center = new float2(0.5f, 0.5f);

	[Slider(0.01f, 5f)]
	[Round(3)]
	public float Scale = 1f;
}
