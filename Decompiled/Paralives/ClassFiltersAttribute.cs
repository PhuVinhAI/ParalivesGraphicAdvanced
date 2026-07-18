using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class ClassFiltersAttribute : Attribute
{
	public InspectorFilterTypes[] FilterTypes;

	public ClassFiltersAttribute(InspectorFilterTypes[] filterTypes)
	{
		FilterTypes = filterTypes;
	}
}
