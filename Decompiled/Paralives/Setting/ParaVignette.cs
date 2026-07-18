using Unity.Mathematics;
using UnityEngine;

namespace Setting;

public class ParaVignette
{
	public Color Color = Color.black;

	public float2 Center = new float2(0.5f, 0.5f);

	[Slider(0f, 1f)]
	[Round(3)]
	public float Intensity;

	[Slider(0f, 1f)]
	[Round(3)]
	public float Smoothness = 0.2f;

	public bool Rounded;
}
