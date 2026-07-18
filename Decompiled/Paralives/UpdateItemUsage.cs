using System.Collections.Generic;
using Setting;

public class UpdateItemUsage : ParaSystemBase
{
	public override void Update()
	{
		Bills bills = Settings.Get<Bills>();
		if (!HouseholdManager.Instance.HasCurrentHousehold || !bills.EnableBills)
		{
			return;
		}
		BillManager instance = BillManager.Instance;
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		for (int i = 0; i < currentPlayerHouseholdLots.Count; i++)
		{
			AssetLot assetLot = currentPlayerHouseholdLots[i];
			if (assetLot == null)
			{
				continue;
			}
			List<MasterStateData> masterStates = assetLot.Data.MasterStates;
			for (int j = 0; j < assetLot.ItemsWithUsageLevel.Count; j++)
			{
				ItemObjectRoot itemObjectRoot = assetLot.ItemsWithUsageLevel[j];
				if (itemObjectRoot == null || !itemObjectRoot.isActiveAndEnabled)
				{
					continue;
				}
				for (int k = 0; k < itemObjectRoot.UsageLevels.Count; k++)
				{
					ulong guid = itemObjectRoot.UsageLevels[k];
					UsageLevel usageByGUID = bills.GetUsageByGUID(guid);
					BillableElement billableElementByGUID = bills.GetBillableElementByGUID(usageByGUID.BillableElement);
					if (billableElementByGUID == null)
					{
						continue;
					}
					bool flag = false;
					foreach (MasterStateData item in masterStates)
					{
						if (item.GUID == billableElementByGUID.GUID && billableElementByGUID.IsMasterState)
						{
							flag = item.HasBillOutage || item.HasCheatOutage;
						}
					}
					if (!flag && ContainsState(itemObjectRoot, billableElementByGUID.StatesForActive))
					{
						instance.AddUsageToBill(assetLot, billableElementByGUID, usageByGUID);
					}
				}
			}
		}
	}

	private bool ContainsState(ItemObjectRoot root, ulong[] statesToCheck)
	{
		if (statesToCheck == null || statesToCheck.Length == 0)
		{
			return false;
		}
		foreach (ulong key in statesToCheck)
		{
			if (root.StateValues.ContainsKey(key) && root.StateValues[key] >= 1f)
			{
				return true;
			}
		}
		return false;
	}
}
