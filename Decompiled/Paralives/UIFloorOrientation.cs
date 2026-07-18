using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFloorOrientation : UIWindow, IPointerClickHandler, IEventSystemHandler
{
	public delegate void UserChangedValue(float value);

	public delegate void UserFinishedChanges();

	[Header("References")]
	public Slider ValueSlider;

	public RectTransformPlacement RectTransformPlacement;

	public UIElementHovered PanelToCheckForFocus;

	private float _currentValue;

	private float[] _allValues;

	private int _selectedValue;

	private float _angleSnapDistance;

	public event UserChangedValue ActionUserChangedValue;

	public event UserFinishedChanges ActionUserFinishedChanges;

	public void Show(float currentValue, float[] allValues, RectTransform sourceRectTransform, UserChangedValue onValueChange, UserFinishedChanges onFinishedChanges)
	{
		Show();
		RectTransformPlacement.Place(sourceRectTransform);
		_angleSnapDistance = Settings.Get<NodeSegment>().FloorRotationAngleSnapDistance;
		_allValues = allValues;
		_currentValue = currentValue;
		_selectedValue = -1;
		for (int i = 0; i < allValues.Length; i++)
		{
			if (currentValue == allValues[i])
			{
				_selectedValue = i;
			}
		}
		if (_selectedValue == -1)
		{
			for (int j = 0; j < allValues.Length - 1; j++)
			{
				if (currentValue > allValues[j] && currentValue < allValues[j + 1])
				{
					_selectedValue = j;
				}
			}
		}
		ValueSlider.value = _currentValue;
		ActionUserChangedValue += onValueChange;
		ActionUserFinishedChanges += onFinishedChanges;
	}

	public void GoClockwise()
	{
		_selectedValue++;
		if (_selectedValue == _allValues.Length)
		{
			_selectedValue = 0;
		}
		ChangeValue(_allValues[_selectedValue]);
		ValueSlider.value = _allValues[_selectedValue];
	}

	public void GoCounterClockwise()
	{
		_selectedValue--;
		if (_selectedValue < 0)
		{
			_selectedValue = _allValues.Length - 1;
		}
		ChangeValue(_allValues[_selectedValue]);
		ValueSlider.value = _allValues[_selectedValue];
	}

	public void OnSliderChanged(float newValue)
	{
		float[] allValues = _allValues;
		foreach (float num in allValues)
		{
			if (Mathf.Abs(newValue - num) < _angleSnapDistance && newValue != num)
			{
				ChangeValue(num);
				ValueSlider.SetValueWithoutNotify(num);
				return;
			}
		}
		ChangeValue(newValue);
	}

	private void ChangeValue(float newFloat)
	{
		_currentValue = newFloat;
		this.ActionUserChangedValue?.Invoke(newFloat);
	}

	public override void Back()
	{
		this.ActionUserFinishedChanges?.Invoke();
		this.ActionUserChangedValue = null;
		this.ActionUserFinishedChanges = null;
		Hide();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!PanelToCheckForFocus.IsHovered)
		{
			Back();
		}
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		if (list.Count > 1)
		{
			ExecuteEvents.Execute(list[1].gameObject, eventData, ExecuteEvents.pointerClickHandler);
		}
	}
}
