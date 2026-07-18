using UnityEngine;

namespace Setting;

public class BedDeformation : SettingBase
{
	[Tooltip("Radius to which it will affect each vertex only in the X and Z axis")]
	public float XZRadius = 0.5f;

	[Tooltip("Inner radius which will set the vertex to the locator Y value without any curvature")]
	public float XZInnerRadius = 0.1f;

	[Tooltip("Padding to increase Y value of the vertex")]
	public float YPadding = 0.05f;

	[Tooltip("Distance which will the bed drop in its unmade form")]
	public float BedUnmadeDistance = 0.9f;

	[Tooltip("Minimum distance of movement for the body locator to update bed deformation")]
	public float PositionDifferenceToUpdate = 0.01f;

	[Tooltip("The start of the sheet curbe will start at the padding")]
	public float InfluenceCurvePadding = 0.1f;

	[Tooltip("Number of bed to update per frame (Increasing the amount will decrease performance)")]
	public int NumberOfBedsToUpdatePerFrame;

	public float GetInAnimationStartDelay;

	public float GetInAnimationCloseCoverDelay;

	[Tooltip("The duration of the animation for the character to get in the bed")]
	public float GetInAnimationDuration = 0.5f;

	[Tooltip("The duration of the animation for the character to get out of the bed")]
	public float GetOutOpenCoverDuration = 0.5f;

	public float GetOutWaitDalay = 0.5f;

	public float GetOutCloseCoverDalay = 0.5f;

	public float HeightDeformationStartDelay = 0.5f;

	public float HeightDeformationStartDuration = 0.5f;

	public float HeightDeformationEndDelay = 0.5f;

	public float HeightDeformationEndDuration = 0.5f;

	[Header("Bed Interactions")]
	[Tooltip("List of bed interaction to make sure that if any other interactions is played, removing character from bed deformation can occurr")]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong[] BedInteractions;

	public ContextRequirement UsingLeftBedSideContextRequirement;
}
