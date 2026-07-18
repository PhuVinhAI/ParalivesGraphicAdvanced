using System;
using Paralives.UIAnimations;
using UnityEngine;

[Serializable]
public class AnimateStateSubRule : ItemStateSubRule
{
	public TransformType TransformType;

	[Tooltip("Unit to add per frame")]
	public Vector3 TransformAnimationSpeed;

	[Header("In")]
	public float InDuration = 1f;

	public AnimationEasing.EaseType InEaseType;

	[Header("Out")]
	public float OutDuration = 1f;

	public AnimationEasing.EaseType OutEaseType;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (targetObject == null)
		{
			return;
		}
		float time = 0f;
		float time2 = 0f;
		ItemCubeTransform component = targetObject.GetComponent<ItemCubeTransform>();
		bool flag = false;
		foreach (ItemStateAnimationData updateItemStateAnimation in ItemManager.Instance.UpdateItemStateAnimations)
		{
			if (updateItemStateAnimation.TargetObjectCubeTransform == component && updateItemStateAnimation.StateGUID == stateGUID && updateItemStateAnimation.TransformType == TransformType)
			{
				ItemManager.Instance.ItemStateAnimationToRemove.Add(updateItemStateAnimation);
				if (updateItemStateAnimation.Duration > 0f)
				{
					time = InDuration - updateItemStateAnimation.Time * InDuration / updateItemStateAnimation.Duration;
					time2 = OutDuration - updateItemStateAnimation.Time * OutDuration / updateItemStateAnimation.Duration;
				}
				flag = true;
				break;
			}
		}
		if (meetsRule)
		{
			ItemManager.Instance.UpdateItemStateAnimations.Add(new ItemStateAnimationData
			{
				TargetObjectCubeTransform = component,
				StateGUID = stateGUID,
				TransformType = TransformType,
				TargetVectorAnimationSpeed = TransformAnimationSpeed,
				CurrentVectorAnimationSpeed = Vector3.zero,
				EaseType = InEaseType,
				Duration = (fromLoad ? 0f : InDuration),
				Time = time,
				IsStart = true,
				Root = targetObject.GetComponentInParent<ItemObjectRoot>()
			});
		}
		else if (flag)
		{
			ItemManager.Instance.UpdateItemStateAnimations.Add(new ItemStateAnimationData
			{
				TargetObjectCubeTransform = component,
				StateGUID = stateGUID,
				TransformType = TransformType,
				TargetVectorAnimationSpeed = TransformAnimationSpeed,
				CurrentVectorAnimationSpeed = TransformAnimationSpeed,
				EaseType = OutEaseType,
				Duration = (fromLoad ? 0f : OutDuration),
				Time = time2,
				IsStart = false,
				Root = targetObject.GetComponentInParent<ItemObjectRoot>()
			});
		}
	}
}
