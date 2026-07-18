using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class TooltipAttribute : Attribute
{
	public string Text;

	public TooltipAttribute(string text)
	{
		Text = text;
	}
}
