using System.Collections.Generic;

public class UpdateDisabledVisiblePlatforms : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.PlatformSelected != null || player.SegmentSelected != null)
		{
			ShowAllDisabledPlatforms(player);
		}
		else
		{
			if (ZoneManager.Instance.DirtyDisabledButVisiblePlatforms.Count <= 0)
			{
				return;
			}
			foreach (ZoneWallPlatformObject dirtyDisabledButVisiblePlatform in ZoneManager.Instance.DirtyDisabledButVisiblePlatforms)
			{
				if (dirtyDisabledButVisiblePlatform != null && dirtyDisabledButVisiblePlatform.gameObject != null && dirtyDisabledButVisiblePlatform.DisabledButVisible)
				{
					dirtyDisabledButVisiblePlatform.gameObject.SetActive(value: false);
					dirtyDisabledButVisiblePlatform.DisabledButVisible = false;
				}
			}
			ZoneManager.Instance.DirtyDisabledButVisiblePlatforms.Clear();
		}
	}

	private void ShowAllDisabledPlatforms(Player player)
	{
		foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
		{
			if (zonesInOwnLot.SegmentType == SegmentTypes.Wall)
			{
				ShowDisabledPlatformsInZone(zonesInOwnLot as ZoneWallObject, player);
			}
		}
	}

	private void ShowDisabledPlatformsInZone(ZoneWallObject zone, Player player)
	{
		bool flag = false;
		List<ZoneWallPlatformObject> platforms = zone.Platforms;
		if (zone.InvisibleBecauseOfCamera || zone.InvisibleBecauseOfLayers || zone.InvisibleBecauseOfWallMode)
		{
			return;
		}
		foreach (ZoneWallPlatformObject item in platforms)
		{
			bool flag2 = !item.gameObject.activeInHierarchy && item.DisabledByUser;
			if (!item.IsCeiling || zone.Layer + 1 == player.GetLotLayer(zone.LotPlacedOnGUID))
			{
				if (flag2)
				{
					flag = true;
					item.DisabledButVisible = true;
					item.gameObject.SetActive(value: true);
					ZoneManager.Instance.DirtyDisabledButVisiblePlatforms.Add(item);
				}
				if (!item.TopRenderer.MeshCollider.enabled)
				{
					item.TopRenderer.MeshCollider.enabled = true;
					item.UndersideRenderer.MeshCollider.enabled = true;
				}
				if (flag)
				{
					ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(item);
				}
			}
		}
	}
}
