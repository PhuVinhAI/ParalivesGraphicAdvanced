using UnityEngine;

namespace Paralives.UIAnimations;

public abstract class AnimationEvent : AnimationAbstract
{
	[HideInInspector]
	public float StartDelay;

	public override float Delay => StartDelay;

	public override bool CanEase => false;

	public override bool HasDuration => false;

	public override bool CanStop => false;

	public override void Play(bool isIn = true)
	{
		if (isIn)
		{
			StartAnimation();
		}
	}

	public override void OnEnd()
	{
		ExecuteEvent();
	}

	public override void OnLoop()
	{
		ExecuteEvent();
	}

	public abstract void ExecuteEvent();

	protected override void UpdateAnimation()
	{
	}
}
