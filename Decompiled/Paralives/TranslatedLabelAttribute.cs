using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class TranslatedLabelAttribute : Attribute
{
	public string Prefix;

	public TranslatedLabelAttribute(string prefix = null)
	{
		Prefix = prefix;
	}
}
