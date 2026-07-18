using UnityEngine;

namespace Paralives.UIAnimations;

public abstract class AnimationPulse : AnimationAbstract
{
	[HideInInspector]
	public float Duration = 1f;

	[HideInInspector]
	public float StartDelay;

	[HideInInspector]
	public int EaseType;

	[HideInInspector]
	public AnimationCurve CustomCurve;

	public override float CurrentDuration => Duration;

	public override float Delay => StartDelay;

	public AnimationEasing.PulseType CurrentEaseType => (AnimationEasing.PulseType)EaseType;

	public float AnimationProgress
	{
		get
		{
			float num = _runningTimer / CurrentDuration;
			if (!CanEase)
			{
				return num;
			}
			if (CurrentDuration <= 0f)
			{
				num = 1f;
			}
			if (CurrentEaseType == AnimationEasing.PulseType.customAnimationCurve)
			{
				return CustomCurve.Evaluate(num);
			}
			return AnimationEasing.CalculatePulse(CurrentEaseType, 1f, num);
		}
	}

	public override void Play(bool isIn = true)
	{
		if (isIn)
		{
			StartAnimation();
		}
	}
}
