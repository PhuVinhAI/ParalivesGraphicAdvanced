public class FloatTraitTypeSetter : SetterAdHoc
{
	public FloatTraitTypeSetter Reset()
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

	public void SetStandardDeviation(float standardDeviation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StandardDeviation", typeof(float), -1, 0uL));
		Setter.SetFieldValue(standardDeviation);
	}
}
