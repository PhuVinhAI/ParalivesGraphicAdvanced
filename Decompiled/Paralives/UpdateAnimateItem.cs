using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateAnimateItem : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		if (instance.AnimatedItems.Count == 0)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		List<ItemAnimation> list = new List<ItemAnimation>();
		foreach (ItemAnimation animatedItem in instance.AnimatedItems)
		{
			if (animatedItem != null && animatedItem.Item == null)
			{
				list.Add(animatedItem);
				continue;
			}
			bool flag = false;
			ItemObjectRoot item = animatedItem.Item;
			Transform transform = item.transform;
			foreach (Player player in PlayerManager.Instance.Players)
			{
				if (player.ItemInPlacement != null && player.ItemInPlacement.Item == item)
				{
					flag = true;
				}
			}
			animatedItem.Timer += unscaledDeltaTime;
			Quaternion quaternion2 = animatedItem.StartingRotation;
			Vector3 startingPosition = animatedItem.StartingPosition;
			Vector3 startingScale = animatedItem.StartingScale;
			AnimationTween tween = animatedItem.Tween;
			foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
			{
				ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
			}
			foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
			{
				ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
			}
			if (tween != null && tween.Properties != null)
			{
				bool flag2 = true;
				AnimationProperty[] properties = tween.Properties;
				foreach (AnimationProperty animationProperty in properties)
				{
					float duration = animationProperty.Duration;
					if (animatedItem.Timer <= duration)
					{
						flag2 = false;
						float3 rotationAmplitude = animationProperty.RotationAmplitude;
						float3 positionAmplitude = animationProperty.PositionAmplitude;
						float3 scaleAmplitude = animationProperty.ScaleAmplitude;
						float3 rotationStart = animationProperty.RotationStart;
						float3 positionStart = animationProperty.PositionStart;
						float3 scaleStart = animationProperty.ScaleStart;
						float value = animatedItem.Timer / duration;
						if (rotationAmplitude.x != 0f)
						{
							quaternion2 = math.mul(quaternion2, quaternion.RotateX(Calculate(animationProperty, rotationStart.x, rotationAmplitude.x, value)));
						}
						if (rotationAmplitude.y != 0f)
						{
							quaternion2 = math.mul(quaternion2, quaternion.RotateY(Calculate(animationProperty, rotationStart.y, rotationAmplitude.y, value)));
						}
						if (rotationAmplitude.z != 0f)
						{
							quaternion2 = math.mul(quaternion2, quaternion.RotateZ(Calculate(animationProperty, rotationStart.z, rotationAmplitude.z, value)));
						}
						if (positionAmplitude.x != 0f)
						{
							startingPosition.x += Calculate(animationProperty, positionStart.x, positionAmplitude.x, value);
						}
						if (positionAmplitude.y != 0f)
						{
							startingPosition.y += Calculate(animationProperty, positionStart.y, positionAmplitude.y, value);
						}
						if (positionAmplitude.z != 0f)
						{
							startingPosition.z += Calculate(animationProperty, positionStart.z, positionAmplitude.z, value);
						}
						if (scaleAmplitude.x != 0f)
						{
							startingScale.x *= Calculate(animationProperty, scaleStart.x, scaleAmplitude.x, value);
						}
						if (scaleAmplitude.y != 0f)
						{
							startingScale.y *= Calculate(animationProperty, scaleStart.y, scaleAmplitude.y, value);
						}
						if (scaleAmplitude.z != 0f)
						{
							startingScale.z *= Calculate(animationProperty, scaleStart.z, scaleAmplitude.z, value);
						}
					}
				}
				transform.localPosition = startingPosition;
				transform.rotation = quaternion2;
				transform.localScale = startingScale;
				if (flag2 || flag)
				{
					list.Add(animatedItem);
					item.IsAnimated = false;
					transform.localPosition = animatedItem.StartingPosition;
					transform.rotation = animatedItem.StartingRotation;
					transform.localScale = animatedItem.StartingScale;
				}
			}
			else
			{
				item.IsAnimated = false;
				list.Add(animatedItem);
			}
		}
		foreach (ItemAnimation item2 in list)
		{
			instance.AnimatedItems.Remove(item2);
		}
		static float Calculate(AnimationProperty property, float start, float amplitude, float value2)
		{
			if (property.IsEase)
			{
				return AnimationEasing.CalculateEasing(property.EaseType, start, amplitude, value2);
			}
			return AnimationEasing.CalculatePulse(property.PulseType, amplitude, value2);
		}
	}
}
