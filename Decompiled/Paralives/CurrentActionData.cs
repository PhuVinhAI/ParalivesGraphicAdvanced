using System;
using UnityEngine;

[Serializable]
public class CurrentActionData
{
	public bool UpdatesLocomotion;

	public bool UpdatesMoveTo;

	public bool SkipLocomotion;

	public Option<Vector3> LocomotionTargetPosition;

	public Option<float> LocomotionTargetRotation;

	public bool LocomotionRequiresFindingLocator = true;

	public ulong PostureAtEndGUID;

	public bool AnimationWasInited;

	public bool UpdateAnimationBasedOnCurrentAction = true;

	public float NextAnimationForcedStartTime;

	public float NextAnimationForcedBlendTime = -1f;

	public bool SkipPostureTransitionToStanding;

	public bool SkipStartingPostureChange;

	public bool SkipSocialClusters;

	public bool SkipUseChair;

	public int SkinnedActionStep;
}
