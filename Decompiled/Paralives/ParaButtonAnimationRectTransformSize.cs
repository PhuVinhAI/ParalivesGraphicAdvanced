using UnityEngine;

public class ParaButtonAnimationRectTransformSize : ParaButtonAnimationBase
{
	public RectTransform Target;

	public Vector2 SizeWhenActive = Vector2.zero;

	public float AnimationSpeed = 1f;

	private bool _isDefaultSizeSet;

	private Vector2 _defaultSize;

	private void LateUpdate()
	{
		if (!_isDefaultSizeSet)
		{
			_defaultSize = Target.rect.size;
			_isDefaultSizeSet = true;
		}
		Vector2 vector = (base.IsStateActive ? SizeWhenActive : _defaultSize);
		Vector3 vector2 = Vector3.Lerp(Target.rect.size, vector, Time.unscaledDeltaTime * AnimationSpeed);
		if (Target.rect.size.x != vector2.x)
		{
			Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, vector2.x);
		}
		if (Target.rect.size.y != vector2.y)
		{
			Target.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, vector2.y);
		}
	}
}
