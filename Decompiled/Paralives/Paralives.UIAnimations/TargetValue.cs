using System;
using System.Reflection;
using UnityEngine;

namespace Paralives.UIAnimations;

[Serializable]
public class TargetValue
{
	public string EditorDisplayName;

	public Component Component;

	public bool IsProperty;

	public string FieldName;

	public string PropertyName;

	public Type GetTargetValueType()
	{
		if (IsProperty && !string.IsNullOrEmpty(PropertyName))
		{
			PropertyInfo property = Component.GetType().GetProperty(PropertyName);
			if (property != null)
			{
				return property.PropertyType;
			}
		}
		else if (!IsProperty && !string.IsNullOrEmpty(FieldName))
		{
			FieldInfo field = Component.GetType().GetField(FieldName);
			if (field != null)
			{
				return field.FieldType;
			}
		}
		return null;
	}

	public object GetValue()
	{
		if (IsProperty && !string.IsNullOrEmpty(PropertyName))
		{
			PropertyInfo property = Component.GetType().GetProperty(PropertyName);
			if (property != null)
			{
				return property.GetValue(Component);
			}
		}
		else if (!IsProperty && !string.IsNullOrEmpty(FieldName))
		{
			FieldInfo field = Component.GetType().GetField(FieldName);
			if (field != null)
			{
				return field.GetValue(Component);
			}
		}
		return null;
	}

	public void SetValue(object value)
	{
		if (IsProperty && !string.IsNullOrEmpty(PropertyName))
		{
			PropertyInfo property = Component.GetType().GetProperty(PropertyName);
			if (property != null)
			{
				property.SetValue(Component, value);
			}
		}
		else if (!IsProperty && !string.IsNullOrEmpty(FieldName))
		{
			FieldInfo field = Component.GetType().GetField(FieldName);
			if (field != null)
			{
				field.SetValue(Component, value);
			}
		}
	}
}
