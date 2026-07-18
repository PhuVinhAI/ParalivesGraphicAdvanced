using Unity.Mathematics;

namespace Setting;

public class ParaLiftGammaGain
{
	[Slider(0f, 5f)]
	[Round(2)]
	public float4 Lift;

	[Slider(0f, 5f)]
	[Round(2)]
	public float4 Gamma;

	[Slider(0f, 5f)]
	[Round(2)]
	public float4 Gain;
}
