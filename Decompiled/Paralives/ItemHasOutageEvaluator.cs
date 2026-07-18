using Setting;

public class ItemHasOutageEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		AssetLot lotOfItemWithUsage = ItemManager.Instance.GetLotOfItemWithUsage(item);
		if (lotOfItemWithUsage == null)
		{
			return false;
		}
		Bills bills = Settings.Get<Bills>();
		foreach (ulong usageLevel in item.UsageLevels)
		{
			UsageLevel usageByGUID = bills.GetUsageByGUID(usageLevel);
			foreach (MasterStateData masterState in lotOfItemWithUsage.Data.MasterStates)
			{
				if (masterState.GUID == usageByGUID.BillableElement && (masterState.HasBillOutage || masterState.HasCheatOutage))
				{
					return true;
				}
			}
		}
		return false;
	}
}
