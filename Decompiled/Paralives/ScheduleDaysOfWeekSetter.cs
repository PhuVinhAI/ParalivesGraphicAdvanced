using Setting;

public class ScheduleDaysOfWeekSetter : SetterAdHoc
{
	public ScheduleDaysOfWeekSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(ScheduleDaysOfWeek value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(ScheduleDaysOfWeek), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
