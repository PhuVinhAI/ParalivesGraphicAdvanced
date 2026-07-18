using Paralives.UIAnimations;
using UnityEngine;

public class UpdateItemStateLerp : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		foreach (ItemLerpTimerData item in instance.UpdateItemStateLerp)
		{
			if (item == null || item.TargetObjectCubeTransform == null || item.TargetObjectCubeTransform.Item == null || item.TargetObjectCubeTransform.Item.Root == null)
			{
				instance.ItemStateLerpToRemove.Add(item);
				continue;
			}
			if (!item.TargetObjectCubeTransform.Item.IsRoot() && !item.TargetObjectCubeTransform.Item.Root.gameObject.activeInHierarchy)
			{
				instance.ItemStateLerpToRemove.Add(item);
				continue;
			}
			float num = ((item.Interval > 0f) ? item.Interval : 1f);
			float value = 1f;
			if (item.Duration > 0f)
			{
				value = item.Time / item.Duration;
			}
			value = Mathf.Clamp01(AnimationEasing.CalculateEasing(item.EaseType, 0f, 1f, value));
			ItemCubeTransform targetObjectCubeTransform = item.TargetObjectCubeTransform;
			if (value >= num - Mathf.Epsilon || item.Time > item.Duration)
			{
				value = num;
				if (item.IsGoingToDefault)
				{
					item.SubRuleReference.InLerpingAndState = false;
					if (item.DisableOnDefault)
					{
						targetObjectCubeTransform.gameObject.SetActive(value: false);
					}
				}
				instance.ItemStateLerpToRemove.Add(item);
			}
			switch (item.TransformType)
			{
			case TransformType.Position:
				targetObjectCubeTransform.LocalPosition = Vector3.Lerp(item.InitialTransform, item.TargetTransform, value);
				break;
			case TransformType.Rotation:
				targetObjectCubeTransform.LocalRotation = Vector3.Lerp(item.InitialTransform, item.TargetTransform, value);
				break;
			case TransformType.Scale:
				targetObjectCubeTransform.LocalScale = Vector3.Lerp(item.InitialTransform, item.TargetTransform, value);
				break;
			}
			ItemManager.Instance.DirtyCubeTransforms.Add(targetObjectCubeTransform);
			item.Time += Time.deltaTime;
		}
		foreach (ItemLerpTimerData item2 in instance.ItemStateLerpToRemove)
		{
			instance.UpdateItemStateLerp.Remove(item2);
		}
		instance.ItemStateLerpToRemove.Clear();
	}
}
