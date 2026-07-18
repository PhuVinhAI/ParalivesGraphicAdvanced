using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class VisibilityBasedOnEnumFieldAttribute : VisibilityAttribute
{
	public string TargetEnumFieldName;

	public bool IsBitFlagEnum;

	public bool Not;

	public int[] EnumValues;

	public VisibilityBasedOnEnumFieldAttribute(string targetEnumFieldName, int[] enumValues, bool isBitFlagEnum = false, bool not = false)
	{
		TargetEnumFieldName = targetEnumFieldName;
		EnumValues = enumValues;
		Not = not;
	}

	public VisibilityBasedOnEnumFieldAttribute(string targetEnumFieldName, int enumValue, bool isBitFlagEnum = false, bool not = false)
	{
		TargetEnumFieldName = targetEnumFieldName;
		EnumValues = new int[1] { enumValue };
		Not = not;
	}

	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo, Dictionary<string, UIField> fields)
	{
		if (!Attribute.IsDefined(fieldInfo, typeof(VisibilityBasedOnEnumFieldAttribute)))
		{
			return;
		}
		VisibilityBasedOnEnumFieldAttribute visibilityBasedOnEnumFieldAttribute = (VisibilityBasedOnEnumFieldAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(VisibilityBasedOnEnumFieldAttribute));
		bool flag = true;
		if (fields.ContainsKey(visibilityBasedOnEnumFieldAttribute.TargetEnumFieldName))
		{
			UIField uIField = fields[visibilityBasedOnEnumFieldAttribute.TargetEnumFieldName];
			if (uIField is UIFieldEnum)
			{
				field.HideBasedOnThisEnumField = uIField;
				field.CanHideBasedOnEnumField = true;
				field.CanHideBasedOnEnumFieldIsBitFlag = (uIField as UIFieldEnum).IsBitFlag;
				field.CanHideBasedOnEnumFieldValues = visibilityBasedOnEnumFieldAttribute.EnumValues;
				field.CanHideBasedOnEnumFieldValuesNot = visibilityBasedOnEnumFieldAttribute.Not;
				flag = false;
			}
		}
		if (flag)
		{
			Debug.LogError("VisibilityBasedOnEnumFieldAttribute cannot work because there is no enum field named " + visibilityBasedOnEnumFieldAttribute.TargetEnumFieldName + " declared in the same class before the field " + fieldInfo.Name + ".");
		}
	}
}
