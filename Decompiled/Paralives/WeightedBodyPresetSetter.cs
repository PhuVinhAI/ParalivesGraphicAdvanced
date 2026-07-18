public class WeightedBodyPresetSetter : SetterAdHoc
{
	public WeightedBodyPresetSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetBodyPreset(ulong bodyPreset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodyPreset", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodyPreset);
	}

	public void SetWeight(int weight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Weight", typeof(int), -1, 0uL));
		Setter.SetFieldValue(weight);
	}
}
