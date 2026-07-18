using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CancelMoveLotEvent : ParaMessageSystem<MessageCancelMoveLot>
{
	public override void UpdateMessage(MessageCancelMoveLot message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		Quaternion rotation = itemSelected.transform.rotation;
		MoveLotData initialMoveLotData = player.InitialMoveLotData;
		ulong lotPlacedOnGUID = itemSelected.LotPlacedOnGUID;
		ItemManager instance = ItemManager.Instance;
		instance.DestroyItem(itemSelected);
		ulong lotInMovement = player.LotInMovement;
		player.LotInMovement = 0uL;
		player.FirstSegmentForGrid = null;
		if (initialMoveLotData == null)
		{
			UI.Get<UISelected>(player.PlayerIndex).Hide();
			return;
		}
		NodeManager instance2 = NodeManager.Instance;
		SegmentManager instance3 = SegmentManager.Instance;
		ZoneManager instance4 = ZoneManager.Instance;
		Wall wall = Settings.Get<Wall>();
		Vector3 initialPosition = initialMoveLotData.InitialPosition;
		Quaternion initialRotation = initialMoveLotData.InitialRotation;
		Quaternion quaternion2 = Quaternion.Inverse(rotation) * initialRotation;
		foreach (ObjectToMove item3 in initialMoveLotData.LotInMovement)
		{
			Transform transform = item3.Transform;
			if (initialMoveLotData.IsPremade)
			{
				if (item3.Node != null)
				{
					instance2.AllNodes.Remove(item3.Node);
					instance2.RemoveNodeFromLot(item3.Node);
					Object.Destroy(item3.Node.gameObject);
				}
				if (item3.Segment != null)
				{
					instance3.AllSegments.Remove(item3.Segment);
					instance3.RemoveSegmentFromLot(item3.Segment);
					WallHeightManager.Instance.RemoveWallHeight(item3.Segment.LotPlacedOnGUID, item3.Segment.Cluster, item3.Segment.Layer);
					Object.Destroy(item3.Segment.gameObject);
				}
				if (item3.Zone != null)
				{
					instance4.AllZones.Remove(item3.Zone);
					instance4.GlobalZones.Remove(item3.Zone);
					instance4.RemoveZoneFromLot(item3.Zone);
					Object.Destroy(item3.Zone.gameObject);
				}
				if (item3.Item != null)
				{
					ItemObjectRoot item = item3.Item;
					instance.RemoveItem(item);
					ItemLocatorManager.Instance.TryRemovingItem(item);
					ItemSlotManager.Instance.TryRemoveItemFromSlotList(item);
					if (instance.ItemOnFloorInitialize.Contains(item))
					{
						instance.ItemOnFloorInitialize.Remove(item);
					}
					if (instance.ItemOnFloorInitializeNextFrame.Contains(item))
					{
						instance.ItemOnFloorInitializeNextFrame.Remove(item);
					}
					if (instance.ItemOnWallInitialize.Contains(item))
					{
						instance.ItemOnWallInitialize.Remove(item);
					}
					Object.Destroy(item.gameObject);
				}
				continue;
			}
			Vector3 vector = MathService.RotatePointAroundPivot(item3.Offset, Vector3.zero, initialRotation * Quaternion.Inverse(initialRotation));
			transform.position = initialPosition + vector;
			transform.rotation = item3.RotationDifference * initialRotation;
			if (item3.Item != null)
			{
				ItemObjectRoot item2 = item3.Item;
				ItemCubeTransform cubeTransform = item2.CubeTransform;
				cubeTransform.LocalPosition = transform.position;
				cubeTransform.LocalRotation = transform.eulerAngles;
				instance.DirtyCubeTransforms.AddUnique(cubeTransform);
				float num = Mathf.Abs(transform.localPosition.y - TerrainManager.Instance.GetHeightAtWorldPosition(transform.localPosition));
				bool flag = item2.FloorPlacedOn == null && item2.WallSectionPlacedOn == null && item2.ItemPlacedOn == null && (item2.ItemOffset == null || item2.ItemOffset.Offset == Vector3.zero);
				item3.Item.PlacedOnTerrain = (double)num < 0.1 && flag;
				foreach (ItemObjectRoot itemsOnThi in item2.ItemsOnThis)
				{
					instance.DirtyItemOnItem.AddUnique(itemsOnThi);
				}
				foreach (ItemObjectRoot itemsAttachedToThi in item2.ItemsAttachedToThis)
				{
					instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
				}
				if (item2.FloorPlacedOn != null)
				{
					instance.ItemOnFloorInitializeNextFrame.AddUnique(item2);
				}
				if (item2.WallSectionPlacedOn != null)
				{
					instance.ItemOnWallInitialize.AddUnique(item2);
				}
			}
			if (item3.Node != null)
			{
				transform.rotation = Quaternion.identity;
			}
			if (item3.Segment != null)
			{
				SegmentObject segment = item3.Segment;
				segment.SegmentPoints[0] = segment.NodeA.Position;
				segment.SegmentPoints[segment.SegmentPoints.Count - 1] = segment.NodeB.Position;
				segment.CurveControlPoint = quaternion2 * segment.CurveControlPoint;
				transform.rotation = Quaternion.identity;
				int height = (segment.PlacedAtHeight = item3.StartPlacedHeight);
				WallHeightManager.Instance.SetPlacedOnHeight(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer, height);
				instance3.DirtyPoints.AddUnique(segment);
				instance3.DirtyMeshes.AddUnique(segment);
				instance3.DirtyVerticalSections.AddUnique(segment);
				instance3.DirtyMaterials.AddUnique(segment);
			}
			if (!(item3.Zone != null))
			{
				continue;
			}
			ZoneObject zone = item3.Zone;
			List<NodeObject> list = new List<NodeObject>();
			foreach (ZoneSegment segment2 in zone.Segments)
			{
				list.AddUnique(segment2.FirstNode);
			}
			zone.AveragePosition = instance4.GetAveragePosition(list);
			transform.rotation = Quaternion.identity;
			instance4.DirtyPlatformsMustDirtyLot = true;
			ZoneWallObject zoneWallObject = (ZoneWallObject)item3.Zone;
			foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
			{
				platform.FloorOrientation = (platform.FloorOrientation - quaternion2.eulerAngles.y + 360f) % 360f;
				platform.Height += Mathf.RoundToInt(transform.position.y / wall.StepHeight);
				instance4.DirtyPlatformMeshes.AddUnique(platform);
			}
			instance4.DirtyWallZones.Add(zoneWallObject);
		}
		if (initialMoveLotData.IsPremade)
		{
			Settings.Get<Audio>().BuildMode.AudioDeleteItem.Play();
			AssetLot obj = (AssetLot)AssetManager.Instance.GetAsset(lotInMovement);
			obj.LotItems.Clear();
			obj.ItemsWithUsageLevel.Clear();
			obj.ItemsByTag.Clear();
			obj.ItemInstanceOnFire.Clear();
			obj.ItemPlacementSlots.Clear();
			obj.ItemChairSlots.Clear();
			instance4.RemoveLotZone(lotInMovement);
			instance3.RemoveLotSegment(lotInMovement);
			instance2.RemoveLotNode(lotInMovement);
			HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Remove(lotInMovement);
		}
		TerrainManager.Instance.UpdateLotTerrain(lotPlacedOnGUID);
		UndoRedoManager.Instance.CleanupActionsBetweenIDs(message.PlayerIndex, initialMoveLotData.FirstID, initialMoveLotData.LastID + 1);
		player.InitialMoveLotData = null;
		player.LotInMovementList.Clear();
		UI.Get<UISelected>(player.PlayerIndex).Hide();
	}
}
