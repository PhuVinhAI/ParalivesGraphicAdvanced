public class CharacterCreatorZoomRangeSetter : SetterAdHoc
{
	public CharacterCreatorZoomRangeSetter Reset()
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

	public void SetMinZoomLevel(float minZoomLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinZoomLevel", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minZoomLevel);
	}

	public void SetMaxZoomLevel(float maxZoomLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxZoomLevel", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maxZoomLevel);
	}
}
