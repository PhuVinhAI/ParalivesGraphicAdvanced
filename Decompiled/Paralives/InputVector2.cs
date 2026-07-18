using UnityEngine;

public class InputVector2 : InputBase
{
	public bool IntervalPressed;

	private int _isHoldingNavigationInputCount;

	private float _timerIsHoldingNavigationInput;

	public Vector2 Value { get; private set; }

	public Vector2 SmoothValue { get; private set; }

	public float SmoothingSpeed { get; set; }

	public void SetValue(Vector2 value)
	{
		Value = value;
	}

	public override void Update()
	{
		if (SmoothingSpeed <= 0f)
		{
			SmoothValue = Value;
		}
		else
		{
			SmoothValue = Vector2.MoveTowards(SmoothValue, Value, Time.unscaledDeltaTime * SmoothingSpeed);
		}
		float num = 0.7f;
		float num2 = 0.5f;
		float num3 = 0.15f;
		IntervalPressed = false;
		if (Value.magnitude > num)
		{
			if (_timerIsHoldingNavigationInput == 0f)
			{
				IntervalPressed = true;
				_isHoldingNavigationInputCount++;
			}
			_timerIsHoldingNavigationInput += Time.unscaledDeltaTime;
			if (_timerIsHoldingNavigationInput >= ((_isHoldingNavigationInputCount <= 1) ? num2 : num3))
			{
				_timerIsHoldingNavigationInput = 0f;
			}
		}
		else
		{
			_timerIsHoldingNavigationInput = 0f;
			_isHoldingNavigationInputCount = 0;
		}
	}
}
