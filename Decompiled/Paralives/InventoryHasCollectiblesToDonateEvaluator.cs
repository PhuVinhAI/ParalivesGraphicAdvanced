using Setting;

public class InventoryHasCollectiblesToDonateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (HouseholdManager.Instance.CurrentHousehold == null || HouseholdManager.Instance.CurrentHousehold.Data.Inventory == null)
		{
			return false;
		}
		Settings.Get<Collectibles>();
		foreach (AssetLotDataItem item in HouseholdManager.Instance.CurrentHousehold.Data.Inventory)
		{
			_ = item;
		}
		return false;
	}
}
