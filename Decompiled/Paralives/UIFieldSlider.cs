using System;
using System.Globalization;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class UIFieldSlider : UIField
{
	public float MinValue { get; set; }

	public float MaxValue { get; set; }

	public bool IsDecimalType
	{
		get
		{
			if (!(base.FieldType == typeof(float)) && !(base.FieldType == typeof(double)))
			{
				return base.FieldType == typeof(decimal);
			}
			return true;
		}
	}

	public override void SetValue(object fieldObject)
	{
		float num = (float)fieldObject;
		if (!UIFieldGameObject.InputField1.isFocused)
		{
			UIFieldGameObject.InputField1.text = num.ToString(CultureInfo.InvariantCulture);
		}
		float valueWithoutNotify = (num - MinValue) / (MaxValue - MinValue);
		UIFieldGameObject.Slider.SetValueWithoutNotify(valueWithoutNotify);
	}

	public override void OnEndEdit()
	{
		float num = float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		SetFieldValue(num);
	}

	public override void Init()
	{
		UIFieldGameObject.InputField1.contentType = (IsDecimalType ? TMP_InputField.ContentType.DecimalNumber : TMP_InputField.ContentType.IntegerNumber);
		UIFieldGameObject.InputField1.readOnly = base.HasDisableInspectorEditionAttribute;
	}

	public override void SetInspectorColor(Color color)
	{
		base.SetInspectorColor(color);
		UIFieldGameObject.Slider.fillRect.GetComponent<Image>().color = color;
	}

	public override void OnSliderValueChanged()
	{
		float value = UIFieldGameObject.Slider.value;
		float num = math.lerp(MinValue, MaxValue, value);
		if (IsDecimalType && base.RoundDecimal > -1)
		{
			num = (float)Math.Round(num, base.RoundDecimal);
		}
		else if (!IsDecimalType)
		{
			num = (int)math.round(num);
		}
		SetFieldValue(num);
	}
}
