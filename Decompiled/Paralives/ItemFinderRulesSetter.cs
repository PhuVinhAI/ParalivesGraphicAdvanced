using System.Collections.Generic;
using Setting;

public class ItemFinderRulesSetter : SetterBase
{
	public ItemFinderRulesSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<ItemFinderRules>();
		Type = typeof(ItemFinderRules);
	}

	public ItemFinderRuleSetter Rules_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Rules", typeof(ItemFinderRule[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Rules", typeof(ItemFinderRule), index, guid));
		return new ItemFinderRuleSetter
		{
			Setter = this
		};
	}

	public void Rules_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Rules", typeof(ItemFinderRule[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Rules_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Rules", typeof(ItemFinderRule[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public SittingItemFinderRuleSetter SittingRules_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SittingRules", typeof(SittingItemFinderRule[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("SittingRules", typeof(SittingItemFinderRule), index, guid));
		return new SittingItemFinderRuleSetter
		{
			Setter = this
		};
	}

	public void SittingRules_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SittingRules", typeof(SittingItemFinderRule[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void SittingRules_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SittingRules", typeof(SittingItemFinderRule[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ContextRequirementSetter GenericRequirements_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenericRequirements", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenericRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void GenericRequirements_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenericRequirements", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void GenericRequirements_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GenericRequirements", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ItemFinderRulesSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
