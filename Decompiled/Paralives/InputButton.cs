using System;
using UnityEngine;

public class InputButton : InputBase
{
	public Action OnDown;

	public Action OnUp;

	public float Value;

	private int _isHoldingNavigationInputCount;

	private float _timerIsHoldingNavigationInput;

	public bool Down { get; private set; }

	public bool Up { get; private set; }

	public bool Pressed { get; private set; }

	public bool IntervalPressed { get; private set; }

	public void SetValue(float state)
	{
		Value = state;
		bool flag = (Down = state > 0.5f);
		Up = !flag;
		Pressed = false;
		if (Down && OnDown != null)
		{
			OnDown();
		}
		if (Up && OnUp != null)
		{
			OnUp();
		}
	}

	public override void Update()
	{
		if (Down)
		{
			Down = false;
			Pressed = true;
		}
		if (Up)
		{
			Up = false;
			Pressed = false;
		}
		float num = 0.5f;
		float num2 = 0.15f;
		IntervalPressed = false;
		if (Pressed)
		{
			if (_timerIsHoldingNavigationInput == 0f)
			{
				IntervalPressed = true;
				_isHoldingNavigationInputCount++;
			}
			_timerIsHoldingNavigationInput += Time.unscaledDeltaTime;
			if (_timerIsHoldingNavigationInput >= ((_isHoldingNavigationInputCount <= 1) ? num : num2))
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
