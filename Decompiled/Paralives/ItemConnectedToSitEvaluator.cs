public class ItemConnectedToSitEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		ItemObjectPlacementSlot itemObjectPlacementSlotOfItemPlacedOn = ItemManager.Instance.GetItemObjectPlacementSlotOfItemPlacedOn(item.InstanceID);
		if (itemObjectPlacementSlotOfItemPlacedOn == null)
		{
			return false;
		}
		if (itemObjectPlacementSlotOfItemPlacedOn.ChairSlotLinked != null)
		{
			return itemObjectPlacementSlotOfItemPlacedOn.ChairSlotLinked.ItemInSlotInstanceID > -1;
		}
		return false;
	}
}
