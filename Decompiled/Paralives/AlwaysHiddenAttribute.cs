using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class AlwaysHiddenAttribute : Attribute
{
	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo)
	{
		if (Attribute.IsDefined(fieldInfo, typeof(AlwaysHiddenAttribute)))
		{
			field.AlwaysHidden = true;
		}
	}
}
