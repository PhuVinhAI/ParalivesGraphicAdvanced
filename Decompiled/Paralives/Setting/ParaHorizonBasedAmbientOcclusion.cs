using HorizonBasedAmbientOcclusion.Universal;
using UnityEngine;

namespace Setting;

public class ParaHorizonBasedAmbientOcclusion
{
	public HBAO.Mode Mode;

	[Slider(0f, 5f)]
	[Round(2)]
	public float Radius;

	[Slider(0f, 0.5f)]
	[Round(3)]
	public float Bias;

	[Slider(0f, 4f)]
	[Round(2)]
	public float Intensity;

	public Color BaseColor;

	public HBAO.Quality Quality;

	public HBAO.DebugMode DebugMode;
}
