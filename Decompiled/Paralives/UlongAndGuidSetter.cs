public class UlongAndGuidSetter : SetterAdHoc
{
	public UlongAndGuidSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(ulong value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
