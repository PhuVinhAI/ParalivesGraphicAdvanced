using Setting;

public class OccupationDomainSetter : SetterAdHoc
{
	public OccupationDomainSetter Reset()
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

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public UsefulExpertiseSetter UsefulClassesForApplication_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulClassesForApplication", typeof(UsefulExpertise[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulClassesForApplication", typeof(UsefulExpertise), index, guid));
		return new UsefulExpertiseSetter
		{
			Setter = Setter
		};
	}

	public void UsefulClassesForApplication_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulClassesForApplication", typeof(UsefulExpertise[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void UsefulClassesForApplication_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulClassesForApplication", typeof(UsefulExpertise[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
