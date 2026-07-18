public class IntAndGuidSetter : SetterAdHoc
{
	public IntAndGuidSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(int value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(int), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
