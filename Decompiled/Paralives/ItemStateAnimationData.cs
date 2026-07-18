using Paralives.UIAnimations;
using UnityEngine;

public class ItemStateAnimationData
{
	public ItemCubeTransform TargetObjectCubeTransform;

	public ulong StateGUID;

	public TransformType TransformType;

	public Vector3 TargetVectorAnimationSpeed;

	public Vector3 CurrentVectorAnimationSpeed;

	public AnimationEasing.EaseType EaseType;

	public float Duration;

	public float Time;

	public bool IsStart;

	public ItemObjectRoot Root;
}
