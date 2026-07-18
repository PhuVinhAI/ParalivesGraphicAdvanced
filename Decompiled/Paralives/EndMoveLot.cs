using System.Collections.Generic;
using UnityEngine;

public class EndMoveLot : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInPlacement != null || !player.IsMovingLot)
		{
			return;
		}
		SegmentManager instance = SegmentManager.Instance;
		ItemManager instance2 = ItemManager.Instance;
		ZoneManager instance3 = ZoneManager.Instance;
		foreach (ObjectToMove lotInMovement in player.LotInMovementList)
		{
			Transform transform = lotInMovement.Transform;
			if (lotInMovement.Item != null)
			{
				ItemObjectRoot item = lotInMovement.Item;
				ItemCubeTransform cubeTransform = item.CubeTransform;
				cubeTransform.LocalPosition = transform.position;
				cubeTransform.LocalRotation = transform.eulerAngles;
				instance2.DirtyCubeTransforms.Add(cubeTransform);
				float num = Mathf.Abs(transform.localPosition.y - TerrainManager.Instance.GetHeightAtWorldPosition(transform.localPosition));
				bool flag = item.FloorPlacedOn == null && item.WallSectionPlacedOn == null && item.ItemPlacedOn == null && (item.ItemOffset == null || item.ItemOffset.Offset == Vector3.zero);
				lotInMovement.Item.PlacedOnTerrain = (double)num < 0.1 && flag;
				if (item.FloorPlacedOn != null)
				{
					instance2.ItemOnFloorInitialize.AddUnique(item);
				}
				if (item.WallSectionPlacedOn != null)
				{
					instance2.ItemOnWallInitialize.AddUnique(item);
				}
			}
			if (lotInMovement.Node != null)
			{
				transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
				transform.rotation = Quaternion.identity;
			}
			if (lotInMovement.Segment != null)
			{
				SegmentObject segment = lotInMovement.Segment;
				segment.CurveControlPoint = transform.rotation * segment.CurveControlPoint;
				transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
				transform.rotation = Quaternion.identity;
				instance.DirtyPoints.AddUnique(segment);
				instance.DirtyMeshes.AddUnique(segment);
				instance.DirtyVerticalSections.AddUnique(segment);
				instance.DirtyMaterials.AddUnique(segment);
			}
			if (!(lotInMovement.Zone != null))
			{
				continue;
			}
			ZoneWallObject zoneWallObject = (ZoneWallObject)lotInMovement.Zone;
			foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
			{
				platform.FloorOrientation = (platform.FloorOrientation - transform.eulerAngles.y + 360f) % 360f;
				instance3.DirtyPlatformsMustDirtyLot = true;
				instance3.DirtyPlatformMeshes.AddUnique(platform);
			}
			instance3.DirtyWallZones.Add(zoneWallObject);
			transform.rotation = Quaternion.identity;
		}
		int num2 = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		UndoRedoManager.Instance.AddAction(new MoveLotAction
		{
			MoveLotItem = player.MoveLotData.MoveLotItem,
			StartPosition = player.MoveLotData.StartPosition,
			EndPosition = player.MoveLotData.EndPosition,
			StartRotation = player.MoveLotData.StartRotation,
			EndRotation = player.MoveLotData.EndRotation,
			LotInMovement = new List<ObjectToMove>(player.LotInMovementList),
			ActionID = num2
		}, player.PlayerIndex);
		if (player.InitialMoveLotData != null)
		{
			if (player.InitialMoveLotData.FirstID == -1)
			{
				player.InitialMoveLotData.FirstID = num2;
			}
			player.InitialMoveLotData.LastID = num2;
		}
		player.MoveLotData = null;
		player.IsMovingLot = false;
		player.LotInMovementList.Clear();
	}
}
