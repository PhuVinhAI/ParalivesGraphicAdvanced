using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class ArrayItemNameBasedOnFieldNameValueAttribute : Attribute
{
	public string TargetFieldName;

	public bool DisplayProperty;

	public ArrayItemNameBasedOnFieldNameValueAttribute(string targetFieldName, bool displayProperty = true)
	{
		TargetFieldName = targetFieldName;
		DisplayProperty = displayProperty;
	}
}
