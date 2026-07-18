public class OccupiedHoursSetter : SetterAdHoc
{
	public OccupiedHoursSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetStartTime(float startTime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartTime", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startTime);
	}

	public void SetDuration(float duration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Duration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(duration);
	}

	public void SetIsDefault(bool isDefault)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsDefault", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isDefault);
	}
}
