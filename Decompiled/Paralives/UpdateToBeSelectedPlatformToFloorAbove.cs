public class UpdateToBeSelectedPlatformToFloorAbove : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.PlatformToBeSelected == null)
		{
			return;
		}
		ZoneWallPlatformObject platformAbove = player.PlatformToBeSelected;
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(platformAbove.WallZone.LotPlacedOnGUID))
		{
			if (lotZone.Cluster == platformAbove.WallZone.Cluster && lotZone.Layer == platformAbove.WallZone.Layer + 1 && lotZone.AveragePosition.ToVector2_XZ() == platformAbove.WallZone.AveragePosition.ToVector2_XZ())
			{
				ZoneWallObject zone = (ZoneWallObject)lotZone;
				if (IsSamePlatform(zone, platformAbove, out platformAbove))
				{
					break;
				}
			}
		}
		player.PlatformSelected = platformAbove;
		ZoneManager.Instance.DirtyPlatformMaterials.Add(platformAbove);
		player.PlatformToBeSelected = null;
	}

	private bool IsSamePlatform(ZoneWallObject zone, ZoneWallPlatformObject platformToBeSelected, out ZoneWallPlatformObject platformAbove)
	{
		foreach (ZoneWallPlatformObject platform in zone.Platforms)
		{
			if (platformToBeSelected.Height == platform.Height && !platform.IsCeiling)
			{
				platformAbove = platform;
				return true;
			}
		}
		platformAbove = null;
		return false;
	}
}
