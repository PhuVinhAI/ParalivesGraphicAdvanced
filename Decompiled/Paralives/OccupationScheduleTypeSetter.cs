using Setting;

public class OccupationScheduleTypeSetter : SetterAdHoc
{
	public OccupationScheduleTypeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public ScheduleDaysOfWeekSetter PossibleOccupiedDays_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedDays", typeof(EnumAndGuid<ScheduleDaysOfWeek>[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedDays", typeof(EnumAndGuid<ScheduleDaysOfWeek>), index, guid));
		return new ScheduleDaysOfWeekSetter
		{
			Setter = Setter
		};
	}

	public void PossibleOccupiedDays_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedDays", typeof(EnumAndGuid<ScheduleDaysOfWeek>[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void PossibleOccupiedDays_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedDays", typeof(EnumAndGuid<ScheduleDaysOfWeek>[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public OccupiedHoursSetter PossibleOccupiedHours_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedHours", typeof(OccupiedHours[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedHours", typeof(OccupiedHours), index, guid));
		return new OccupiedHoursSetter
		{
			Setter = Setter
		};
	}

	public void PossibleOccupiedHours_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedHours", typeof(OccupiedHours[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void PossibleOccupiedHours_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PossibleOccupiedHours", typeof(OccupiedHours[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
