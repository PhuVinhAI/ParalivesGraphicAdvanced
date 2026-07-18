using System;
using System.Globalization;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class UIFieldInput : UIField
{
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
		InitInputField(UIFieldGameObject.InputField1);
		InitInputField(UIFieldGameObject.InputField2);
		InitInputField(UIFieldGameObject.InputField3);
		InitInputField(UIFieldGameObject.InputField4);
		void InitInputField(TMP_InputField InputField)
		{
			if ((bool)InputField)
			{
				InputField.readOnly = base.HasDisableInspectorEditionAttribute;
				if (base.FieldType == typeof(int) || base.FieldType == typeof(ulong) || base.FieldType == typeof(long) || base.FieldType == typeof(byte))
				{
					InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
				}
				else if (base.FieldType == typeof(float) || base.FieldType == typeof(double) || base.FieldType == typeof(decimal))
				{
					InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
				}
				else
				{
					InputField.contentType = TMP_InputField.ContentType.Standard;
				}
			}
		}
	}

	private void FillInputFields(object fieldObject)
	{
		if (fieldObject != null)
		{
			if (fieldObject is string && !UIFieldGameObject.InputField1.isFocused)
			{
				UIFieldGameObject.InputField1.text = (string)fieldObject;
			}
			else if ((fieldObject is int || fieldObject is ulong || fieldObject is byte || fieldObject is string) && !UIFieldGameObject.InputField1.isFocused)
			{
				UIFieldGameObject.InputField1.text = ((IConvertible)fieldObject).ToString(CultureInfo.InvariantCulture);
			}
			else if ((fieldObject is float || fieldObject is decimal || fieldObject is double) && !UIFieldGameObject.InputField1.isFocused)
			{
				UIFieldGameObject.InputField1.text = Round((float)fieldObject).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is float2 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused)
			{
				float2 float5 = (float2)fieldObject;
				UIFieldGameObject.InputField1.text = Round(float5.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(float5.y).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is Vector2 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused)
			{
				Vector2 vector = (Vector2)fieldObject;
				UIFieldGameObject.InputField1.text = Round(vector.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(vector.y).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is int2 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused)
			{
				int2 int5 = (int2)fieldObject;
				UIFieldGameObject.InputField1.text = int5.x.ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = int5.y.ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is float3 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused)
			{
				float3 float6 = (float3)fieldObject;
				UIFieldGameObject.InputField1.text = Round(float6.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(float6.y).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = Round(float6.z).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is Vector3 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused)
			{
				Vector3 vector2 = (Vector3)fieldObject;
				UIFieldGameObject.InputField1.text = Round(vector2.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(vector2.y).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = Round(vector2.z).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is int3 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused)
			{
				int3 int6 = (int3)fieldObject;
				UIFieldGameObject.InputField1.text = int6.x.ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = int6.y.ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = int6.z.ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is float4 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused && !UIFieldGameObject.InputField4.isFocused)
			{
				float4 float7 = (float4)fieldObject;
				UIFieldGameObject.InputField1.text = Round(float7.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(float7.y).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = Round(float7.z).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField4.text = Round(float7.w).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is Vector4 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused && !UIFieldGameObject.InputField4.isFocused)
			{
				Vector4 vector3 = (Vector4)fieldObject;
				UIFieldGameObject.InputField1.text = Round(vector3.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(vector3.y).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = Round(vector3.z).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField4.text = Round(vector3.w).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is int4 && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused && !UIFieldGameObject.InputField4.isFocused)
			{
				int4 int7 = (int4)fieldObject;
				UIFieldGameObject.InputField1.text = int7.x.ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = int7.y.ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = int7.z.ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField4.text = int7.w.ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is quaternion && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused && !UIFieldGameObject.InputField4.isFocused)
			{
				float4 value = ((quaternion)fieldObject).value;
				UIFieldGameObject.InputField1.text = Round(value.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(value.y).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = Round(value.z).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField4.text = Round(value.w).ToString(CultureInfo.InvariantCulture);
			}
			else if (fieldObject is Quaternion && !UIFieldGameObject.InputField1.isFocused && !UIFieldGameObject.InputField2.isFocused && !UIFieldGameObject.InputField3.isFocused && !UIFieldGameObject.InputField4.isFocused)
			{
				Quaternion quaternion2 = (Quaternion)fieldObject;
				UIFieldGameObject.InputField1.text = Round(quaternion2.x).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField2.text = Round(quaternion2.y).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField3.text = Round(quaternion2.z).ToString(CultureInfo.InvariantCulture);
				UIFieldGameObject.InputField4.text = Round(quaternion2.w).ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private object ParseInputFields()
	{
		if (base.FieldType == typeof(string))
		{
			return UIFieldGameObject.InputField1.text;
		}
		if (base.FieldType == typeof(float))
		{
			return float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		}
		if (base.FieldType == typeof(float2))
		{
			return new float2(Round(float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture)));
		}
		if (base.FieldType == typeof(float3))
		{
			return new float3(Round(float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture)));
		}
		if (base.FieldType == typeof(float4))
		{
			return new float4(Round(float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField4.text, CultureInfo.InvariantCulture)));
		}
		if (base.FieldType == typeof(Vector2))
		{
			return new Vector2(Round(float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture)));
		}
		if (base.FieldType == typeof(Vector3))
		{
			return new Vector3(Round(float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture)));
		}
		if (base.FieldType == typeof(Vector4))
		{
			return new Vector4(Round(float.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture)), Round(float.Parse(UIFieldGameObject.InputField4.text, CultureInfo.InvariantCulture)));
		}
		if (base.FieldType == typeof(double))
		{
			return Round((float)double.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture));
		}
		if (base.FieldType == typeof(ulong))
		{
			return ulong.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		}
		if (base.FieldType == typeof(int))
		{
			return int.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		}
		if (base.FieldType == typeof(int2))
		{
			return new int2(int.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture), int.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture));
		}
		if (base.FieldType == typeof(int3))
		{
			return new int3(int.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture), int.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture), int.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture));
		}
		if (base.FieldType == typeof(int4))
		{
			return new int4(int.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture), int.Parse(UIFieldGameObject.InputField2.text, CultureInfo.InvariantCulture), int.Parse(UIFieldGameObject.InputField3.text, CultureInfo.InvariantCulture), int.Parse(UIFieldGameObject.InputField4.text, CultureInfo.InvariantCulture));
		}
		if (base.FieldType == typeof(byte))
		{
			return byte.Parse(UIFieldGameObject.InputField1.text, CultureInfo.InvariantCulture);
		}
		return null;
	}

	private float Round(float value)
	{
		if (base.RoundDecimal > -1)
		{
			return (float)Math.Round(value, base.RoundDecimal);
		}
		return value;
	}
}
