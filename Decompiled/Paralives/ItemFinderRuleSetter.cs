using System;
using Setting;

public class ItemFinderRuleSetter : SetterAdHoc
{
	public ActionSetter DrawLinesOnAllItemsMatching
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DrawLinesOnAllItemsMatching", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter PrintFoundObjects
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PrintFoundObjects", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ItemFinderRuleSetter Reset()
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

	public ItemFinderSubRuleSetter ItemFinderSubRules_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemFinderSubRules", typeof(ItemFinderSubRule[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemFinderSubRules", typeof(ItemFinderSubRule), index, guid));
		return new ItemFinderSubRuleSetter
		{
			Setter = Setter
		};
	}

	public void ItemFinderSubRules_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemFinderSubRules", typeof(ItemFinderSubRule[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ItemFinderSubRules_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemFinderSubRules", typeof(ItemFinderSubRule[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCheckItemsOnPlacementSlot(bool checkItemsOnPlacementSlot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheckItemsOnPlacementSlot", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(checkItemsOnPlacementSlot);
	}

	public void SetUseGenericRequirements(bool useGenericRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseGenericRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useGenericRequirements);
	}

	public void SetCanUseRecentlyUsedItems(bool canUseRecentlyUsedItems)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanUseRecentlyUsedItems", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canUseRecentlyUsedItems);
	}

	public void SetCooldown(float cooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Cooldown", typeof(float), -1, 0uL));
		Setter.SetFieldValue(cooldown);
	}
}
