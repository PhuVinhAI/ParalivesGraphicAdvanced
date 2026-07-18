namespace Setting;

public class StoryboardPostProcessingFilter
{
	[SettingItemReference(typeof(PostProcessingPresets), "AllPostProcessingPresets", true)]
	public ulong Filter;

	[Slider(0f, 1f)]
	[Round(2)]
	[VisibilityBasedOnUndefinedUlongField("Filter", false)]
	public float FilterIntensity = 1f;
}
