using UnityEngine;

namespace Setting;

public class ParaColorAdjustments
{
	public float PostExposure;

	[Slider(-100f, 100f)]
	[Round(1)]
	public float Contrast;

	public Color ColorFilter = Color.white;

	[Slider(-180f, 180f)]
	[Round(1)]
	public float HueShift;

	[Slider(-100f, 100f)]
	[Round(1)]
	public float Saturation;
}
