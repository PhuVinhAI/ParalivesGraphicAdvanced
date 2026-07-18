public class StringAndGuidSetter : SetterAdHoc
{
	public StringAndGuidSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(string value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(string), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
