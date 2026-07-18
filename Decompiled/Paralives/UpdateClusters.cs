using System.Collections.Generic;

public class UpdateClusters : ParaSystemBase
{
	public override void Update()
	{
		if (BuildModeRefreshManager.IsClusterStateRefreshed)
		{
			return;
		}
		BuildModeRefreshManager.IsClusterStateRefreshed = true;
		foreach (AssetLot item in (BuildModeRefreshManager.ClustersRefreshes <= 1) ? LotManager.Instance.Lots : (HouseholdManager.Instance.HasCurrentHousehold ? HouseholdManager.Instance.CurrentPlayerHouseholdLots : new List<AssetLot>()))
		{
			if (item != null)
			{
				LotManager.Instance.RefreshClustersForLot(item);
			}
		}
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			LotManager.Instance.RefreshClustersForLot(LotManager.Instance.GetLotByGUID(TownManager.Instance.CurrentTown.TownLotGUID));
		}
		BuildModeRefreshManager.ClustersRefreshes++;
	}
}
