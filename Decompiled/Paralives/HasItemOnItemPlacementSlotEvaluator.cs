using System.Collections.Generic;
using System.Linq;

public class HasItemOnItemPlacementSlotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		return item.ItemPlacementSlots.Any((KeyValuePair<ulong, ItemObjectPlacementSlot> itemPlacementSlot) => itemPlacementSlot.Value.ItemOnInstanceID != -1);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.MustBeTrue)
		{
			return "Has item on placement slot";
		}
		return "Does not have item on placement slot";
	}
}
