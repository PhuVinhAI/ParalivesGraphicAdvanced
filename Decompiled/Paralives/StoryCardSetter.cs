using Setting;
using Unity.Mathematics;

public class StoryCardSetter : SetterAdHoc
{
	public StoryCardSetter Reset()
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

	public void SetCardDescription(ulong cardDescription)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CardDescription", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(cardDescription);
	}

	public void SetCardDescriptionParameters(float4 cardDescriptionParameters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CardDescriptionParameters", typeof(float4), -1, 0uL));
		Setter.SetFieldValue(cardDescriptionParameters);
	}

	public void SetPack(ulong pack)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Pack", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(pack);
	}

	public void SetCardType(StoryCardTargetType cardType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CardType", typeof(StoryCardTargetType), -1, 0uL));
		Setter.SetFieldValue(cardType);
	}

	public void SetRarity(ulong rarity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rarity", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(rarity);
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

	public ContextRequirementSetter RelationRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void RelationRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RelationRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public OutcomeSetter Outcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void Outcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Outcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIgnoreGlobalRequirements(bool ignoreGlobalRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreGlobalRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreGlobalRequirements);
	}
}
