using UnityEngine;
using UnityEngine.InputSystem;

namespace TriLibCore.Samples;

public class AbstractInputSystem : MonoBehaviour
{
	private float _lastMultiTouchDistance;

	protected bool GetMouseButton(int index)
	{
		if (Mouse.current != null)
		{
			switch (index)
			{
			case 0:
				return Mouse.current.leftButton.isPressed;
			case 1:
				return Mouse.current.rightButton.isPressed;
			case 2:
				return Mouse.current.middleButton.isPressed;
			}
		}
		return false;
	}

	protected bool GetMouseButtonDown(int index)
	{
		if (Mouse.current != null)
		{
			switch (index)
			{
			case 0:
				return Mouse.current.leftButton.wasPressedThisFrame;
			case 1:
				return Mouse.current.middleButton.wasPressedThisFrame;
			case 2:
				return Mouse.current.rightButton.wasPressedThisFrame;
			}
		}
		return false;
	}

	protected float GetAxis(string axisName)
	{
		switch (axisName)
		{
		case "Mouse X":
			if (Mouse.current == null)
			{
				return 0f;
			}
			return Mouse.current.delta.x.ReadValue();
		case "Mouse Y":
			if (Mouse.current == null)
			{
				return 0f;
			}
			return Mouse.current.delta.y.ReadValue();
		case "Horizontal":
			if (Keyboard.current == null)
			{
				return 0f;
			}
			if (!Keyboard.current.leftArrowKey.isPressed)
			{
				if (!Keyboard.current.rightArrowKey.isPressed)
				{
					return 0f;
				}
				return 1f;
			}
			return -1f;
		case "Vertical":
			if (Keyboard.current == null)
			{
				return 0f;
			}
			if (!Keyboard.current.downArrowKey.isPressed)
			{
				if (!Keyboard.current.upArrowKey.isPressed)
				{
					return 0f;
				}
				return 1f;
			}
			return -1f;
		default:
			return 0f;
		}
	}

	protected bool GetKey(KeyCode keyCode)
	{
		if (Keyboard.current != null)
		{
			switch (keyCode)
			{
			case KeyCode.LeftAlt:
				return Keyboard.current.leftAltKey.isPressed;
			case KeyCode.RightAlt:
				return Keyboard.current.rightAltKey.isPressed;
			}
		}
		return false;
	}

	protected Vector2 GetMouseScrollDelta()
	{
		if (Mouse.current == null)
		{
			return default(Vector2);
		}
		return Mouse.current.scroll.ReadValue() * 0.01f;
	}
}
