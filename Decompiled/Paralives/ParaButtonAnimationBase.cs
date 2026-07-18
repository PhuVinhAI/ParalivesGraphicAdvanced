using UnityEngine;

public abstract class ParaButtonAnimationBase : MonoBehaviour
{
	public ButtonStateToAnimate StateToAnimate;

	private ParaToggle _paraToggle;

	private Focusable _focusable;

	private FocusableGroup _focusableGroup;

	private bool _hasFocusable;

	private bool _hasToggle;

	public bool IsStateActive
	{
		get
		{
			if (StateToAnimate == ButtonStateToAnimate.IsPressed)
			{
				if (Interactable && _hasFocusable)
				{
					return _focusable.IsPressed;
				}
				return false;
			}
			if (StateToAnimate == ButtonStateToAnimate.IsOn)
			{
				if (_hasToggle)
				{
					return _paraToggle.IsOn;
				}
				return false;
			}
			if (StateToAnimate == ButtonStateToAnimate.IsGamepadFocused)
			{
				if (Interactable && _hasFocusable && _focusable.IsFocused)
				{
					return _focusableGroup.IsUsingGamePad;
				}
				return false;
			}
			if (StateToAnimate == ButtonStateToAnimate.IsMouseHovered)
			{
				if (Interactable && _hasFocusable && _focusable.IsMouseHovered)
				{
					return !_focusableGroup.IsUsingGamePad;
				}
				return false;
			}
			return false;
		}
	}

	public bool Interactable
	{
		get
		{
			if (!_hasFocusable)
			{
				return false;
			}
			return _focusable.Interactable;
		}
	}

	private void OnEnable()
	{
		_focusableGroup = GetComponentInParent<FocusableGroup>();
		_focusable = GetComponent<Focusable>();
		_paraToggle = GetComponent<ParaToggle>();
		_hasFocusable = _focusable != null;
		_hasToggle = _paraToggle != null;
	}
}
