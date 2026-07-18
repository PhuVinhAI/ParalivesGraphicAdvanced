using System.Collections.Generic;
using Setting;

public class UpdateZones : ParaSystemBase
{
	public override void Update()
	{
		if (BuildModeRefreshManager.IsZoneStateRefreshed || BuildModeRefreshManager.DontActuallyRefreshOwnedZones)
		{
			return;
		}
		if (BuildModeRefreshManager.ShouldWaitToRefreshZones)
		{
			BuildModeRefreshManager.ShouldWaitToRefreshZones = false;
			return;
		}
		BuildModeRefreshManager.IsZoneStateRefreshed = true;
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
		if (Settings.Get<NodeSegment>().ShowZoneCreationDebugWidgets)
		{
			WidgetManager.Instance.DestroyWidgets(0, Settings.Get<Widgets>().WidgetDebugZoneRefresh.GUID);
		}
		List<AssetLot> list = ((BuildModeRefreshManager.ClustersRefreshes < 2 || PlayerManager.Instance.Players[0].IsEditingTown) ? LotManager.Instance.Lots : (HouseholdManager.Instance.HasCurrentHousehold ? HouseholdManager.Instance.CurrentPlayerHouseholdLots : new List<AssetLot>()));
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num] != null)
			{
				ZoneManager.Instance.UpdateZonesForLot(list[num], updateForTown: false);
			}
		}
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			ZoneManager.Instance.UpdateZonesForLot(null, updateForTown: true);
		}
		BuildModeRefreshManager.ZonesToRestore.Clear();
	}
}
