using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationRotate : AnimationInOut
{
	[HideInInspector]
	public Vector3 StartRotation;

	[HideInInspector]
	public Vector3 EndRotation;

	private Vector3 _endRotation;

	public override void Init()
	{
		_endRotation = GetTarget<Transform>().localEulerAngles;
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		GetTarget<Transform>().localEulerAngles = EndRotation;
	}

	protected override void UpdateAnimation()
	{
		GetTarget<Transform>().localEulerAngles = new Vector3(Mathf.LerpAngle(StartRotation.x, EndRotation.x, base.AnimationProgress), Mathf.LerpAngle(StartRotation.y, EndRotation.y, base.AnimationProgress), Mathf.LerpAngle(StartRotation.z, EndRotation.z, base.AnimationProgress));
	}
}
