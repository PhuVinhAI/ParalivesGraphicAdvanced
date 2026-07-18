public class IsFrontDoorOfCurrentHouseholdLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			return false;
		}
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		ulong lotPlacedOnGUID = item.LotPlacedOnGUID;
		if (!currentHousehold.Data.OwnedLots.Contains(lotPlacedOnGUID))
		{
			return false;
		}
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
