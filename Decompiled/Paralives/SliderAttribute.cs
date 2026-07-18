using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class SliderAttribute : Attribute
{
	public float Min;

	public float Max;

	public SliderAttribute(float min, float max)
	{
		Min = min;
		Max = max;
	}
}
