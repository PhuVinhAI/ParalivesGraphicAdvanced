using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationShake : AnimationPulse
{
	[HideInInspector]
	public float ShakeAmplitude = 1f;

	private Vector3 _defaultPosition;

	public override bool CanEase => false;

	public override void Init()
	{
		_defaultPosition = GetTarget<Transform>().localPosition;
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		GetTarget<Transform>().localPosition = _defaultPosition;
	}

	protected override void UpdateAnimation()
	{
		Vector3 defaultPosition = _defaultPosition;
		if (base.AnimationProgress > 0f && base.AnimationProgress < 1f)
		{
			defaultPosition += new Vector3((1f - base.AnimationProgress) * Random.Range(0f - ShakeAmplitude, ShakeAmplitude), (1f - base.AnimationProgress) * Random.Range(0f - ShakeAmplitude, ShakeAmplitude));
		}
		GetTarget<Transform>().localPosition = defaultPosition;
	}
}
