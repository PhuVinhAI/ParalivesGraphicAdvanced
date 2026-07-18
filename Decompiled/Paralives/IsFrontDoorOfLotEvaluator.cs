public class IsFrontDoorOfLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		ulong lotPlacedOnGUID = item.LotPlacedOnGUID;
		ItemObjectRoot itemObjectRoot = LotManager.Instance.FindLotFrontDoor(lotPlacedOnGUID);
		if (itemObjectRoot == null)
		{
			return false;
		}
		ItemObjectRoot component = itemObjectRoot.GetComponent<ItemObjectRoot>();
		if (component == null)
		{
			return false;
		}
		return component == item;
	}
}
