using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class DangerousAttribute : Attribute
{
	public bool DangerousIfTrue;

	public float DangerousIfNotValue;

	public DangerousAttribute(bool dangerousIfTrue = true, float dangerousIfNotValue = 0f)
	{
		DangerousIfTrue = dangerousIfTrue;
		DangerousIfNotValue = dangerousIfNotValue;
	}
}
