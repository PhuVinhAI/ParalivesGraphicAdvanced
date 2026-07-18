using System;
using UnityEngine;

public class UIFlyingRewardItem : UIListItemBase
{
	private float _timer;

	private UIFlyingRewards _uiFlyingRewards;

	[Header("From A to B")]
	public float StartTimeFromAToB;

	public Vector2 EndTimeFromAToBRandomRange;

	public AnimationCurve AnimationCurveFromAToB;

	public float MinExplosionDistanceFromAToB;

	public float MaxExplosionDistanceFromAToB;

	[Header("From B to C")]
	public float StartTimeFromBToC;

	public Vector2 EndTimeFromBToCRandomRange;

	public AnimationCurve AnimationCurveFromBToC;

	[Header("Other Parameters")]
	private Vector3 _positionA;

	private Vector3 _positionB;

	private Vector3 _positionC;

	private float _endTimeFromAToB;

	private float _endTimeFromBToC;

	private Action _callback;

	public void Init(UIFlyingRewards uiFlyingRewards, Vector3 spawnPosition, Vector3 destinationPosition, Action callback, float minProjectionAngle, float maxProjectionAngle, float projectionAngleOffset, float minRandomIconAngle, float maxRandomIconAngle)
	{
		_uiFlyingRewards = uiFlyingRewards;
		_callback = callback;
		_endTimeFromAToB = UnityEngine.Random.Range(EndTimeFromAToBRandomRange.x, EndTimeFromAToBRandomRange.y);
		_endTimeFromBToC = UnityEngine.Random.Range(EndTimeFromBToCRandomRange.x, EndTimeFromBToCRandomRange.y);
		_positionA = spawnPosition;
		float num = UnityEngine.Random.Range(MinExplosionDistanceFromAToB, MaxExplosionDistanceFromAToB);
		float num2 = UnityEngine.Random.Range(minProjectionAngle, maxProjectionAngle) + projectionAngleOffset;
		float x = num * Mathf.Cos(num2 * ((float)Math.PI / 180f));
		float y = num * Mathf.Sin(num2 * ((float)Math.PI / 180f));
		_positionB = spawnPosition + new Vector3(x, y);
		_positionC = destinationPosition;
		base.transform.localEulerAngles = new Vector3(0f, 0f, UnityEngine.Random.Range(minRandomIconAngle, maxRandomIconAngle));
		_timer = 0f;
		RefreshAnimatedPosition();
	}

	private void Update()
	{
		RefreshAnimatedPosition();
	}

	private void RefreshAnimatedPosition()
	{
		bool flag = _timer >= StartTimeFromAToB && _timer <= _endTimeFromAToB;
		float time = Mathf.InverseLerp(StartTimeFromAToB, _endTimeFromAToB, _timer);
		Vector3 vector = Vector3.Lerp(_positionA, _positionB, AnimationCurveFromAToB.Evaluate(time));
		bool flag2 = _timer >= StartTimeFromBToC && _timer <= _endTimeFromBToC;
		float time2 = Mathf.InverseLerp(StartTimeFromBToC, _endTimeFromBToC, _timer);
		Vector3 vector2 = Vector3.Lerp(_positionB, _positionC, AnimationCurveFromBToC.Evaluate(time2));
		if (flag && flag2)
		{
			float t = Mathf.InverseLerp(StartTimeFromBToC, _endTimeFromAToB, _timer);
			base.transform.position = Vector3.Lerp(vector, vector2, t);
		}
		else if (flag)
		{
			base.transform.position = vector;
		}
		else if (flag2)
		{
			base.transform.position = vector2;
		}
		_timer += Time.unscaledDeltaTime;
		if (_timer > _endTimeFromBToC)
		{
			_callback?.Invoke();
			_uiFlyingRewards.UIList.DeactivateAndPoolItem(this);
		}
	}
}
