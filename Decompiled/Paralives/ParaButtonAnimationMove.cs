using UnityEngine;

public class ParaButtonAnimationMove : ParaButtonAnimationBase
{
	public Transform Target;

	public Vector3 OffsetStateActive;

	public float AnimationSpeed = 1f;

	private bool _isDefaultPositionSet;

	private Vector3 _defaultPosition;

	private void LateUpdate()
	{
		if (!_isDefaultPositionSet)
		{
			_defaultPosition = Target.localPosition;
			_isDefaultPositionSet = true;
		}
		Vector3 b = (base.IsStateActive ? (_defaultPosition + OffsetStateActive) : _defaultPosition);
		Target.localPosition = Vector3.Lerp(Target.localPosition, b, Time.unscaledDeltaTime * AnimationSpeed);
	}
}
