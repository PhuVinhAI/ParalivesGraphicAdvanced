public class PremadeOutfitReferenceSetter : SetterAdHoc
{
	public PremadeOutfitReferenceSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetOutfitAsset(ulong outfitAsset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitAsset", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(outfitAsset);
	}

	public void SetOutfitType(ulong outfitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(outfitType);
	}

	public void SetLifeStage(ulong lifeStage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LifeStage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lifeStage);
	}

	public void SetGender(ulong gender)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Gender", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gender);
	}
}
