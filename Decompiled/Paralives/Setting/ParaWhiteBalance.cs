namespace Setting;

public class ParaWhiteBalance
{
	[Slider(-100f, 100f)]
	[Round(2)]
	public float Temperature;

	[Slider(-100f, 100f)]
	[Round(2)]
	public float Tint;
}
