using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateAnimateSegment : ParaSystemBase
{
	public override void Update()
	{
		if (SegmentManager.Instance.AnimatedSegments.Count == 0)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		AnimationTweens animationTweens = Settings.Get<AnimationTweens>();
		AnimationTween tweenByGUID = animationTweens.GetTweenByGUID(animationTweens.WallPlacementAnimationTween);
		List<SegmentAnimation> list = new List<SegmentAnimation>();
		foreach (SegmentAnimation animatedSegment in SegmentManager.Instance.AnimatedSegments)
		{
			if (SegmentManager.Instance.DirtyMeshes.Contains(animatedSegment.Segment))
			{
				continue;
			}
			if (animatedSegment.Segment == null || animatedSegment.Segment.gameObject == null)
			{
				list.Add(animatedSegment);
			}
			else if (animatedSegment.Segment.SegmentType == SegmentTypes.Wall && (animatedSegment.Segment as SegmentWallObject).IsOutline)
			{
				animatedSegment.Segment.Position = animatedSegment.StartingPosition;
				list.Add(animatedSegment);
			}
			else if (tweenByGUID != null)
			{
				bool flag = true;
				animatedSegment.Timer += unscaledDeltaTime;
				Vector3 startingPosition = animatedSegment.StartingPosition;
				AnimationProperty[] properties = tweenByGUID.Properties;
				foreach (AnimationProperty animationProperty in properties)
				{
					float duration = animationProperty.Duration;
					if (animatedSegment.Timer <= duration)
					{
						flag = false;
						AnimationEasing.PulseType pulseType = animationProperty.PulseType;
						float3 positionAmplitude = animationProperty.PositionAmplitude;
						float value = animatedSegment.Timer / duration;
						if (positionAmplitude.x != 0f)
						{
							startingPosition.x += AnimationEasing.CalculatePulse(pulseType, positionAmplitude.x, value);
						}
						if (positionAmplitude.y != 0f)
						{
							startingPosition.y += AnimationEasing.CalculatePulse(pulseType, positionAmplitude.y, value);
						}
						if (positionAmplitude.z != 0f)
						{
							startingPosition.z += AnimationEasing.CalculatePulse(pulseType, positionAmplitude.z, value);
						}
					}
				}
				animatedSegment.Segment.Position = startingPosition;
				if (flag)
				{
					list.Add(animatedSegment);
					animatedSegment.Segment.Position = animatedSegment.StartingPosition;
				}
			}
			else
			{
				animatedSegment.Segment.Position = animatedSegment.StartingPosition;
				list.Add(animatedSegment);
			}
		}
		foreach (SegmentAnimation item in list)
		{
			SegmentManager.Instance.AnimatedSegments.Remove(item);
		}
	}
}
