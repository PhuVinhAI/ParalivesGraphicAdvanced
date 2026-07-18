public class CompanyTagSetter : SetterAdHoc
{
	public CompanyTagSetter Reset()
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

	public void SetDescription(ulong description)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Description", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(description);
	}
}
