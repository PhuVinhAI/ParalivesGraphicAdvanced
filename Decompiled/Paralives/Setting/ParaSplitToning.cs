using UnityEngine;

namespace Setting;

public class ParaSplitToning
{
	public Color Shadows = Color.gray;

	public Color Highlights = Color.gray;

	[Slider(-100f, 100f)]
	[Round(2)]
	public float Balance;
}
