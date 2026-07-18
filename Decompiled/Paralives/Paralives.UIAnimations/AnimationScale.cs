using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationScale : AnimationInOut
{
	[HideInInspector]
	public Vector3 StartingScale = Vector3.zero;

	[HideInInspector]
	public bool UseDifferentOutScale;

	[HideInInspector]
	public Vector3 ExitScale = Vector3.one;

	private Vector3 _endScale;

	public override void Init()
	{
		base.Init();
		_endScale = GetTarget<Transform>().localScale;
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		GetTarget<Transform>().localScale = _endScale;
	}

	protected override void UpdateAnimation()
	{
		Vector3 vector = ((!base.IsIn && UseDifferentOutScale) ? ExitScale : StartingScale);
		GetTarget<Transform>().localScale = vector + base.AnimationProgress * (_endScale - vector);
	}
}
