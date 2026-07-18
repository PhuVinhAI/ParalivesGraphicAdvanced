public class ItemIsOnLotOfHouseholdEvaluator : ContextEvaluator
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
		return HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Contains(item.LotPlacedOnGUID);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Item is on lot of household";
	}
}
