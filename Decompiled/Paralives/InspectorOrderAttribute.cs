using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class InspectorOrderAttribute : Attribute
{
	public int Order;

	public InspectorOrderAttribute(int order)
	{
		Order = order;
	}
}
