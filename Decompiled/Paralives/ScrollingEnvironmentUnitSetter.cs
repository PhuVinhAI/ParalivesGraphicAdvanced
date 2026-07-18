public class ScrollingEnvironmentUnitSetter : SetterAdHoc
{
	public ScrollingEnvironmentUnitSetter Reset()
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

	public void SetCatalogueItem(ulong catalogueItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItem", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItem);
	}

	public void SetRandomSpawnWeight(int randomSpawnWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomSpawnWeight", typeof(int), -1, 0uL));
		Setter.SetFieldValue(randomSpawnWeight);
	}
}
