namespace Setting;

public class ParaPaniniProjection
{
	[Slider(0f, 1f)]
	[Round(2)]
	public float Distance;

	[Slider(0f, 1f)]
	[Round(2)]
	public float CropToFit;
}
