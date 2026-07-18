using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateDirtyItemFitToRoomHeight : ParaSystemBase
{
	public override void Update()
	{
		if (ItemManager.Instance.DirtyFitToRooms.Count == 0 || BuildModeRefreshManager.ClustersRefreshes < 2 || GameLoadingManager.Instance.RunningRequestCount > 0)
		{
			return;
		}
		Player player = PlayerManager.Instance.Players[0];
		Wall wall = Settings.Get<Wall>();
		float stepHeight = wall.StepHeight;
		bool flag = false;
		foreach (ItemObjectFitToRoomHeight dirtyFitToRoom in ItemManager.Instance.DirtyFitToRooms)
		{
			ItemObjectRoot root = dirtyFitToRoom.Item.Root;
			if (root == null || root.ManuallyResized)
			{
				continue;
			}
			ZoneWallPlatformObject zoneWallPlatformObject = root.FloorPlacedOn;
			if (zoneWallPlatformObject == null)
			{
				zoneWallPlatformObject = dirtyFitToRoom.PlacedOn;
			}
			dirtyFitToRoom.PlacedOn = null;
			int num = 0;
			float num2 = float.MaxValue;
			List<ZoneWallPlatformObject> list = new List<ZoneWallPlatformObject>();
			if (zoneWallPlatformObject != null)
			{
				num = zoneWallPlatformObject.Height;
				list = zoneWallPlatformObject.WallZone.Platforms;
			}
			else
			{
				num2 = (float)wall.DefaultWallHeightSteps * stepHeight;
			}
			float num3 = (float)num * stepHeight;
			if (root.PlacedOnTerrain || (player.ItemInPlacement != null && player.ItemInPlacement.Item == root && player.ItemInPlacement.LastColliderType == ColliderType.Terrain))
			{
				num3 = root.transform.position.y;
			}
			SegmentObject segmentObject = root.SegmentSnappedTo;
			if (dirtyFitToRoom.AdjacentWallSnapLine != null)
			{
				SegmentObject segment = dirtyFitToRoom.AdjacentWallSnapLine.Segment;
				if (segment == null)
				{
					continue;
				}
				Vector3 position = segment.NodeA.Position;
				Vector3 position2 = segment.NodeB.Position;
				List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
				List<SegmentObject> list2 = new List<SegmentObject>();
				(bool, float3) isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(dirtyFitToRoom.transform.position, position, position2);
				foreach (SegmentObject item3 in segmentsInOwnLots)
				{
					if (item3.SegmentType != SegmentTypes.Wall || !item3.gameObject.activeInHierarchy)
					{
						continue;
					}
					Vector3 position3 = item3.NodeA.Position;
					position3.y = position.y;
					Vector3 position4 = item3.NodeB.Position;
					position4.y = position2.y;
					if ((position3 == position || position3 == position2 || position4 == position || position4 == position2) && MathService.AreDirectionsParralel(position3 - position4, position - position2))
					{
						position3.y = dirtyFitToRoom.transform.position.y;
						position4.y = dirtyFitToRoom.transform.position.y;
						(bool, float3) isOnSegmentAndClosestPointOnSegment2 = MathService.GetIsOnSegmentAndClosestPointOnSegment(dirtyFitToRoom.transform.position, position3, position4);
						if (Vector3.Distance(isOnSegmentAndClosestPointOnSegment.Item2, isOnSegmentAndClosestPointOnSegment2.Item2) < 0.1f)
						{
							list2.Add(item3);
						}
					}
				}
				list2.Sort((SegmentObject a, SegmentObject b) => a.Layer.CompareTo(b.Layer));
				int num4 = root.Layer;
				foreach (SegmentObject item4 in list2)
				{
					if (item4.Layer < num4)
					{
						continue;
					}
					SegmentWallObject segmentWallObject = (SegmentWallObject)item4;
					bool flag2 = true;
					foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
					{
						if (wallSection.DisabledByUser || !wallSection.gameObject.activeInHierarchy || wallSection.IsFence || (zoneWallPlatformObject != null && wallSection.EndHeight <= zoneWallPlatformObject.Height))
						{
							flag2 = false;
						}
					}
					int layer = segmentWallObject.Layer;
					if (layer == num4 + 1 || layer == num4)
					{
						num4 = layer;
						segmentObject = segmentWallObject;
					}
					else if (layer > num4 + 1)
					{
						break;
					}
					if (!flag2)
					{
						break;
					}
				}
			}
			if (segmentObject != null)
			{
				SegmentWallObject segmentWallObject2 = (SegmentWallObject)segmentObject;
				root.SegmentSnappedTo = segmentObject;
				List<SegmentWallSectionObject> wallSections = segmentWallObject2.WallSections;
				flag = true;
				wallSections.Sort((SegmentWallSectionObject a, SegmentWallSectionObject b) => a.StartHeight.CompareTo(b.StartHeight));
				num2 = (float)(WallHeightManager.Instance.GetFloorHeight(segmentWallObject2.LotPlacedOnGUID, segmentWallObject2.Cluster, segmentWallObject2.Layer) + wallSections[0].StartHeight) * stepHeight - num3;
				foreach (SegmentWallSectionObject item5 in wallSections)
				{
					if (item5.DisabledByUser || !item5.gameObject.activeInHierarchy || item5.IsFence)
					{
						break;
					}
					num2 += (float)(item5.EndHeight - item5.StartHeight) * stepHeight;
				}
			}
			if (!flag || zoneWallPlatformObject != null)
			{
				foreach (ZoneWallPlatformObject item6 in list)
				{
					if (!(item6 == root.FloorPlacedOn) && item6.gameObject.activeInHierarchy)
					{
						float num5 = (float)item6.Height * stepHeight;
						if (item6.IsCeiling)
						{
							num5 = (float)(item6.WallZone.Segments[0].Segment as SegmentWallObject).Height * stepHeight;
						}
						if (num5 > num3 && (num5 - num3 < num2 || num2 <= 0.1f))
						{
							num2 = num5 - num3;
						}
					}
				}
				if (!flag && dirtyFitToRoom.PreviousLocalMouseOffset != Vector3.zero)
				{
					player.ItemInPlacement.LocalMouseOffset = dirtyFitToRoom.PreviousLocalMouseOffset;
					if (!player.HasSnap)
					{
						player.ItemInPlacement.LocalMouseOffset = player.ItemInPlacement.OriginalMouseOffset;
					}
					dirtyFitToRoom.PreviousLocalMouseOffset = Vector3.zero;
				}
				if (num2 == float.MaxValue)
				{
					num2 = ((!(zoneWallPlatformObject != null)) ? ((float)wall.DefaultWallHeightSteps * stepHeight) : ((float)WallHeightManager.Instance.GetWallHeight(zoneWallPlatformObject.WallZone.LotPlacedOnGUID, zoneWallPlatformObject.WallZone.Cluster, zoneWallPlatformObject.WallZone.Layer) * stepHeight - num3));
				}
			}
			root.CubeTransform.Size.y = Mathf.Round(num2 / stepHeight) * stepHeight + dirtyFitToRoom.ExtraHeight;
			root.CubeTransform.Size.y = Mathf.Round(root.CubeTransform.Size.y / stepHeight) * stepHeight;
			if (root.CubeTransform.Size.y != dirtyFitToRoom.PreviousHeight)
			{
				dirtyFitToRoom.PreviousHeight = root.CubeTransform.Size.y;
				if (dirtyFitToRoom.XRatio != 0f)
				{
					root.CubeTransform.Size.x = root.CubeTransform.Size.y / wall.StepHeight * dirtyFitToRoom.XRatio;
				}
				if (dirtyFitToRoom.ZRatio != 0f)
				{
					root.CubeTransform.Size.z = root.CubeTransform.Size.y / wall.StepHeight * dirtyFitToRoom.ZRatio;
					if (flag)
					{
						SegmentWallObject segmentWallObject3 = root.SegmentSnappedTo as SegmentWallObject;
						if (segmentWallObject3 != null && segmentWallObject3.NodeA != null && segmentWallObject3.NodeB != null)
						{
							Vector3 zero = Vector3.zero;
							zero = ((!(root.DistanceFromSnappedSegmentNodeA > root.DistanceFromSnappedSegmentNodeB)) ? (segmentWallObject3.NodeB.Position + (segmentWallObject3.NodeA.Position - segmentWallObject3.NodeB.Position).normalized * root.DistanceFromSnappedSegmentNodeB) : (segmentWallObject3.NodeA.Position + (segmentWallObject3.NodeB.Position - segmentWallObject3.NodeA.Position).normalized * root.DistanceFromSnappedSegmentNodeA));
							zero.y = (float)segmentWallObject3.PlacedAtHeight * stepHeight;
							Vector3 vector = zero + root.transform.forward * (segmentWallObject3.Thickness / 2) * wall.ThicknessUnits + root.transform.forward * root.CubeTransform.Size.z / 2f;
							root.CubeTransform.LocalPosition = new Vector3(vector.x, root.PlacedOnTerrain ? vector.y : root.CubeTransform.LocalPosition.y, vector.z);
						}
						if (root.PlacedOnTerrain && player.ItemInPlacement == null)
						{
							ItemManager.Instance.ItemOnTerrainInitialize.Add(root);
						}
					}
					if (player.ItemInPlacement != null)
					{
						RaycastHit item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: true, includeFloor: true, includeWalls: true, includeObjects: true).hit;
						Vector3 vector2 = root.CubeTransform.LocalPosition - item.point;
						dirtyFitToRoom.PreviousLocalMouseOffset = player.ItemInPlacement.LocalMouseOffset;
						Vector3 localMouseOffset = Quaternion.Inverse(root.transform.rotation) * vector2;
						if (!player.HasSnap)
						{
							localMouseOffset = player.ItemInPlacement.OriginalMouseOffset;
						}
						player.ItemInPlacement.LocalMouseOffset = localMouseOffset;
					}
					if (zoneWallPlatformObject != null && root.FloorPlacedOn != null)
					{
						ItemManager.Instance.ItemOnFloorInitialize.Add(root);
					}
				}
				foreach (ItemCubeTransform child in root.GetChildren<ItemCubeTransform>())
				{
					ItemManager.Instance.DirtySizes.Add(child);
					ItemManager.Instance.DirtyCubeTransforms.Add(child);
				}
			}
			ItemManager.Instance.RefreshFloorsInLotForItemHoles(root);
		}
		ItemManager.Instance.DirtyFitToRooms.Clear();
		foreach (ItemObjectFitToRoomHeight item7 in ItemManager.Instance.DirtyFitToRoomsNextFrame)
		{
			ItemManager.Instance.DirtyFitToRooms.Add(item7);
		}
		ItemManager.Instance.DirtyFitToRoomsNextFrame.Clear();
	}
}
