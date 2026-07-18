public class StoryCardHandPackOfferingSetter : SetterAdHoc
{
	public StoryCardHandPackOfferingSetter Reset()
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

	public void SetPack(ulong pack)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Pack", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(pack);
	}

	public void SetWeightToOfferPack(int weightToOfferPack)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightToOfferPack", typeof(int), -1, 0uL));
		Setter.SetFieldValue(weightToOfferPack);
	}

	public void SetMaxPackInstanceCountInOneHand(int maxPackInstanceCountInOneHand)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxPackInstanceCountInOneHand", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxPackInstanceCountInOneHand);
	}

	public void SetWeightToOfferDirectlyACardInsideThePack(int weightToOfferDirectlyACardInsideThePack)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightToOfferDirectlyACardInsideThePack", typeof(int), -1, 0uL));
		Setter.SetFieldValue(weightToOfferDirectlyACardInsideThePack);
	}

	public void SetMaxCardCountFromThatPackInOneHand(int maxCardCountFromThatPackInOneHand)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxCardCountFromThatPackInOneHand", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxCardCountFromThatPackInOneHand);
	}

	public ContextRequirementSetter SpecificRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void SpecificRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SpecificRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
