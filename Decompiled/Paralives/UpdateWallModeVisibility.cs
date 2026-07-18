using System.Collections.Generic;
using UnityEngine;

public class UpdateWallModeVisibility : ParaSystemBase
{
	public override void Update()
	{
		if (BuildModeRefreshManager.IsWallVisibilityModeRefreshed || !SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return;
		}
		BuildModeRefreshManager.IsWallVisibilityModeRefreshed = true;
		Player player = PlayerManager.Instance.Players[0];
		List<ItemObjectRoot> itemsInOwnLots = ItemManager.Instance.GetItemsInOwnLots();
		List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
		List<ZoneObject> zonesInOwnLots = ZoneManager.Instance.GetZonesInOwnLots();
		foreach (ulong visitedLot in SavedGameManager.Instance.VisitedLots)
		{
			itemsInOwnLots.AddRange(ItemManager.Instance.GetLotItems(visitedLot));
			segmentsInOwnLots.AddRange(SegmentManager.Instance.GetLotSegments(visitedLot));
			zonesInOwnLots.AddRange(ZoneManager.Instance.GetLotZones(visitedLot));
		}
		foreach (ItemObjectRoot item in itemsInOwnLots)
		{
			int lotLayer = player.GetLotLayer(item.LotPlacedOnGUID);
			bool flag = false;
			if (item.InvisibleBecauseOfWallMode)
			{
				item.InvisibleBecauseOfWallMode = false;
				flag = true;
			}
			if (PlayerManager.WallVisibility != WallVisibilityState.Camera && item.InvisibleBecauseOfCamera)
			{
				item.InvisibleBecauseOfCamera = false;
				flag = true;
			}
			bool flag2 = (item.IsWallItem && !item.AlwaysVisibleOnWalls) || item.RenderAsWall;
			if (PlayerManager.WallVisibility == WallVisibilityState.Outline && flag2 && item.Layer == lotLayer)
			{
				item.InvisibleBecauseOfWallMode = true;
				flag = true;
			}
			if (PlayerManager.WallVisibility == WallVisibilityState.Camera && flag2 && item.Layer == lotLayer)
			{
				item.InvisibleBecauseOfWallMode = false;
				flag = true;
			}
			if (flag)
			{
				ItemManager.Instance.DirtyVisibilities.AddUnique(item);
			}
		}
		foreach (SegmentObject item2 in segmentsInOwnLots)
		{
			int lotLayer2 = player.GetLotLayer(item2.LotPlacedOnGUID);
			bool flag3 = false;
			if (item2.InvisibleBecauseOfWallMode)
			{
				item2.InvisibleBecauseOfWallMode = false;
				flag3 = true;
			}
			if (PlayerManager.WallVisibility != WallVisibilityState.Camera && item2.InvisibleBecauseOfCamera)
			{
				item2.InvisibleBecauseOfCamera = false;
				flag3 = true;
			}
			if (PlayerManager.WallVisibility == WallVisibilityState.Outline && item2.Layer == lotLayer2)
			{
				item2.InvisibleBecauseOfWallMode = true;
				flag3 = true;
			}
			if (PlayerManager.WallVisibility == WallVisibilityState.Camera && item2.Layer == lotLayer2)
			{
				NodeObject nodeA = item2.NodeA;
				NodeObject nodeB = item2.NodeB;
				Vector3 position = nodeA.Position;
				Vector3 position2 = nodeB.Position;
				bool flag4 = false;
				bool flag5 = false;
				foreach (ZoneObject globalZone in ZoneManager.Instance.GlobalZones)
				{
					if (globalZone.Layer != lotLayer2)
					{
						continue;
					}
					Vector3[] array = new Vector3[globalZone.Segments.Count];
					for (int i = 0; i < globalZone.Segments.Count; i++)
					{
						ZoneSegment zoneSegment = globalZone.Segments[i];
						if ((zoneSegment.Segment.NodeA == nodeA && zoneSegment.Segment.NodeB == nodeB) || (zoneSegment.Segment.NodeA == nodeB && zoneSegment.Segment.NodeB == nodeA))
						{
							flag4 = true;
						}
						array[i] = zoneSegment.FirstNode.Position;
					}
					if (IsSegmentInGlobalZone(array, position, position2))
					{
						flag5 = true;
					}
				}
				if (flag4 || !flag5)
				{
					item2.InvisibleBecauseOfWallMode = false;
				}
				else
				{
					item2.InvisibleBecauseOfWallMode = true;
				}
				flag3 = true;
			}
			if (flag3)
			{
				SegmentManager.Instance.DirtyVisibilities.AddUnique(item2);
			}
		}
		bool undersideInvisibleBecauseOfCameraWallMode = false;
		if (PlayerManager.WallVisibility == WallVisibilityState.Outline || PlayerManager.WallVisibility == WallVisibilityState.Camera)
		{
			undersideInvisibleBecauseOfCameraWallMode = true;
		}
		foreach (ZoneObject item3 in zonesInOwnLots)
		{
			int lotLayer3 = player.GetLotLayer(item3.LotPlacedOnGUID);
			if (item3.SegmentType == SegmentTypes.Wall && item3.Layer == lotLayer3)
			{
				(item3 as ZoneWallObject).UndersideInvisibleBecauseOfCameraWallMode = undersideInvisibleBecauseOfCameraWallMode;
				ZoneManager.Instance.DirtyVisibilities.AddUnique(item3);
			}
		}
	}

	private bool IsSegmentInGlobalZone(Vector3[] points, Vector3 pointA, Vector3 pointB)
	{
		var (flag, flag2) = IsPointInPolygon(points, pointA);
		var (flag3, flag4) = IsPointInPolygon(points, pointB);
		if ((flag2 && flag3) || (flag4 && flag) || (flag2 && flag4) || (flag && flag3))
		{
			return true;
		}
		return false;
	}

	private (bool, bool) IsPointInPolygon(Vector3[] polygon, Vector3 testPoint)
	{
		bool flag = false;
		bool flag2 = false;
		int num = polygon.Length - 1;
		for (int i = 0; i < polygon.Length; i++)
		{
			if (testPoint.x == polygon[i].x && testPoint.z == polygon[i].z)
			{
				flag2 = true;
			}
			if (((polygon[i].z < testPoint.z && polygon[num].z >= testPoint.z) || (polygon[num].z < testPoint.z && polygon[i].z >= testPoint.z)) && polygon[i].x + (testPoint.z - polygon[i].z) / (polygon[num].z - polygon[i].z) * (polygon[num].x - polygon[i].x) < testPoint.x)
			{
				flag = !flag;
			}
			num = i;
		}
		if (flag2)
		{
			flag = false;
		}
		return (flag, flag2);
	}
}
