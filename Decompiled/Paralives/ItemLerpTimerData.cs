using Paralives.UIAnimations;
using UnityEngine;

public class ItemLerpTimerData
{
	public ItemCubeTransform TargetObjectCubeTransform;

	public ulong StateGUID;

	public TransformType TransformType;

	public Vector3 TargetTransform;

	public Vector3 InitialTransform;

	public bool IsGoingToDefault;

	public bool DisableOnDefault;

	public float Time;

	public float Duration;

	public float Interval;

	public AnimationEasing.EaseType EaseType;

	public LerpStateSubRule SubRuleReference;
}
