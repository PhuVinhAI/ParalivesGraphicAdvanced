using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class ItemObjectInspectorAttribute : Attribute
{
	public bool ChildOnly;

	public Type SpecificType;

	public ItemObjectInspectorAttribute(bool childOnly, Type specificType = null)
	{
		if (specificType == null)
		{
			specificType = typeof(ItemObject);
		}
		SpecificType = specificType;
		ChildOnly = childOnly;
	}
}
