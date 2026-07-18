using Setting;

public class CreditSetter : SetterAdHoc
{
	public CreditSetter Reset()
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

	public void SetType(CreditType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(CreditType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetTextFile(ulong textFile)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextFile", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(textFile);
	}

	public void SetNumberOfLinesPerUIItem(int numberOfLinesPerUIItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfLinesPerUIItem", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfLinesPerUIItem);
	}

	public void SetNames(string names)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Names", typeof(string), -1, 0uL));
		Setter.SetFieldValue(names);
	}
}
