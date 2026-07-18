using Setting;

public class SwatchGroupSetter : SetterAdHoc
{
	public SwatchGroupSetter Reset()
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

	public void SetColorsVisibility(ColorsVisibility colorsVisibility)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorsVisibility", typeof(ColorsVisibility), -1, 0uL));
		Setter.SetFieldValue(colorsVisibility);
	}
}
