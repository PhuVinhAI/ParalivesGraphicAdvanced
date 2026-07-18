using UnityEngine;

namespace Paralives.UIAnimations;

public abstract class AnimationInOut : AnimationAbstract
{
	[HideInInspector]
	public float DurationIn = 1f;

	[HideInInspector]
	public float StartDelayIn;

	[HideInInspector]
	public int EaseTypeIn;

	[HideInInspector]
	public AnimationCurve CustomCurveEaseIn;

	[HideInInspector]
	public float DurationOut = 1f;

	[HideInInspector]
	public float StartDelayOut;

	[HideInInspector]
	public int EaseTypeOut;

	[HideInInspector]
	public AnimationCurve CustomCurveEaseOut;

	public override float CurrentDuration
	{
		get
		{
			if (!IsIn)
			{
				return DurationOut;
			}
			return DurationIn;
		}
	}

	public AnimationEasing.EaseType CurrentEaseType
	{
		get
		{
			if (!IsIn)
			{
				return (AnimationEasing.EaseType)EaseTypeOut;
			}
			return (AnimationEasing.EaseType)EaseTypeIn;
		}
	}

	public AnimationCurve CurrentCustomEaseCurve
	{
		get
		{
			if (!IsIn)
			{
				return CustomCurveEaseOut;
			}
			return CustomCurveEaseIn;
		}
	}

	public override float Delay
	{
		get
		{
			if (!IsIn)
			{
				return StartDelayOut;
			}
			return StartDelayIn;
		}
	}

	public bool IsIn { get; private set; }

	public float AnimationProgress
	{
		get
		{
			float num = _runningTimer / CurrentDuration;
			if (CurrentDuration <= 0f)
			{
				num = 1f;
			}
			if (!IsIn)
			{
				num = 1f - num;
			}
			if (CurrentEaseType == AnimationEasing.EaseType.customAnimationCurve)
			{
				return CurrentCustomEaseCurve.Evaluate(num);
			}
			return AnimationEasing.CalculateEasing(CurrentEaseType, 0f, 1f, num);
		}
	}

	public override void Play(bool isIn = true)
	{
		IsIn = isIn;
		StartAnimation();
	}
}
