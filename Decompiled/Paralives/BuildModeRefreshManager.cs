using System.Collections.Generic;

public class BuildModeRefreshManager
{
	public static bool IsZoneStateRefreshed;

	public static bool IsFloorLayerVisibilityRefreshed;

	public static bool ShouldSetLoadingFalse;

	public static bool IsClusterStateRefreshed;

	public static bool IsSnappabilityRefreshed;

	public static bool IsWallVisibilityModeRefreshed;

	public static bool ShouldWaitToRefreshZones;

	public static int ClustersRefreshes;

	public static bool ShouldRefreshAllZonesForHouseholdChange;

	public static List<DeleteZoneAction> ZonesToRestore = new List<DeleteZoneAction>();

	public static int LoadingImpostorSteps;

	public static bool DontActuallyRefreshOwnedZones;

	public static void Reset()
	{
		LoadingImpostorSteps = 0;
		IsZoneStateRefreshed = false;
		IsFloorLayerVisibilityRefreshed = false;
		IsClusterStateRefreshed = false;
		IsSnappabilityRefreshed = false;
		IsWallVisibilityModeRefreshed = false;
		ShouldWaitToRefreshZones = false;
		ShouldSetLoadingFalse = false;
		ClustersRefreshes = 0;
		ShouldRefreshAllZonesForHouseholdChange = false;
		ZonesToRestore.Clear();
	}
}
