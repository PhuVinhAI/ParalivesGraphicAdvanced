using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class VisibilityBasedOnBoolFieldAttribute : VisibilityAttribute
{
	public string TargetBoolFieldName;

	public bool VisibleIfTargetBoolFieldValueIsTrue;

	public VisibilityBasedOnBoolFieldAttribute(string targetBoolFieldName, bool visibleIfTargetBoolFieldValueIsTrue = true)
	{
		TargetBoolFieldName = targetBoolFieldName;
		VisibleIfTargetBoolFieldValueIsTrue = visibleIfTargetBoolFieldValueIsTrue;
	}

	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo, Dictionary<string, UIField> fields)
	{
		if (Attribute.IsDefined(fieldInfo, typeof(VisibilityBasedOnBoolFieldAttribute)))
		{
			VisibilityBasedOnBoolFieldAttribute visibilityBasedOnBoolFieldAttribute = (VisibilityBasedOnBoolFieldAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(VisibilityBasedOnBoolFieldAttribute));
			if (fields.ContainsKey(visibilityBasedOnBoolFieldAttribute.TargetBoolFieldName))
			{
				field.HideBasedOnThisBoolField = fields[visibilityBasedOnBoolFieldAttribute.TargetBoolFieldName];
				field.CanHideBasedOnBoolField = true;
				field.CanHideBasedOnBoolFieldIfTrue = visibilityBasedOnBoolFieldAttribute.VisibleIfTargetBoolFieldValueIsTrue;
				return;
			}
			Debug.LogError("VisibilityBasedOnBoolFieldAttribute cannot work because there is no bool field named " + visibilityBasedOnBoolFieldAttribute.TargetBoolFieldName + " declared in the same class before the field " + fieldInfo.Name + ".");
		}
	}
}
