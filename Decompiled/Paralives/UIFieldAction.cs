using System;
using UnityEngine;

public class UIFieldAction : UIField
{
	private Action _action;

	public override void SetValue(object fieldObject)
	{
		_action = (Action)fieldObject;
	}

	public override void OnActionButtonClicked()
	{
		if (_action != null)
		{
			_action();
		}
		else
		{
			Debug.LogError("System.Action is null for field " + GetFormattedFieldName());
		}
	}

	public override void Init()
	{
		UIFieldGameObject.LabelFieldName.Key = GetFormattedFieldName().Replace("Action", "").Trim();
		UIFieldGameObject.ButtonActionLabel.text = "GO";
	}
}
