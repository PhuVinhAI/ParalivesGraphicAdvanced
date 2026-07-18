using System;
using Setting;

public class SittingItemFinderRuleSetter : SetterAdHoc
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

	public SittingItemFinderRuleSetter Reset()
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

	public void SetTargetItemFinderRule(ulong targetItemFinderRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetItemFinderRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(targetItemFinderRule);
	}

	public void SetPlacementSlotRule(SittingItemFinderRulePlacementSlotRule placementSlotRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlacementSlotRule", typeof(SittingItemFinderRulePlacementSlotRule), -1, 0uL));
		Setter.SetFieldValue(placementSlotRule);
	}

	public void SetTargetItemIsOnPlacementSlot(bool targetItemIsOnPlacementSlot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetItemIsOnPlacementSlot", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targetItemIsOnPlacementSlot);
	}

	public void SetItemSlotTypeForSitting(ulong itemSlotTypeForSitting)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSlotTypeForSitting", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSlotTypeForSitting);
	}
}
