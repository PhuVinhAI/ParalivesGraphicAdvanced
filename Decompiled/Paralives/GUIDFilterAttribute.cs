using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = true)]
public class GUIDFilterAttribute : Attribute
{
	public InspectorFilterTypes FilterType;

	public string TargetFieldName;

	public GUIDFilterAttribute(InspectorFilterTypes filterType, string targetFieldName)
	{
		FilterType = filterType;
		TargetFieldName = targetFieldName;
	}
}
