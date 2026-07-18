using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class InspectorComponentHeaderAttribute : Attribute
{
	public bool ShowHeader = true;

	public string HelpPageLink = "";

	public InspectorComponentHeaderAttribute(bool showHeader = true, string helpPageLink = "")
	{
		ShowHeader = showHeader;
		HelpPageLink = helpPageLink;
	}
}
