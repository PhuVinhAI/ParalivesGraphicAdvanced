public class CatalogueItemRopeSetter : SetterAdHoc
{
	public CatalogueItemRopeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetRopeItem(ulong ropeItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RopeItem", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(ropeItem);
	}

	public void SetItemLocator(ulong itemLocator)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocator", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemLocator);
	}
}
