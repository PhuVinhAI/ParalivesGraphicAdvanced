public class LotHasAtLeastOneItemOnFireEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.CheckCurrentHouseholdLots && HouseholdManager.Instance.HasCurrentHousehold)
		{
			foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				if (currentPlayerHouseholdLot != null && currentPlayerHouseholdLot.ItemInstanceOnFire.Count > 0)
				{
					return true;
				}
			}
		}
		if (requirement.CheckContextDataLots && _assetManager.GetAsset(data.LotGUID) is AssetLot assetLot && assetLot.ItemInstanceOnFire.Count > 0)
		{
			return true;
		}
		return false;
	}
}
