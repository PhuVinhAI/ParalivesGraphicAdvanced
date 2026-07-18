using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class RotateLotEvent : ParaMessageSystem<MessageRotateLot>
{
	public override void UpdateMessage(MessageRotateLot message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		if (player.ItemSelected == null || !player.ItemSelected.IsLotMovementItem)
		{
			return;
		}
		ItemManager instance = ItemManager.Instance;
		SegmentManager instance2 = SegmentManager.Instance;
		ZoneManager instance3 = ZoneManager.Instance;
		Vector3 position = player.ItemSelected.transform.position;
		Quaternion rotation = player.ItemSelected.transform.rotation;
		Quaternion quaternion2 = rotation * Quaternion.Inverse(player.MoveLotData.StartRotation);
		foreach (ObjectToMove lotInMovement in player.LotInMovementList)
		{
			Transform transform = lotInMovement.Transform;
			Vector3 vector = MathService.RotatePointAroundPivot(lotInMovement.Offset, float3.zero, rotation * Quaternion.Inverse(player.MoveLotData.StartRotation));
			transform.position = position + vector;
			transform.rotation = lotInMovement.RotationDifference * rotation;
			if (lotInMovement.Item != null)
			{
				ItemObjectRoot item = lotInMovement.Item;
				ItemCubeTransform cubeTransform = item.CubeTransform;
				cubeTransform.LocalPosition = transform.position;
				cubeTransform.LocalRotation = transform.eulerAngles;
				instance.DirtyCubeTransforms.AddUnique(cubeTransform);
				foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
				{
					instance.DirtyItemOnItem.AddUnique(itemsOnThi);
				}
				foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
				{
					instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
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
			if (lotInMovement.Node != null)
			{
				transform.rotation = Quaternion.identity;
			}
			if (lotInMovement.Segment != null)
			{
				SegmentObject segment = lotInMovement.Segment;
				segment.SegmentPoints[0] = segment.NodeA.Position;
				segment.SegmentPoints[segment.SegmentPoints.Count - 1] = segment.NodeB.Position;
				segment.CurveControlPoint = quaternion2 * segment.CurveControlPoint;
				transform.rotation = Quaternion.identity;
				int height = (segment.PlacedAtHeight = lotInMovement.StartPlacedHeight);
				WallHeightManager.Instance.SetPlacedOnHeight(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer, height);
				instance2.DirtyPoints.AddUnique(segment);
				instance2.DirtyMeshes.AddUnique(segment);
				instance2.DirtyVerticalSections.AddUnique(segment);
				instance2.DirtyMaterials.AddUnique(segment);
			}
			if (!(lotInMovement.Zone != null))
			{
				continue;
			}
			ZoneObject zone = lotInMovement.Zone;
			List<NodeObject> list = new List<NodeObject>();
			foreach (ZoneSegment segment2 in zone.Segments)
			{
				list.AddUnique(segment2.FirstNode);
			}
			zone.AveragePosition = instance3.GetAveragePosition(list);
			transform.rotation = Quaternion.identity;
			instance3.DirtyPlatformsMustDirtyLot = true;
			ZoneWallObject zoneWallObject = (ZoneWallObject)lotInMovement.Zone;
			foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
			{
				platform.FloorOrientation = (platform.FloorOrientation - quaternion2.eulerAngles.y + 360f) % 360f;
				platform.Height += Mathf.RoundToInt(transform.position.y / Settings.Get<Wall>().StepHeight);
				instance3.DirtyPlatformMeshes.AddUnique(platform);
			}
			instance3.DirtyWallZones.Add(zoneWallObject);
		}
		UndoRedoManager.Instance.AddAction(new MoveLotAction
		{
			MoveLotItem = player.MoveLotData.MoveLotItem,
			StartPosition = player.MoveLotData.StartPosition,
			EndPosition = position,
			StartRotation = player.MoveLotData.StartRotation,
			EndRotation = rotation,
			LotInMovement = new List<ObjectToMove>(player.LotInMovementList),
			ActionID = message.ActionID
		}, player.PlayerIndex);
		if (player.InitialMoveLotData != null)
		{
			if (player.InitialMoveLotData.FirstID == -1)
			{
				player.InitialMoveLotData.FirstID = message.ActionID;
			}
			player.InitialMoveLotData.LastID = message.ActionID;
		}
		TerrainManager.Instance.UpdateLotTerrain(player.LotInMovement);
		player.MoveLotData = null;
		player.LotInMovementList.Clear();
	}
}
