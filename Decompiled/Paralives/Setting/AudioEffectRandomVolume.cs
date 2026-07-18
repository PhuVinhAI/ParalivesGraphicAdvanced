namespace Setting;

public class AudioEffectRandomVolume
{
	public bool EnableRandomizeVolumeRange = true;

	[Tooltip("Volume increment in decibels")]
	[VisibilityBasedOnBoolField("EnableRandomizeVolumeRange", true)]
	[Slider(-96f, 12f)]
	[Round(0)]
	public float RandomRangeStart;

	[Tooltip("Volume increment in decibels")]
	[VisibilityBasedOnBoolField("EnableRandomizeVolumeRange", true)]
	[Slider(-96f, 12f)]
	[Round(0)]
	public float RandomRangeEnd;
}
