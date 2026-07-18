using System;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CameraShakeProfile
{
	public ulong GUID;

	public string DisplayName;

	public float Amplitude;

	[Tooltip("The speed at which the camera shakes from one side to another")]
	public float Speed;

	[Tooltip("At 0.1, the camera will shake on a consistent axis while at 20, the camera will shake chaotically in all directions")]
	public float DirectionVariation;

	public float Duration;

	public float FadeOutDurationOnEnd;

	public bool LowFrameRateEffect;

	[VisibilityBasedOnBoolField("LowFrameRateEffect", true)]
	public float LowFrameRateEffectRefreshRateInSeconds = 1f;

	public Action ActionTest;
}
