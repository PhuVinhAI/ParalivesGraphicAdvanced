using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class VisibilityBasedOnUndefinedUlongFieldAttribute : VisibilityAttribute
{
	public string TargetUlongFieldName;

	public bool VisibleIfTargetFieldValueIsZero;

	public VisibilityBasedOnUndefinedUlongFieldAttribute(string targetUlongFieldName, bool visibleIfTargetFieldValueIsZero = false)
	{
		TargetUlongFieldName = targetUlongFieldName;
		VisibleIfTargetFieldValueIsZero = visibleIfTargetFieldValueIsZero;
	}

	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo, Dictionary<string, UIField> fields)
	{
		if (Attribute.IsDefined(fieldInfo, typeof(VisibilityBasedOnUndefinedUlongFieldAttribute)))
		{
			VisibilityBasedOnUndefinedUlongFieldAttribute visibilityBasedOnUndefinedUlongFieldAttribute = (VisibilityBasedOnUndefinedUlongFieldAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(VisibilityBasedOnUndefinedUlongFieldAttribute));
			if (fields.ContainsKey(visibilityBasedOnUndefinedUlongFieldAttribute.TargetUlongFieldName))
			{
				field.HideBasedOnThisUndefinedUlongField = fields[visibilityBasedOnUndefinedUlongFieldAttribute.TargetUlongFieldName];
				field.CanHideBasedOnUndefiniedUlongField = true;
				field.CanHideBasedOnUndefiniedUlongFieldIfZero = visibilityBasedOnUndefinedUlongFieldAttribute.VisibleIfTargetFieldValueIsZero;
				return;
			}
			Debug.LogError("VisibilityBasedOnUndefinedUlongFieldAttribute cannot work because there is no ulong field named " + visibilityBasedOnUndefinedUlongFieldAttribute.TargetUlongFieldName + " declared in the same class before the field " + fieldInfo.Name + ".");
		}
	}
}
