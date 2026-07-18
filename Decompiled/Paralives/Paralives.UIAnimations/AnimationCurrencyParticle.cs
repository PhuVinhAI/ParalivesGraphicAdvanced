using UnityEngine;
using UnityEngine.UI;

namespace Paralives.UIAnimations;

public class AnimationCurrencyParticle : AnimationPulse
{
	public Image ImageCurrency;

	[HideInInspector]
	public Vector3 StartPosition;

	[HideInInspector]
	public Vector3 EndPosition;

	[Range(0f, 1f)]
	public float ExplosionProgressRatio = 0.2f;

	public float ExplosionMinRange;

	public float ExplosionMaxRange;

	public AnimationCurve ExplosionCurve;

	public AnimationCurve DestinationCurve;

	public float MinRotationSpeed;

	public float MaxRotationSpeed;

	private Vector3 _explosionPosition;

	private float _rotationSpeed;

	public override bool CanEase => false;

	public int HeldValue { get; set; }

	public override void OnStart()
	{
		base.OnStart();
		_explosionPosition = StartPosition + (Vector3)Random.insideUnitCircle.normalized * Random.Range(ExplosionMinRange, ExplosionMaxRange);
		_rotationSpeed = Random.Range(MinRotationSpeed, MaxRotationSpeed);
	}

	protected override void UpdateAnimation()
	{
		Transform target = GetTarget<Transform>();
		if (base.AnimationProgress < ExplosionProgressRatio)
		{
			float time = base.AnimationProgress / ExplosionProgressRatio;
			target.position = StartPosition + ExplosionCurve.Evaluate(time) * (_explosionPosition - StartPosition);
		}
		else
		{
			float time2 = (base.AnimationProgress - ExplosionProgressRatio) / (1f - ExplosionProgressRatio);
			target.position = _explosionPosition + DestinationCurve.Evaluate(time2) * (EndPosition - _explosionPosition);
		}
		ImageCurrency.enabled = base.AnimationProgress > 0f;
		target.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime);
	}
}
