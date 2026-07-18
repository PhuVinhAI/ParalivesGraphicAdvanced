public class DirtyZonesEvent : ParaMessageSystem<MessageDirtyZones>
{
	public override void UpdateMessage(MessageDirtyZones message)
	{
		BuildModeRefreshManager.IsZoneStateRefreshed = false;
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		BuildModeRefreshManager.IsClusterStateRefreshed = false;
		BuildModeRefreshManager.IsSnappabilityRefreshed = false;
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
		TownManager.Instance.CurrentTown.Roads.IsSaveDirty = true;
	}
}
