using UnityEngine;
using UnityEngine.InputSystem;

namespace Animancer.Examples;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples/ExampleInput")]
public static class ExampleInput
{
	private static InputAction _WasdAction;

	public static Vector2 MousePosition => Mouse.current.position.ReadValue();

	public static Vector2 MousePositionDelta => Mouse.current.delta.ReadValue();

	public static Vector2 MouseScrollDelta => Mouse.current.scroll.ReadValue() * 0.01f;

	public static bool LeftMouseDown => Mouse.current.leftButton.wasPressedThisFrame;

	public static bool LeftMouseHold => Mouse.current.leftButton.isPressed;

	public static bool LeftMouseUp => Mouse.current.leftButton.wasReleasedThisFrame;

	public static bool RightMouseDown => Mouse.current.rightButton.wasPressedThisFrame;

	public static bool RightMouseHold => Mouse.current.rightButton.isPressed;

	public static bool SpaceDown => Keyboard.current.spaceKey.wasPressedThisFrame;

	public static bool SpaceHold => Keyboard.current.spaceKey.isPressed;

	public static bool SpaceUp => Keyboard.current.spaceKey.wasReleasedThisFrame;

	public static bool LeftShiftHold => Keyboard.current.leftShiftKey.isPressed;

	public static bool Number1Up => Keyboard.current.digit1Key.wasReleasedThisFrame;

	public static bool Number2Up => Keyboard.current.digit2Key.wasReleasedThisFrame;

	public static Vector2 WASD
	{
		get
		{
			if (_WasdAction == null)
			{
				_WasdAction = new InputAction("WASD");
				_WasdAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
					.With("Left", "<Keyboard>/a")
					.With("Right", "<Keyboard>/d");
				_WasdAction.Enable();
			}
			return _WasdAction.ReadValue<Vector2>();
		}
	}
}
