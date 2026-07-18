using UnityEngine;
using UnityEngine.EventSystems;

public class Focusable : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
	[Header("Focusable")]
	public bool IsFirstFocused;

	public FocusShortcut FocusShortcut;

	public bool IsShoulderButton;

	private bool _isFocused;

	protected FocusableGroup _focusableGroup;

	private bool _isHovered;

	private bool _justEnabled;

	public bool Interactable { get; set; } = true;

	public bool IsPressed { get; set; }

	public bool IsClickCanceled { get; set; }

	public bool IsFocused
	{
		get
		{
			return _isFocused;
		}
		set
		{
			if (_isFocused != value)
			{
				_isFocused = value;
				if (_isFocused)
				{
					OnFocusGained();
				}
				else
				{
					OnFocusLost();
				}
			}
		}
	}

	public bool IsMouseHovered
	{
		get
		{
			return _isHovered;
		}
		set
		{
			_justEnabled = false;
			if (_isHovered != value)
			{
				_isHovered = value;
				if (_isHovered)
				{
					OnHoverGained();
				}
				else
				{
					OnHoverLost();
				}
			}
		}
	}

	public void SetIsFocusedNoCallback(bool value)
	{
		_isFocused = value;
	}

	private void OnEnable()
	{
		_justEnabled = true;
		IsPressed = false;
		_focusableGroup = GetComponentInParent<FocusableGroup>();
		if (_focusableGroup != null)
		{
			_focusableGroup.RegistrerFocusable(this);
		}
		else
		{
			Debug.LogError("Focusable has no parent FocusableGroup");
		}
	}

	private void OnDisable()
	{
		IsMouseHovered = false;
		if (_focusableGroup != null)
		{
			_focusableGroup.UnregisterFocusable(this);
		}
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
		if (Interactable)
		{
			ClickDown();
		}
	}

	public void ClickDown(bool setIsPressed = true)
	{
		if (Interactable)
		{
			if (setIsPressed)
			{
				IsPressed = true;
			}
			if (_focusableGroup != null)
			{
				_focusableGroup.IsUsingGamePad = false;
				_focusableGroup.SetFocused(this);
			}
		}
	}

	public virtual void OnPointerUp(PointerEventData eventData)
	{
		if (Interactable)
		{
			ClickUp(eventData.button);
		}
	}

	public void ClickUp(PointerEventData.InputButton button)
	{
		if (!Interactable)
		{
			return;
		}
		if (!IsClickCanceled && (_isHovered || (_justEnabled && IsPressed)))
		{
			if (button == PointerEventData.InputButton.Left)
			{
				OnClick();
			}
			if (button == PointerEventData.InputButton.Right)
			{
				OnRightClick();
			}
			if (button == PointerEventData.InputButton.Middle)
			{
				OnMiddleClick();
			}
		}
		IsPressed = false;
		IsClickCanceled = false;
	}

	protected virtual void OnClick()
	{
	}

	protected virtual void OnRightClick()
	{
	}

	protected virtual void OnMiddleClick()
	{
	}

	protected virtual void OnFocusGained()
	{
	}

	protected virtual void OnFocusLost()
	{
	}

	protected virtual void OnHoverGained()
	{
	}

	protected virtual void OnHoverLost()
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		IsMouseHovered = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		IsMouseHovered = false;
	}
}
