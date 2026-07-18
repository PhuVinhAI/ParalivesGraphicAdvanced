using Setting;

public class StoryCardHandSetter : SetterAdHoc
{
	public StoryCardHandSetter Reset()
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

	public StoryCardHandPackOfferingSetter Packs_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Packs", typeof(StoryCardHandPackOffering[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Packs", typeof(StoryCardHandPackOffering), index, guid));
		return new StoryCardHandPackOfferingSetter
		{
			Setter = Setter
		};
	}

	public void Packs_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Packs", typeof(StoryCardHandPackOffering[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Packs_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Packs", typeof(StoryCardHandPackOffering[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetNumberOfCardsOrPackOffered(int numberOfCardsOrPackOffered)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfCardsOrPackOffered", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfCardsOrPackOffered);
	}

	public void SetHowManyCardsOrPackCanBePicked(int howManyCardsOrPackCanBePicked)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HowManyCardsOrPackCanBePicked", typeof(int), -1, 0uL));
		Setter.SetFieldValue(howManyCardsOrPackCanBePicked);
	}

	public ContextRequirementSetter Requirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void Requirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Requirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCanSkip(bool canSkip)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanSkip", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canSkip);
	}
}
