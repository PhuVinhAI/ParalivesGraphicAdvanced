using UnityEngine;

public class ParaButtonAnimationRotate : ParaButtonAnimationBase
{
	public Transform Target;

	public float OffsetStateActive;

	public float AnimationSpeed = 1f;

	private bool _isDefaultRotationSet;

	private float _defaultRotation;

	private void LateUpdate()
	{
		if (!_isDefaultRotationSet)
		{
			_defaultRotation = Target.localEulerAngles.z;
			_isDefaultRotationSet = true;
		}
		float b = (base.IsStateActive ? (_defaultRotation + OffsetStateActive) : _defaultRotation);
		Target.localEulerAngles = new Vector3(Target.localEulerAngles.x, Target.localEulerAngles.y, Mathf.Lerp(Target.localEulerAngles.z, b, Time.unscaledDeltaTime * AnimationSpeed));
	}
}
