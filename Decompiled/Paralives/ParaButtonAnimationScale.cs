using UnityEngine;

public class ParaButtonAnimationScale : ParaButtonAnimationBase
{
	public Transform Target;

	public Vector3 ScaleStateActive = new Vector3(1.2f, 1.2f, 1.2f);

	public Vector3 ScaleStateInactive = Vector3.one;

	public float AnimationSpeed = 1f;

	private void LateUpdate()
	{
		Vector3 vector = (base.IsStateActive ? ScaleStateActive : ScaleStateInactive);
		float num = Time.unscaledDeltaTime * AnimationSpeed;
		if (num >= 1f)
		{
			Target.localScale = vector;
		}
		else if (num > 0f)
		{
			Target.localScale = Vector3.Lerp(Target.localScale, vector, Time.unscaledDeltaTime * AnimationSpeed);
		}
	}

	private void OnDisable()
	{
		Target.localScale = ScaleStateInactive;
	}
}
