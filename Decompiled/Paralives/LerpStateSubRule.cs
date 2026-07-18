using System;
using Paralives.UIAnimations;
using UnityEngine;

[Serializable]
[ArrayItemNameBasedOnFieldNameValue("TransformType", true)]
public class LerpStateSubRule : ItemStateSubRule
{
	public TransformType TransformType;

	public Vector3 TargetTransform;

	public bool DisableOnDefault;

	[Tooltip("Check to use lerp values between 0 and 1, instead of 0 or 1")]
	public bool UseAsInterval;

	[Header("In")]
	public float InDuration = 1f;

	public AnimationEasing.EaseType InEaseType;

	[Header("Out")]
	public float OutDuration = 1f;

	public AnimationEasing.EaseType OutEaseType;

	public Vector3 DefaultTransform { get; set; }

	public bool InLerpingAndState { get; set; }

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (targetObject == null)
		{
			return;
		}
		LerpBasedOnState lerpBasedOnState = targetObject.GetComponentInChildren<LerpBasedOnState>();
		if (lerpBasedOnState == null)
		{
			lerpBasedOnState = targetObject.GetComponentInParent<LerpBasedOnState>();
		}
		if (lerpBasedOnState == null)
		{
			return;
		}
		bool flag = false;
		foreach (LerpStateRule itemStateRule in lerpBasedOnState.ItemStateRules)
		{
			if (stateGUID != itemStateRule.State)
			{
				continue;
			}
			foreach (LerpStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				if (Value == itemSubRule.Value && TransformType == itemSubRule.TransformType && ((StateEvent == ItemStateEvent.OnEnter && itemSubRule.StateEvent == ItemStateEvent.OnExit) || (StateEvent == ItemStateEvent.OnExit && itemSubRule.StateEvent == ItemStateEvent.OnEnter)))
				{
					flag = true;
				}
			}
		}
		ItemCubeTransform component = targetObject.GetComponent<ItemCubeTransform>();
		bool flag2 = component.Item.IsRoot();
		float num = InDuration;
		float num2 = OutDuration;
		foreach (ItemLerpTimerData item in ItemManager.Instance.UpdateItemStateLerp)
		{
			if (item.SubRuleReference == this)
			{
				ItemManager.Instance.ItemStateLerpToRemove.Add(item);
				num = item.Time * InDuration / item.Duration;
				num2 = item.Time * OutDuration / item.Duration;
			}
		}
		if (!meetsRule && fromLoad)
		{
			return;
		}
		float num3 = lerpBasedOnState.Item.Root.StateValues[stateGUID];
		targetObject.SetActive(value: true);
		if (meetsRule || (UseAsInterval && num3 > 0f))
		{
			Vector3 initialTransform = DefaultTransform;
			Vector3 targetTransform = DefaultTransform + TargetTransform;
			if (flag2)
			{
				targetTransform = DefaultTransform + targetObject.transform.localRotation * TargetTransform;
			}
			if (StateEvent == ItemStateEvent.OnExit)
			{
				initialTransform = DefaultTransform + TargetTransform;
				targetTransform = DefaultTransform;
				if (flag2)
				{
					initialTransform = DefaultTransform - targetObject.transform.localRotation * TargetTransform;
				}
			}
			InLerpingAndState = true;
			ItemManager.Instance.UpdateItemStateLerp.Add(new ItemLerpTimerData
			{
				TargetObjectCubeTransform = component,
				StateGUID = stateGUID,
				TransformType = TransformType,
				TargetTransform = targetTransform,
				InitialTransform = initialTransform,
				DisableOnDefault = DisableOnDefault,
				IsGoingToDefault = false,
				Duration = (fromLoad ? 0f : num),
				Interval = (UseAsInterval ? num3 : (-1f)),
				EaseType = InEaseType,
				SubRuleReference = this
			});
		}
		else if (!flag)
		{
			Vector3 initialTransform2 = DefaultTransform + TargetTransform;
			Vector3 defaultTransform = DefaultTransform;
			if (flag2)
			{
				initialTransform2 = DefaultTransform + targetObject.transform.localRotation * TargetTransform;
			}
			ItemManager.Instance.UpdateItemStateLerp.Add(new ItemLerpTimerData
			{
				TargetObjectCubeTransform = component,
				StateGUID = stateGUID,
				TransformType = TransformType,
				TargetTransform = defaultTransform,
				InitialTransform = initialTransform2,
				DisableOnDefault = DisableOnDefault,
				IsGoingToDefault = true,
				Duration = (fromLoad ? 0f : num2),
				EaseType = OutEaseType,
				SubRuleReference = this
			});
		}
	}

	public Vector3 GetTransformType(ItemCubeTransform cubeTransform)
	{
		return TransformType switch
		{
			TransformType.Position => cubeTransform.LocalPosition, 
			TransformType.Rotation => cubeTransform.LocalRotation, 
			TransformType.Scale => cubeTransform.LocalScale, 
			_ => Vector3.zero, 
		};
	}
}
