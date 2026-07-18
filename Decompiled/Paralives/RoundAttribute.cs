using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class RoundAttribute : Attribute
{
	public int RoundDecimal;

	public RoundAttribute(int roundDecimal)
	{
		RoundDecimal = roundDecimal;
	}
}
