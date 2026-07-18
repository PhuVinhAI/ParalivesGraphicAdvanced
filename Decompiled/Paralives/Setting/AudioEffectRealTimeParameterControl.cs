using Paralives.UIAnimations;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AudioEffectRealTimeParameterControl
{
	[AlwaysHidden]
	public ulong GUID;

	[Header("Based on value")]
	public RealTimeParameterControlTypes Parameter;

	public AudioVariableTypes Variable = AudioVariableTypes.Float;

	[VisibilityBasedOnEnumField("Variable", 200, false, false)]
	public AudioSystemGameMode MustBeInAllTheseModes;

	[VisibilityBasedOnEnumField("Variable", 200, false, false)]
	public AudioSystemGameMode MustBeInAnyOfTheseModes;

	[VisibilityBasedOnEnumField("Variable", 200, false, false)]
	public AudioSystemGameMode MustBeInNoneOfTheseModes;

	public float ExpectedValueRangeStart;

	public float ExpectedValueRangeEnd = 1f;

	[Tooltip("Choice between linear, a linear interpolation, a curve preset or a custom curve")]
	public CurveType CurveType;

	[VisibilityBasedOnEnumField("CurveType", 1, false, false)]
	[Tooltip("To visualize better what each preset looks like: easings.net")]
	public AnimationEasing.EaseType EaseType;

	[VisibilityBasedOnEnumField("CurveType", 2, false, false)]
	public ParaAnimationCurve Curve;

	[Header("Volume range")]
	[VisibilityBasedOnEnumField("Parameter", 0, false, false)]
	[Slider(-96f, 12f)]
	[Round(1)]
	public float StartVolume;

	[VisibilityBasedOnEnumField("Parameter", 0, false, false)]
	[Slider(-96f, 12f)]
	[Round(1)]
	public float EndVolume;

	[Header("Pitch range")]
	[VisibilityBasedOnEnumField("Parameter", 1, false, false)]
	[Slider(-24f, 24f)]
	[Round(1)]
	public float StartPitch;

	[VisibilityBasedOnEnumField("Parameter", 1, false, false)]
	[Slider(-24f, 24f)]
	[Round(1)]
	public float EndPitch;

	[Header("Low and High pass filters")]
	[VisibilityBasedOnEnumField("Parameter", 2, false, false)]
	[Slider(10f, 22000f)]
	[Round(1)]
	public float StartLowPassCutoffFrenquency = 22000f;

	[VisibilityBasedOnEnumField("Parameter", 2, false, false)]
	[Slider(10f, 22000f)]
	[Round(1)]
	public float EndLowPassCutoffFrenquency = 1000f;

	[VisibilityBasedOnEnumField("Parameter", 2, false, false)]
	[Slider(1f, 10f)]
	[Round(2)]
	public float StartLowPassResonanceQ = 1f;

	[VisibilityBasedOnEnumField("Parameter", 2, false, false)]
	[Slider(1f, 10f)]
	[Round(2)]
	public float EndLowPassResonanceQ = 1f;

	[VisibilityBasedOnEnumField("Parameter", 3, false, false)]
	[Slider(10f, 22000f)]
	[Round(1)]
	public float StartHighPassCutoffFrenquency = 10f;

	[VisibilityBasedOnEnumField("Parameter", 3, false, false)]
	[Slider(10f, 22000f)]
	[Round(1)]
	public float EndHighPassCutoffFrenquency = 10f;

	[VisibilityBasedOnEnumField("Parameter", 3, false, false)]
	[Slider(1f, 10f)]
	[Round(2)]
	public float StartHighPassResonanceQ = 1f;

	[VisibilityBasedOnEnumField("Parameter", 3, false, false)]
	[Slider(1f, 10f)]
	[Round(2)]
	public float EndHighPassResonanceQ = 1f;

	[Header("Stereo Pan")]
	[VisibilityBasedOnEnumField("Parameter", 4, false, false)]
	[Slider(-1f, 1f)]
	[Round(2)]
	[Tooltip("-1 is left ear and 1 is right ear.")]
	public float StartStereoPan;

	[VisibilityBasedOnEnumField("Parameter", 4, false, false)]
	[Slider(-1f, 1f)]
	[Round(2)]
	[Tooltip("-1 is left ear and 1 is right ear.")]
	public float EndStereoPan;

	[Header("Spatial Blend")]
	[VisibilityBasedOnEnumField("Parameter", 5, false, false)]
	[Slider(0f, 1f)]
	[Round(2)]
	[Tooltip("0 is 2D and 1 is 3D")]
	public float StartSpatialBlend;

	[VisibilityBasedOnEnumField("Parameter", 5, false, false)]
	[Slider(0f, 1f)]
	[Round(2)]
	[Tooltip("0 is 2D and 1 is 3D")]
	public float EndSpatialBlend;
}
