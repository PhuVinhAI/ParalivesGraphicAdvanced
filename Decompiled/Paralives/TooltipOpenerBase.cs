using Setting;
using UnityEngine;

[RequireComponent(typeof(Focusable))]
public class TooltipOpenerBase : MonoBehaviour
{
	private Focusable _focusable;

	private FocusableGroup _focusableGroup;

	private float _hoveredTime;

	private float _lastHovered;

	private float _settingShowTooltipDelayMouse;

	private float _settingShowTooltipDelayGamepad;

	public bool IsHovered
	{
		get
		{
			if (_focusable == null || _focusableGroup == null)
			{
				OnEnable();
			}
			if (!_focusable.IsMouseHovered || _focusableGroup.IsUsingGamePad)
			{
				if (_focusable.IsFocused)
				{
					return _focusableGroup.IsUsingGamePad;
				}
				return false;
			}
			return true;
		}
	}

	public float SettingShowToolTipDelay
	{
		get
		{
			if (!_focusableGroup.IsUsingGamePad)
			{
				return _settingShowTooltipDelayMouse;
			}
			return _settingShowTooltipDelayGamepad;
		}
	}

	private void Update()
	{
		if (IsHovered)
		{
			_hoveredTime += Time.unscaledDeltaTime;
		}
		else
		{
			_hoveredTime = 0f;
		}
		bool key = Input.GetKey(KeyCode.LeftAlt);
		if (_hoveredTime > SettingShowToolTipDelay && _lastHovered <= SettingShowToolTipDelay)
		{
			OnShowTooltip();
		}
		else if (_hoveredTime == 0f && _lastHovered > 0f && !key)
		{
			OnHideTooltip();
		}
		if (!key)
		{
			_lastHovered = _hoveredTime;
		}
	}

	protected virtual void OnShowTooltip()
	{
	}

	protected virtual void OnHideTooltip()
	{
	}

	private void OnEnable()
	{
		_settingShowTooltipDelayMouse = Settings.Get<Accessibility>().ShowTooltipDelayMouse;
		_settingShowTooltipDelayGamepad = 0.35f;
		_focusable = GetComponent<Focusable>();
		_focusableGroup = GetComponentInParent<FocusableGroup>();
	}

	private void OnDisable()
	{
		OnHideTooltip();
	}

	protected bool GetPlayerOwnerIndex(out int playerIndex)
	{
		UIWindow componentInParent = GetComponentInParent<UIWindow>();
		if (componentInParent == null)
		{
			playerIndex = -1;
			return false;
		}
		playerIndex = componentInParent.PlayerOwnerIndex;
		return true;
	}
}
