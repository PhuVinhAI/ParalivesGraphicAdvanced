public class ItemVariantSetter : SetterAdHoc
{
	public ItemVariantSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetItemVariantGUID(ulong itemVariantGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemVariantGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemVariantGUID);
	}

	public void SetUseSurfaceThumbnailTexture(bool useSurfaceThumbnailTexture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseSurfaceThumbnailTexture", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useSurfaceThumbnailTexture);
	}

	public void SetVariantSurface(ulong variantSurface)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VariantSurface", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(variantSurface);
	}
}
