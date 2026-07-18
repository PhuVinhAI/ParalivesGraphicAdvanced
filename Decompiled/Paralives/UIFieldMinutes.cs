using System.Globalization;
using TMPro;
using UnityEngine;

public class UIFieldMinutes : UIField
{
	public bool ShowDays { get; set; }

	public int MinutesInDay => 1440;

	public override void SetValue(object fieldObject)
	{
		FillInputFields(fieldObject);
	}

	public override void OnEndEdit()
	{
		SetFieldValue(ParseInputFields());
	}

	public override void Init()
	{
		InitInputField(UIFieldGameObject.InputField1, ShowDays);
		InitInputField(UIFieldGameObject.InputField2, enable: true);
		InitInputField(UIFieldGameObject.InputField3, enable: true);
		static void InitInputField(TMP_InputField InputField, bool enable)
		{
			if ((bool)InputField)
			{
				InputField.gameObject.SetActive(enable);
				InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
			}
		}
	}

	private void FillInputFields(object fieldObject)
	{
		if (fieldObject != null)
		{
			float num = (float)fieldObject;
			int num2 = (ShowDays ? Mathf.FloorToInt(num / (float)MinutesInDay) : 0);
			int num3 = (ShowDays ? Mathf.FloorToInt((num - (float)(num2 * MinutesInDay)) / 60f) : Mathf.FloorToInt(num / 60f));
			int num4 = Mathf.FloorToInt(num - (float)(num2 * MinutesInDay) - (float)(num3 * 60));
			if (!UIFieldGameObject.InputField1.isFocused)
			{
				UIFieldGameObject.InputField1.text = num2.ToString();
			}
			if (!UIFieldGameObject.InputField2.isFocused)
			{
				UIFieldGameObject.InputField2.text = num3.ToString();
			}
			if (!UIFieldGameObject.InputField3.isFocused)
			{
				UIFieldGameObject.InputField3.text = num4.ToString();
			}
		}
	}

	private object ParseInputFields()
	{
		int num = int.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		int num2 = int.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture);
		int num3 = int.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture);
		return num * MinutesInDay + num2 * 60 + num3;
	}
}
