using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class MinutesAttribute : Attribute
{
	public bool ShowDays;

	public MinutesAttribute(bool showDays)
	{
		ShowDays = showDays;
	}
}
