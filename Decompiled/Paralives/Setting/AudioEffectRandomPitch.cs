namespace Setting;

public class AudioEffectRandomPitch
{
	public bool EnableRandomizePitchRange = true;

	[Tooltip("Pitch increment in semitones")]
	[VisibilityBasedOnBoolField("EnableRandomizePitchRange", true)]
	[Slider(-24f, 24f)]
	[Round(1)]
	public float RandomRangeStart;

	[Tooltip("Pitch increment in semitones")]
	[VisibilityBasedOnBoolField("EnableRandomizePitchRange", true)]
	[Slider(-24f, 24f)]
	[Round(1)]
	public float RandomRangeEnd;
}
