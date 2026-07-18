using Paralives.UIAnimations;
using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationProperty
{
	public ulong GUID;

	public string DisplayName;

	public bool IsEase;

	[VisibilityBasedOnBoolField("IsEase", false)]
	public AnimationEasing.PulseType PulseType;

	[VisibilityBasedOnBoolField("IsEase", true)]
	public AnimationEasing.EaseType EaseType;

	public float Duration;

	[VisibilityBasedOnBoolField("IsEase", true)]
	public float3 PositionStart;

	[VisibilityBasedOnBoolField("IsEase", true)]
	public float3 RotationStart;

	[VisibilityBasedOnBoolField("IsEase", true)]
	public float3 ScaleStart;

	public float3 PositionAmplitude;

	public float3 RotationAmplitude;

	public float3 ScaleAmplitude;
}
