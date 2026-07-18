using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFloat3Slider : UIWindow, IPointerClickHandler, IEventSystemHandler
{
	public delegate void UserChangedValue(float3 value);

	public delegate void UserFinishedChanges();

	[Header("References")]
	public Slider ValueSlider;

	public Button AdvancedButton;

	public GameObject AdvancedPanel;

	public TMP_InputField ValueX;

	public TMP_InputField ValueY;

	public TMP_InputField ValueZ;

	public RectTransformPlacement TooltipPlacement;

	public UIElementHovered PanelToCheckForFocus;

	private float3 _minValue;

	private float3 _maxValue;

	private float3 _currentValue;

	public event UserChangedValue ActionUserChangedValue;

	public event UserFinishedChanges ActionUserFinishedChanges;

	public void Show(float3 minValue, float3 maxValue, float3 currentValue, bool isUnlocked, RectTransform sourceRectTransform, UserChangedValue onValueChange, UserFinishedChanges onFinishedChanges)
	{
		Show();
		TooltipPlacement.Place(sourceRectTransform);
		_minValue = minValue;
		_maxValue = maxValue;
		_currentValue = currentValue;
		ValueX.interactable = _maxValue.x != 0f && isUnlocked;
		ValueY.interactable = _maxValue.y != 0f && isUnlocked;
		ValueZ.interactable = _maxValue.z != 0f && isUnlocked;
		ValueSlider.value = ValuesToRatio(_minValue, _maxValue, _currentValue);
		ValueX.text = _currentValue.x.ToString();
		ValueY.text = _currentValue.y.ToString();
		ValueZ.text = _currentValue.z.ToString();
		ActionUserChangedValue += onValueChange;
		ActionUserFinishedChanges += onFinishedChanges;
	}

	public void OnAdvancedClicked()
	{
		AdvancedPanel.SetActive(!AdvancedPanel.activeInHierarchy);
		AdvancedButton.GetComponent<Image>().color = (AdvancedPanel.activeInHierarchy ? Color.white : Color.grey);
	}

	public void OnInputsEdited()
	{
		float x = Mathf.Clamp(float.Parse(ValueX.text), _minValue.x, _maxValue.x);
		float y = Mathf.Clamp(float.Parse(ValueY.text), _minValue.y, _maxValue.y);
		float z = Mathf.Clamp(float.Parse(ValueZ.text), _minValue.z, _maxValue.z);
		float3 newFloat = new float3(x, y, z);
		ChangeValue(newFloat);
	}

	public void OnSliderChanged(float value)
	{
		float3 newFloat = RatioToValues(value);
		ChangeValue(newFloat);
	}

	private void ChangeValue(float3 newFloat3)
	{
		ValueX.text = newFloat3.x.ToString();
		ValueY.text = newFloat3.y.ToString();
		ValueZ.text = newFloat3.z.ToString();
		this.ActionUserChangedValue?.Invoke(newFloat3);
	}

	private float3 RatioToValues(float value)
	{
		float x = ((_maxValue.x > 0f) ? (_minValue.x + (_maxValue.x - _minValue.x) * value) : 0f);
		float y = ((_maxValue.y > 0f) ? (_minValue.y + (_maxValue.y - _minValue.y) * value) : 0f);
		float z = ((_maxValue.z > 0f) ? (_minValue.z + (_maxValue.z - _minValue.z) * value) : 0f);
		return new float3(x, y, z);
	}

	private float ValuesToRatio(float3 min, float3 max, float3 current)
	{
		float num = ((max.x > 0f) ? ((current.x - min.x) / (max.x - min.x)) : (-1f));
		float num2 = ((max.y > 0f) ? ((current.y - min.y) / (max.y - min.y)) : (-1f));
		float num3 = ((max.z > 0f) ? ((current.z - min.z) / (max.z - min.z)) : (-1f));
		float num4 = 0f;
		float num5 = 0f;
		if (num != -1f)
		{
			num4 += 1f;
			num5 += num;
		}
		if (num2 != -1f)
		{
			num4 += 1f;
			num5 += num2;
		}
		if (num3 != -1f)
		{
			num4 += 1f;
			num5 += num3;
		}
		return num5 / num4;
	}

	public override void Back()
	{
		this.ActionUserFinishedChanges?.Invoke();
		AdvancedPanel.SetActive(value: false);
		AdvancedButton.GetComponent<Image>().color = Color.grey;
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
