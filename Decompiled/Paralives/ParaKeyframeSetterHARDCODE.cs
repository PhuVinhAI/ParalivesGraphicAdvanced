public class ParaKeyframeSetterHARDCODE : SetterAdHoc
{
	public void SetTime(float time)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Time", typeof(float), -1, 0uL));
		Setter.SetFieldValue(time);
	}

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
