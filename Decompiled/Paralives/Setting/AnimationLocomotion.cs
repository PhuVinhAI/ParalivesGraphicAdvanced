using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationLocomotion
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("The normalised time of the reference animation when one full cycle is completed. This is used to adjust feet timing with animations that have more than 1 full cycle.")]
	public float Reference1FullCycleDuration;

	public float RotationStartTime;

	public float RotationEndTime;

	public float TranslationStartTime;

	public float TranslationEndTime;

	public float BeginLocomotionRotationDuration;

	[Header("For End")]
	[Tooltip("The normalised time when a feet is considered to be on the ground. This is used to determine to lerp from walking to the end animation.")]
	public float FirstStepDownTime;
}
