using Paralives.UIAnimations;

namespace Setting;

public class AudioSpatialization
{
	public float MaxDistance = 35f;

	public CurveType AudioCurveType;

	[VisibilityBasedOnEnumField("AudioCurveType", 1, false, false)]
	public AnimationEasing.EaseType AudioEaseType;

	[VisibilityBasedOnEnumField("AudioCurveType", 2, false, false)]
	public ParaAnimationCurve AudioAttenationBasedOnDistance;

	public bool AffectLowPass;

	[VisibilityBasedOnBoolField("AffectLowPass", true)]
	[Slider(10f, 22000f)]
	[Round(1)]
	public float LowPassCutoffFrenquency = 22000f;

	[VisibilityBasedOnBoolField("AffectLowPass", true)]
	public CurveType LowPassCurveType;

	[VisibilityBasedOnEnumField("LowPassCurveType", 1, false, false)]
	public AnimationEasing.EaseType LowPassEaseType;

	[VisibilityBasedOnEnumField("LowPassCurveType", 2, false, false)]
	public ParaAnimationCurve LowPassCuttoffFrenquencyBasedOnDistance;
}
