using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class ComposedDisplayNameAttribute : Attribute
{
	public string DisplayNameOtherFieldName;

	public ComposedDisplayNameAttribute(string displayNameOtherFieldName = "")
	{
		DisplayNameOtherFieldName = displayNameOtherFieldName;
	}
}
