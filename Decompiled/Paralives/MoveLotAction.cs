using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class MoveLotAction : UndoRedoAction
{
	public ItemObjectRoot MoveLotItem;

	public Vector3 StartPosition;

	public Vector3 EndPosition;

	public Quaternion StartRotation;

	public Quaternion EndRotation;

	public List<ObjectToMove> LotInMovement;

	public override void Undo()
	{
		SetTransform(StartPosition, StartRotation, EndRotation, undo: true);
	}

	public override void Redo()
	{
		SetTransform(EndPosition, EndRotation, StartRotation, undo: false);
	}

	private void SetTransform(Vector3 movement, Quaternion rotation, Quaternion otherRotation, bool undo)
	{
		ItemManager instance = ItemManager.Instance;
		SegmentManager instance2 = SegmentManager.Instance;
		ZoneManager instance3 = ZoneManager.Instance;
		instance3.DirtyPlatformsMustDirtyLot = true;
		if (MoveLotItem != null)
		{
			MoveLotItem.CubeTransform.LocalPosition = movement;
			MoveLotItem.transform.rotation = rotation;
			instance.DirtyCubeTransforms.AddUnique(MoveLotItem.CubeTransform);
		}
		Quaternion quaternion2 = Quaternion.Inverse(otherRotation) * rotation;
		foreach (ObjectToMove item2 in LotInMovement)
		{
			if (item2 == null || item2.Transform == null)
			{
				continue;
			}
			Transform transform = item2.Transform;
			Vector3 vector = MathService.RotatePointAroundPivot(item2.Offset, float3.zero, rotation * Quaternion.Inverse(StartRotation));
			transform.position = movement + vector;
			transform.rotation = item2.RotationDifference * rotation;
			if (item2.Item != null)
			{
				ItemObjectRoot item = item2.Item;
				ItemCubeTransform cubeTransform = item.CubeTransform;
				cubeTransform.LocalPosition = transform.position;
				cubeTransform.LocalRotation = transform.eulerAngles;
				instance.DirtyCubeTransforms.AddUnique(cubeTransform);
				float num = Mathf.Abs(transform.localPosition.y - TerrainManager.Instance.GetHeightAtWorldPosition(transform.localPosition));
				bool flag = item.FloorPlacedOn == null && item.WallSectionPlacedOn == null && item.ItemPlacedOn == null && (item.ItemOffset == null || item.ItemOffset.Offset == Vector3.zero);
				item.PlacedOnTerrain = (double)num < 0.1 && flag;
				foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
				{
					ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
				}
				foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
				{
					ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
				}
				if (item.FloorPlacedOn != null)
				{
					instance.ItemOnFloorInitialize.AddUnique(item);
				}
				if (item.WallSectionPlacedOn != null)
				{
					instance.ItemOnWallInitialize.AddUnique(item);
				}
			}
			if (item2.Node != null)
			{
				transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
				transform.rotation = Quaternion.identity;
			}
			if (item2.Segment != null)
			{
				transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
				SegmentObject segment = item2.Segment;
				segment.SegmentPoints[0] = segment.NodeA.Position;
				segment.SegmentPoints[segment.SegmentPoints.Count - 1] = segment.NodeB.Position;
				segment.CurveControlPoint = quaternion2 * segment.CurveControlPoint;
				transform.rotation = Quaternion.identity;
				int height = (segment.PlacedAtHeight = (undo ? item2.StartPlacedHeight : item2.EndPlacedHeight));
				WallHeightManager.Instance.SetPlacedOnHeight(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer, height);
				instance2.DirtyPoints.AddUnique(segment);
				instance2.DirtyMeshes.AddUnique(segment);
				instance2.DirtyVerticalSections.AddUnique(segment);
				instance2.DirtyMaterials.AddUnique(segment);
			}
			if (!(item2.Zone != null))
			{
				continue;
			}
			ZoneObject zone = item2.Zone;
			List<NodeObject> list = new List<NodeObject>();
			foreach (ZoneSegment segment2 in zone.Segments)
			{
				list.AddUnique(segment2.FirstNode);
			}
			zone.AveragePosition = ZoneManager.Instance.GetAveragePosition(list);
			transform.rotation = Quaternion.identity;
			ZoneWallObject zoneWallObject = (ZoneWallObject)item2.Zone;
			foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
			{
				platform.FloorOrientation = (platform.FloorOrientation - quaternion2.eulerAngles.y + 360f) % 360f;
				instance3.DirtyPlatformMeshes.AddUnique(platform);
			}
			instance3.DirtyWallZones.Add(zoneWallObject);
		}
	}
}
