using UnityEngine.Rendering.Universal;

namespace Setting;

public class ParaDepthOfField
{
	public DepthOfFieldMode Mode;

	[VisibilityBasedOnEnumField("Mode", 2, false, false)]
	public float FocusDistance = 10f;

	[VisibilityBasedOnEnumField("Mode", 2, false, false)]
	[Slider(1f, 300f)]
	public int FocalLength = 50;

	[VisibilityBasedOnEnumField("Mode", 2, false, false)]
	[Slider(1f, 32f)]
	[Round(1)]
	public float Aperture = 5.6f;

	[VisibilityBasedOnEnumField("Mode", 2, false, false)]
	[Slider(3f, 9f)]
	public int BladeCount = 5;

	[VisibilityBasedOnEnumField("Mode", 2, false, false)]
	[Slider(0f, 1f)]
	[Round(3)]
	public float BladeCurvature = 1f;

	[VisibilityBasedOnEnumField("Mode", 2, false, false)]
	[Slider(-180f, 180f)]
	public int BladeRotation;

	[VisibilityBasedOnEnumField("Mode", 1, false, false)]
	public float Start = 10f;

	[VisibilityBasedOnEnumField("Mode", 1, false, false)]
	public float End = 30f;

	[VisibilityBasedOnEnumField("Mode", 1, false, false)]
	[Slider(0.5f, 1.5f)]
	[Round(3)]
	public float MaxRadius = 1f;

	[VisibilityBasedOnEnumField("Mode", 1, false, false)]
	public bool HighQualitySampling;
}
