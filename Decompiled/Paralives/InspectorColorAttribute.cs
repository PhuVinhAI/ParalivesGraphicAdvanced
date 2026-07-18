using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class InspectorColorAttribute : Attribute
{
	public string HEXColor;

	public InspectorColorAttribute(string hexColor)
	{
		HEXColor = hexColor;
	}
}
