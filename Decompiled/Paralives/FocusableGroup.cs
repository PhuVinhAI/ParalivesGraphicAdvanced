using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FocusableGroup : MonoBehaviour
{
	private List<Focusable> _focusables = new List<Focusable>();

	public bool IsUsingGamePad { get; set; }

	public void RegistrerFocusable(Focusable focusable)
	{
		_focusables.Add(focusable);
	}

	public void UnregisterFocusable(Focusable focusable)
	{
		_focusables.Remove(focusable);
	}

	public virtual void NavigateMenuArrows(HybridPlayer hybridPlayer)
	{
		if (hybridPlayer.ButtonDPadLeft.IntervalPressed)
		{
			Navigate(hybridPlayer, new Vector2(-1f, 0f), isShoulderButton: false);
		}
		else if (hybridPlayer.ButtonDPadRight.IntervalPressed)
		{
			Navigate(hybridPlayer, new Vector2(1f, 0f), isShoulderButton: false);
		}
		else if (hybridPlayer.ButtonDPadDown.IntervalPressed)
		{
			Navigate(hybridPlayer, new Vector2(0f, -1f), isShoulderButton: false);
		}
		else if (hybridPlayer.ButtonDPadUp.IntervalPressed)
		{
			Navigate(hybridPlayer, new Vector2(0f, 1f), isShoulderButton: false);
		}
		else if (hybridPlayer.CameraMovement.IntervalPressed)
		{
			Navigate(hybridPlayer, GetFourDirectionsInputVector2(hybridPlayer.CameraMovement.Value.normalized), isShoulderButton: false);
		}
	}

	public Vector2 GetFourDirectionsInputVector2(Vector2 direction)
	{
		if (Vector2.Angle(direction, new Vector2(0f, 1f)) < 45f)
		{
			return new Vector2(0f, 1f);
		}
		if (Vector2.Angle(direction, new Vector2(1f, 0f)) < 45f)
		{
			return new Vector2(1f, 0f);
		}
		if (Vector2.Angle(direction, new Vector2(0f, -1f)) < 45f)
		{
			return new Vector2(0f, -1f);
		}
		return new Vector2(-1f, 0f);
	}

	public virtual void NavigateMenuShoulders(HybridPlayer hybridPlayer)
	{
		if (hybridPlayer.ButtonLeftShoulder.IntervalPressed)
		{
			Navigate(hybridPlayer, new Vector2(-1f, 0f), isShoulderButton: true);
		}
		if (hybridPlayer.ButtonRightShoulder.IntervalPressed)
		{
			Navigate(hybridPlayer, new Vector2(1f, 0f), isShoulderButton: true);
		}
	}

	public void NavigateMenuDoClick(HybridPlayer hybridPlayer)
	{
		if (hybridPlayer.ButtonConfirm.Down)
		{
			IsUsingGamePad = hybridPlayer.IsUsingGamePad;
			GetFocused(isShoulderButton: false)?.ClickDown();
		}
		if (hybridPlayer.ButtonConfirm.Up)
		{
			IsUsingGamePad = hybridPlayer.IsUsingGamePad;
			GetFocused(isShoulderButton: false)?.ClickUp(PointerEventData.InputButton.Left);
		}
	}

	public void FocusDefaultFocusable()
	{
		FocusDefaultFocusable(isShoulderButton: true);
		FocusDefaultFocusable(isShoulderButton: false);
	}

	public bool FocusDefaultFocusable(bool isShoulderButton)
	{
		bool num = GetFocused(isShoulderButton) != null;
		if (!num)
		{
			SetDefaultFocused(isShoulderButton);
		}
		return num;
	}

	private void Navigate(HybridPlayer hybridPlayer, Vector2 direction, bool isShoulderButton)
	{
		IsUsingGamePad = hybridPlayer.IsUsingGamePad;
		Focusable focused = GetFocused(isShoulderButton);
		if (!FocusDefaultFocusable(isShoulderButton))
		{
			return;
		}
		_focusables.IndexOf(focused);
		Focusable focusableInDirection = GetFocusableInDirection(focused, direction, isShoulderButton);
		if (focusableInDirection != null)
		{
			focusableInDirection.IsFocused = true;
			focused.IsFocused = false;
			if (isShoulderButton)
			{
				focusableInDirection.ClickDown(setIsPressed: false);
			}
		}
	}

	public bool HasFocused(bool isShoulderButton)
	{
		return GetFocused(isShoulderButton) != null;
	}

	public Focusable GetFocused(bool isShoulderButton)
	{
		foreach (Focusable focusable in _focusables)
		{
			if (focusable.IsShoulderButton == isShoulderButton && focusable.IsFocused)
			{
				return focusable;
			}
		}
		return null;
	}

	public void SetFocused(Focusable newFocused)
	{
		for (int i = 0; i < _focusables.Count; i++)
		{
			Focusable focusable = _focusables[i];
			if (focusable.IsShoulderButton == newFocused.IsShoulderButton)
			{
				focusable.IsFocused = focusable == newFocused;
			}
		}
	}

	private Focusable GetFocusableInDirection(Focusable source, Vector2 direction, bool isShoulderButton)
	{
		Focusable focusableInDirection = GetFocusableInDirection(source, source.transform.position, direction, isShoulderButton, wantsToWrap: false);
		if (focusableInDirection == null)
		{
			focusableInDirection = GetFocusableInDirection(source, source.transform.position, direction, isShoulderButton, wantsToWrap: true);
		}
		return focusableInDirection;
	}

	private Focusable GetFocusableInDirection(Focusable source, Vector2 sourcePosition, Vector2 direction, bool isShoulderButton, bool wantsToWrap)
	{
		float num = float.MaxValue;
		Focusable result = null;
		if (wantsToWrap)
		{
			if (direction.x == 1f)
			{
				sourcePosition.x = GetLeftMostFocusable(isShoulderButton).transform.position.x - Settings.Instance.UI.WrapExtraPositionOffset;
			}
			else if (direction.x == -1f)
			{
				sourcePosition.x = GetRightMostFocusable(isShoulderButton).transform.position.x + Settings.Instance.UI.WrapExtraPositionOffset;
			}
			else if (direction.y == 1f)
			{
				sourcePosition.y = GetBottomMostFocusable(isShoulderButton).transform.position.y - Settings.Instance.UI.WrapExtraPositionOffset;
			}
			else if (direction.y == -1f)
			{
				sourcePosition.y = GetTopMostFocusable(isShoulderButton).transform.position.y + Settings.Instance.UI.WrapExtraPositionOffset;
			}
		}
		foreach (Focusable focusable in _focusables)
		{
			if (focusable.IsShoulderButton != isShoulderButton || !(focusable != source))
			{
				continue;
			}
			Vector2 vector = focusable.transform.position;
			Vector2 normalized = (vector - sourcePosition).normalized;
			float num2 = Vector2.Angle(direction, normalized);
			if (num2 < Settings.Instance.UI.NavigationMaxAngle)
			{
				float navigationMinMatchingAngleCoeficient = Settings.Instance.UI.NavigationMinMatchingAngleCoeficient;
				float b = 1f;
				float num3 = Mathf.Lerp(navigationMinMatchingAngleCoeficient, b, Mathf.Max(0.01f, num2 / 89.99f));
				float num4 = Vector2.Distance(vector, sourcePosition) * num3;
				if (num4 < num)
				{
					num = num4;
					result = focusable;
				}
			}
		}
		return result;
	}

	public Focusable SetDefaultFocused(bool isShoulderButton)
	{
		foreach (Focusable focusable2 in _focusables)
		{
			if (focusable2.IsShoulderButton == isShoulderButton && focusable2.IsFirstFocused)
			{
				focusable2.IsFocused = true;
				return focusable2;
			}
		}
		Focusable leftMostFocusable = GetLeftMostFocusable(isShoulderButton);
		Focusable topMostFocusable = GetTopMostFocusable(isShoulderButton);
		if (leftMostFocusable == null || topMostFocusable == null)
		{
			return null;
		}
		Vector3 b = new Vector3(leftMostFocusable.transform.position.x, topMostFocusable.transform.position.y);
		Focusable focusable = null;
		float num = float.MaxValue;
		foreach (Focusable focusable3 in _focusables)
		{
			if (focusable3.IsShoulderButton == isShoulderButton)
			{
				float num2 = Vector3.Distance(focusable3.transform.position, b);
				if (num2 < num)
				{
					num = num2;
					focusable = focusable3;
				}
			}
		}
		if (focusable != null)
		{
			focusable.IsFocused = true;
		}
		return focusable;
	}

	public Focusable GetLeftMostFocusable(bool isShoulderButton)
	{
		Focusable result = null;
		float num = float.MaxValue;
		foreach (Focusable focusable in _focusables)
		{
			if (focusable.IsShoulderButton == isShoulderButton && focusable.transform.position.x < num)
			{
				num = focusable.transform.position.x;
				result = focusable;
			}
		}
		return result;
	}

	public Focusable GetRightMostFocusable(bool isShoulderButton)
	{
		Focusable result = null;
		float num = float.MinValue;
		foreach (Focusable focusable in _focusables)
		{
			if (focusable.IsShoulderButton == isShoulderButton && focusable.transform.position.x > num)
			{
				num = focusable.transform.position.x;
				result = focusable;
			}
		}
		return result;
	}

	public Focusable GetTopMostFocusable(bool isShoulderButton)
	{
		Focusable result = null;
		float num = float.MinValue;
		foreach (Focusable focusable in _focusables)
		{
			if (focusable.IsShoulderButton == isShoulderButton && focusable.transform.position.y > num)
			{
				num = focusable.transform.position.y;
				result = focusable;
			}
		}
		return result;
	}

	public Focusable GetBottomMostFocusable(bool isShoulderButton)
	{
		Focusable result = null;
		float num = float.MaxValue;
		foreach (Focusable focusable in _focusables)
		{
			if (focusable.IsShoulderButton == isShoulderButton && focusable.transform.position.y < num)
			{
				num = focusable.transform.position.y;
				result = focusable;
			}
		}
		return result;
	}
}
