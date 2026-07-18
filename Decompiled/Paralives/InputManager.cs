using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
	public static InputManager Instance { get; private set; }

	public static bool Shift
	{
		get
		{
			if (!Keyboard.current.leftShiftKey.isPressed)
			{
				return Keyboard.current.rightShiftKey.isPressed;
			}
			return true;
		}
	}

	public static bool ControlOrCommand
	{
		get
		{
			if (!Keyboard.current.leftCtrlKey.isPressed && !Keyboard.current.rightCtrlKey.isPressed && !Keyboard.current.leftCommandKey.isPressed)
			{
				return Keyboard.current.rightCommandKey.isPressed;
			}
			return true;
		}
	}

	public static bool Alt
	{
		get
		{
			if (!Keyboard.current.leftAltKey.isPressed)
			{
				return Keyboard.current.rightAltKey.isPressed;
			}
			return true;
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	public Vector3 GetCursorPosition(int playerIndex)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		if (!hybridPlayer.IsUsingGamePad)
		{
			return Input.mousePosition;
		}
		return hybridPlayer.ScreenCenterPosition;
	}

	public bool IsPointerOverUI(int playerIndex)
	{
		return EventSystem.current.IsPointerOverGameObject();
	}

	public bool IsPointerOverUIWithoutComponent<T>(int playerIndex)
	{
		return UIManager.IsPointerOverUIWithoutComponent<T>(GetCursorPosition(playerIndex));
	}

	public T GetUIElementUnderPointer<T>(int playerIndex, bool checkFirstRaycastHitOnly) where T : class
	{
		return PlayerManager.Instance.GetHybridPlayer(playerIndex).UIManager.GetUIElementUnderPointer<T>(GetCursorPosition(playerIndex), checkFirstRaycastHitOnly);
	}
}
