using UnityEngine;

public class InputFloat : InputBase
{
	public bool IntervalPressed;

	private int _isHoldingNavigationInputCount;

	private float _timerIsHoldingNavigationInput;

	public float Value { get; private set; }

	public float SmoothValue { get; private set; }

	public float SmoothingSpeed { get; set; }

	public void SetValue(float value)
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
			SmoothValue = Mathf.MoveTowards(SmoothValue, Value, Time.unscaledDeltaTime * SmoothingSpeed);
		}
		float num = 0.7f;
		float num2 = 0.5f;
		float num3 = 0.15f;
		IntervalPressed = false;
		if (Mathf.Abs(Value) > num)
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
