using System.Collections.Generic;
using UnityEngine;

public class UIListItemBase : ParaToggle
{
	private float _lastClickTime;

	public UIList ParentUIList { get; set; }

	protected override void OnClick()
	{
		if (ParentUIList == null)
		{
			return;
		}
		if (ParentUIList.InSelectionMode)
		{
			if (Time.unscaledTime - _lastClickTime <= 0.2f)
			{
				OnListItemClicked();
			}
			else
			{
				bool isOn = base.IsOn;
				bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
				bool flag2 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
				if (ParentUIList.CanMultiSelect && flag2)
				{
					ParentUIList.PerformShiftSelection(this);
				}
				else
				{
					if (!flag || !ParentUIList.CanMultiSelect)
					{
						ParentUIList.DeselectAllItems();
					}
					ParentUIList.ShiftSelectionStartItem = this;
					base.IsOn = !flag || !isOn;
				}
			}
		}
		else
		{
			OnListItemClicked();
		}
		_lastClickTime = Time.unscaledTime;
	}

	protected virtual void OnListItemClicked()
	{
		PerformClickActions();
	}

	public virtual void OnDeactivateForPool()
	{
		SetIsOnNoCallback(value: false);
		SetIsFocusedNoCallback(value: false);
	}

	public virtual void OnCtrlTTranslate()
	{
	}

	public virtual void OnF12SearchReferences()
	{
	}

	public void OnF12SearchCompleted(List<string> results)
	{
		if (results.Count == 0)
		{
			UI.Get<UIFloatingText>().HideAllItems();
		}
		else
		{
			SettingSearchManager.Instance.OpenControlPanel(results[0]);
		}
	}
}
