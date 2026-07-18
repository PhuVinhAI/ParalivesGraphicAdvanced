using Setting;

public class NewspaperLocalizationPropertySetter : SetterAdHoc
{
	public NewspaperLocalizationPropertySetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(NewspaperLocalizationProperty value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(NewspaperLocalizationProperty), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
