using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationMove : AnimationInOut
{
	[HideInInspector]
	public MoveInfo MoveInInfo;

	[HideInInspector]
	public bool UseDifferentMoveOutPosition;

	[HideInInspector]
	public MoveInfo MoveOutInfo;

	private Vector3 _defaultLocalPosition;

	private Vector3 _defaultPosition;

	private Vector3 _currentStartPosition;

	private Vector3 _currentEndPosition;

	private float _currentLobeHeight;

	public override void Init()
	{
		_defaultLocalPosition = GetTarget<Transform>().localPosition;
		_defaultPosition = GetTarget<Transform>().position;
	}

	public override void OnStart()
	{
		base.OnStart();
		RefreshMovePositions(base.IsIn);
	}

	private void RefreshMovePositions(bool inTransition)
	{
		float num = 0f;
		PositionInfo position;
		PositionInfo position2;
		if (inTransition)
		{
			position = MoveInInfo.StartPosition;
			position2 = MoveInInfo.EndPosition;
			num = MoveInInfo.LobeHeight;
		}
		else if (UseDifferentMoveOutPosition)
		{
			position = MoveOutInfo.StartPosition;
			position2 = MoveOutInfo.EndPosition;
			num = MoveOutInfo.LobeHeight;
		}
		else
		{
			position = MoveInInfo.EndPosition;
			position2 = MoveInInfo.StartPosition;
			num = MoveInInfo.LobeHeight;
		}
		_currentLobeHeight = num;
		_currentStartPosition = GetLocalPosition(position);
		_currentEndPosition = GetLocalPosition(position2);
	}

	private Vector3 GetLocalPosition(PositionInfo position)
	{
		if (position.Position == PositionInfo.PositionType.CustomPosition)
		{
			return position.CustomPosition;
		}
		if (position.Position == PositionInfo.PositionType.Transform)
		{
			return GetTarget<Transform>().InverseTransformPoint(position.TransformPosition.position);
		}
		return _defaultLocalPosition;
	}

	protected override void UpdateAnimation()
	{
		Vector3 zero = Vector3.zero;
		if (_currentLobeHeight > 0f)
		{
			zero.y = _currentLobeHeight * AnimationEasing.CalculatePulse(AnimationEasing.PulseType.jump, 1f, base.AnimationProgress);
		}
		GetTarget<Transform>().localPosition = _currentStartPosition + base.AnimationProgress * (_currentEndPosition - _currentStartPosition) + zero;
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		GetTarget<Transform>().localPosition = _defaultLocalPosition;
	}
}
