using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateDirtyPlatformMeshes : ParaSystemBase
{
	public override void Update()
	{
		float stepHeight = Settings.Get<Wall>().StepHeight;
		bool flag = false;
		List<ulong> currentPlayerHouseholdLotGUIDs = HouseholdManager.Instance.CurrentPlayerHouseholdLotGUIDs;
		foreach (ZoneWallPlatformObject dirtyPlatformMesh in ZoneManager.Instance.DirtyPlatformMeshes)
		{
			if (dirtyPlatformMesh.TopRenderer == null || dirtyPlatformMesh.UndersideRenderer == null || dirtyPlatformMesh.TopRenderer.MeshFilter == null || dirtyPlatformMesh.TopRenderer.MeshCollider == null)
			{
				continue;
			}
			ZoneWallObject wallZone = dirtyPlatformMesh.WallZone;
			List<ZoneSegment> segments = wallZone.Segments;
			int cluster = wallZone.Cluster;
			int num = wallZone.Layer;
			if (dirtyPlatformMesh.IsCeiling)
			{
				num++;
			}
			float num2 = (float)(WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, cluster, num) + dirtyPlatformMesh.Height) * stepHeight + SegmentManager.PLATFORM_OFFSET;
			var (list, list2) = GetPointsAndHoles(dirtyPlatformMesh, segments, num2);
			if (dirtyPlatformMesh.PreviousPoints == list && dirtyPlatformMesh.PreviousHoles == list2)
			{
				continue;
			}
			dirtyPlatformMesh.PreviousPoints = list;
			dirtyPlatformMesh.PreviousHoles = list2;
			Mesh mesh = PolygonMeshCreationService.CreateFloorMesh(list, list2);
			Mesh mesh2 = PolygonMeshCreationService.CreateFloorMesh(list, new List<List<Vector2>>());
			flag = true;
			dirtyPlatformMesh.TopRenderer.MeshWithHoles = mesh;
			dirtyPlatformMesh.TopRenderer.MeshWithoutHoles = mesh2;
			dirtyPlatformMesh.TopRenderer.MeshFilter.mesh = mesh;
			dirtyPlatformMesh.TopRenderer.MeshCollider.sharedMesh = mesh;
			if (dirtyPlatformMesh.NavMeshCollider != null)
			{
				dirtyPlatformMesh.NavMeshCollider.sharedMesh = mesh;
			}
			Vector3 position = wallZone.Position;
			position.y = num2;
			if (wallZone.IsSpecialLot)
			{
				position.y += wallZone.Position.y;
			}
			if (dirtyPlatformMesh.IsCeiling)
			{
				position.y -= 0.0008f;
			}
			dirtyPlatformMesh.transform.position = position;
			ZoneManager.Instance.DirtyPlatformMaterials.Add(dirtyPlatformMesh);
			foreach (ItemObjectRoot itemsOnThi in dirtyPlatformMesh.ItemsOnThis)
			{
				if (itemsOnThi.gameObject.activeInHierarchy)
				{
					ItemManager.Instance.DirtyItemOnFloor.AddUnique(itemsOnThi);
				}
			}
			Mesh mesh3 = PolygonMeshCreationService.CreateFlippedMesh(mesh);
			Mesh meshWithoutHoles = PolygonMeshCreationService.CreateFlippedMesh(mesh2);
			dirtyPlatformMesh.UndersideRenderer.MeshWithHoles = mesh3;
			dirtyPlatformMesh.UndersideRenderer.MeshWithoutHoles = meshWithoutHoles;
			dirtyPlatformMesh.UndersideRenderer.MeshFilter.mesh = mesh3;
			dirtyPlatformMesh.UndersideRenderer.MeshCollider.sharedMesh = mesh3;
			if (!dirtyPlatformMesh.IsCeiling)
			{
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(wallZone);
			}
			if (ZoneManager.Instance.DirtyPlatformsMustDirtyLot && currentPlayerHouseholdLotGUIDs.Contains(wallZone.LotPlacedOnGUID))
			{
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(wallZone.LotPlacedOnGUID);
			}
			Rect boundingRectOfPointsXZ = MathExtensions.GetBoundingRectOfPointsXZ(wallZone.Segments.Select((ZoneSegment x) => x.Segment.NodeA.Position).ToArray());
			TerrainFootprintManager.Instance.DirtyWorldRects.AddUnique(boundingRectOfPointsXZ);
		}
		if (BuildModeRefreshManager.LoadingImpostorSteps == 0)
		{
			ZoneManager.Instance.DirtyPlatformMeshes.Clear();
		}
		else
		{
			BuildModeRefreshManager.LoadingImpostorSteps--;
		}
		ZoneManager.Instance.DirtyPlatformsMustDirtyLot = false;
		if (flag)
		{
			Physics.SyncTransforms();
		}
	}

	private (List<Vector2>, List<List<Vector2>>) GetPointsAndHoles(ZoneWallPlatformObject platform, List<ZoneSegment> zoneSegments, float platformHeight)
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		List<Vector2> list = new List<Vector2>();
		List<Vector3> list2 = new List<Vector3>();
		List<List<Vector2>> list3 = new List<List<Vector2>>();
		if (zoneSegments == null || zoneSegments.Count == 0 || zoneSegments[0].FirstNode == null || zoneSegments[0].FirstNode.transform == null)
		{
			return (list, list3);
		}
		Vector3 position = zoneSegments[0].FirstNode.Position;
		int count = zoneSegments.Count;
		for (int i = 0; i < count; i++)
		{
			ZoneSegment zoneSegment = zoneSegments[i];
			List<Vector3> segmentPoints = zoneSegment.Segment.SegmentPoints;
			int count2 = segmentPoints.Count;
			for (int j = 0; j < count2; j++)
			{
				Vector3 vector = segmentPoints[j];
				if (vector.x < num)
				{
					num = vector.x;
				}
				if (vector.x > num3)
				{
					num3 = vector.x;
				}
				if (vector.z < num2)
				{
					num2 = vector.z;
				}
				if (vector.z > num4)
				{
					num4 = vector.z;
				}
			}
			if (zoneSegment.FromAToB)
			{
				for (int k = 0; k < count2 - 1; k++)
				{
					list.Add(new Vector2(segmentPoints[k].x - position.x, segmentPoints[k].z - position.z));
					list2.Add(segmentPoints[k]);
				}
				continue;
			}
			for (int num5 = count2 - 1; num5 > 0; num5--)
			{
				list.Add(new Vector2(segmentPoints[num5].x - position.x, segmentPoints[num5].z - position.z));
				list2.Add(segmentPoints[num5]);
			}
		}
		ZoneWallObject wallZone = platform.WallZone;
		List<ZoneObject> lotZones = ZoneManager.Instance.GetLotZones(wallZone.LotPlacedOnGUID);
		List<ItemObjectRoot> list4 = new List<ItemObjectRoot>();
		List<ItemObjectRoot> lotItems = ItemManager.Instance.GetLotItems(wallZone.LotPlacedOnGUID);
		int count3 = lotItems.Count;
		for (int l = 0; l < count3; l++)
		{
			ItemObjectRoot itemObjectRoot = lotItems[l];
			if (!itemObjectRoot.IsWallItem && itemObjectRoot.Hole != null && itemObjectRoot.Hole.FloorHole && itemObjectRoot.gameObject.activeInHierarchy)
			{
				list4.Add(itemObjectRoot);
			}
		}
		int count4 = list4.Count;
		for (int m = 0; m < count4; m++)
		{
			ItemObjectRoot itemObjectRoot2 = list4[m];
			ItemHole hole = itemObjectRoot2.Hole;
			ItemCubeTransform cubeTransform = hole.Item.Root.CubeTransform;
			List<Vector2> list5 = new List<Vector2>();
			Vector3 position2 = cubeTransform.transform.position;
			if (itemObjectRoot2.FloorPlacedOn != null)
			{
				position2.y = itemObjectRoot2.FloorPlacedOn.transform.position.y;
			}
			position2.y += 0.1f;
			Vector3 zero = Vector3.zero;
			if (hole.UsesMeshBounds)
			{
				ItemMeshReference component = hole.GetComponent<ItemMeshReference>();
				zero = component.MeshFilter.mesh.bounds.extents;
				zero.y += component.MeshFilter.mesh.bounds.center.y + ((AssetMesh)AssetManager.Instance.GetAsset(component.AssetMesh)).HoleYPadding;
			}
			else
			{
				zero = new Vector3(cubeTransform.FinalSize.x / 2f, cubeTransform.FinalSize.y, cubeTransform.FinalSize.z / 2f);
			}
			Vector2 vector2 = Vector2.zero;
			Vector2 vector3 = Vector2.zero;
			if (hole.UsesPadding)
			{
				vector2 = hole.PaddingMin;
				vector3 = hole.PaddingMax;
			}
			list5.Add(new Vector2(position2.x - zero.x - vector2.x, position2.z - zero.z - vector2.y));
			list5.Add(new Vector2(position2.x - zero.x - vector2.x, position2.z + zero.z + vector3.y));
			list5.Add(new Vector2(position2.x + zero.x + vector3.x, position2.z + zero.z + vector3.y));
			list5.Add(new Vector2(position2.x + zero.x + vector3.x, position2.z - zero.z - vector2.y));
			for (int n = 0; n < 4; n++)
			{
				float3 float5 = MathService.RotatePointAroundPivot(new float3(list5[n].x, position2.y, list5[n].y), position2, itemObjectRoot2.transform.localRotation);
				list5[n] = new Vector2(float5.x, float5.z);
			}
			bool flag = position2.x >= num && position2.x <= num3 && position2.z >= num2 && position2.z <= num4;
			if (!flag)
			{
				foreach (Vector2 item in list5)
				{
					if (item.x >= num && item.x <= num3 && item.y >= num2 && item.y <= num4)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag && platformHeight > position2.y && platformHeight < position2.y + zero.y)
			{
				List<Vector2> list6 = new List<Vector2>();
				for (int num6 = 0; num6 < list5.Count; num6++)
				{
					Vector2 vector4 = list5[num6];
					float x = Mathf.Clamp(vector4.x, num, num3) - wallZone.Segments[0].FirstNode.Position.x;
					float y = Mathf.Clamp(vector4.y, num2, num4) - wallZone.Segments[0].FirstNode.Position.z;
					list6.Add(new Vector2(x, y));
				}
				list3.Add(list6);
			}
		}
		int count5 = lotZones.Count;
		for (int num7 = 0; num7 < count5; num7++)
		{
			ZoneObject zoneObject = lotZones[num7];
			if (zoneObject.InstanceID == wallZone.InstanceID || zoneObject.Cluster != wallZone.Cluster || zoneObject.Layer != wallZone.Layer)
			{
				continue;
			}
			List<Vector2> list7 = new List<Vector2>();
			if (zoneObject.Segments[0].FirstNode == null || zoneObject.Segments[0].FirstNode.transform == null)
			{
				continue;
			}
			Vector3 position3 = zoneObject.Segments[0].FirstNode.Position;
			Vector2 vector5 = new Vector2(position3.x, position3.z) - new Vector2(position.x, position.z);
			bool flag2 = false;
			int count6 = zoneObject.Segments.Count;
			for (int num8 = 0; num8 < count6; num8++)
			{
				Vector3 position4 = zoneObject.Segments[num8].FirstNode.Position;
				if (position4.x > num && position4.x < num3 && position4.z > num2 && position4.z < num4)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				continue;
			}
			for (int num9 = 0; num9 < count6; num9++)
			{
				ZoneSegment zoneSegment2 = zoneObject.Segments[num9];
				List<Vector3> segmentPoints2 = zoneSegment2.Segment.SegmentPoints;
				int count7 = segmentPoints2.Count;
				if (zoneSegment2.FromAToB)
				{
					for (int num10 = 0; num10 < count7 - 1; num10++)
					{
						list7.Add(new Vector2(segmentPoints2[num10].x - position3.x, segmentPoints2[num10].z - position3.z) + vector5);
					}
					continue;
				}
				for (int num11 = count7 - 1; num11 > 0; num11--)
				{
					list7.Add(new Vector2(segmentPoints2[num11].x - position3.x, segmentPoints2[num11].z - position3.z) + vector5);
				}
			}
			if (list7.Count >= 3)
			{
				list3.Add(list7);
			}
		}
		return (list, list3);
	}
}
