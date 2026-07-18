using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EndMovePlatform : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up || player.PlatformInPlacement == null)
		{
			return;
		}
		float stepHeight = Settings.Get<Wall>().StepHeight;
		ZoneWallPlatformObject platform = player.PlatformInPlacement.Platform;
		ZoneWallObject wallZone = platform.WallZone;
		int cluster = wallZone.Cluster;
		int layer = wallZone.Layer;
		List<ZoneWallPlatformObject> platforms = wallZone.Platforms;
		if (platform.transform.position.y == 0f)
		{
			platform.transform.position += new Vector3(0f, SegmentManager.PLATFORM_OFFSET, 0f);
		}
		int newHeight = Mathf.RoundToInt((platform.transform.position.y - (float)WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, cluster, layer) * stepHeight) / stepHeight);
		bool destroy = false;
		foreach (ZoneWallPlatformObject item in platforms)
		{
			if (!(item == platform) && Mathf.Abs(item.transform.position.y - platform.transform.position.y) <= SegmentManager.PLATFORM_OFFSET && item.gameObject.activeInHierarchy)
			{
				destroy = true;
			}
		}
		ZoneManager.Instance.ChangePlatformHeightOrCreateNew(player, platform, newHeight, create: false, destroy);
	}
}
