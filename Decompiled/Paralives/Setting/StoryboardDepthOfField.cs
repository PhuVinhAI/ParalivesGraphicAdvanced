namespace Setting;

public class StoryboardDepthOfField
{
	public float FocusDistance = 6f;

	[Round(0)]
	[Slider(1f, 300f)]
	public float FocalLength = 50f;

	[Round(1)]
	[Slider(1f, 32f)]
	public float Aperture = 5.6f;
}
