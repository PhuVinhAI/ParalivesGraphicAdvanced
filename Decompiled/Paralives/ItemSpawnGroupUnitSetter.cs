public class ItemSpawnGroupUnitSetter : SetterAdHoc
{
	public ItemSpawnGroupUnitSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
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

	public void SetPoissonDiscSamplingRadius(float poissonDiscSamplingRadius)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PoissonDiscSamplingRadius", typeof(float), -1, 0uL));
		Setter.SetFieldValue(poissonDiscSamplingRadius);
	}
}
