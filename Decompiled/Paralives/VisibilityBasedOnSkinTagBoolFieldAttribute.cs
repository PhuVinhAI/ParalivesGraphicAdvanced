using System;
using System.Collections.Generic;
using System.Reflection;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class VisibilityBasedOnSkinTagBoolFieldAttribute : VisibilityAttribute
{
	public string TargetSkinTagBoolFieldName;

	public string SkinTagFieldName;

	public VisibilityBasedOnSkinTagBoolFieldAttribute(string targetBoolFieldName, string skinTagFieldName)
	{
		TargetSkinTagBoolFieldName = targetBoolFieldName;
		SkinTagFieldName = skinTagFieldName;
	}

	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo, Dictionary<string, UIField> fields)
	{
		if (Attribute.IsDefined(fieldInfo, typeof(VisibilityBasedOnSkinTagBoolFieldAttribute)))
		{
			VisibilityBasedOnSkinTagBoolFieldAttribute visibilityBasedOnSkinTagBoolFieldAttribute = (VisibilityBasedOnSkinTagBoolFieldAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(VisibilityBasedOnSkinTagBoolFieldAttribute));
			field.HideBasedOnThisSkinTagField = fields[visibilityBasedOnSkinTagBoolFieldAttribute.SkinTagFieldName];
			field.HideBasedOnSkinTagBoolField = visibilityBasedOnSkinTagBoolFieldAttribute.TargetSkinTagBoolFieldName;
			field.CanHideBasedOnSkinTagBoolField = true;
		}
	}
}
