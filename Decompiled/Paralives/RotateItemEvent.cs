using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class RotateItemEvent : ParaMessageSystem<MessageRotateItem>
{
	public override void UpdateMessage(MessageRotateItem message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemToRotate = GetItemToRotate(player);
		if (itemToRotate == null || (itemToRotate.IsWallItem && !itemToRotate.CenterToWallThickness))
		{
			return;
		}
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		bool num = itemToRotate.IsWallItem && itemToRotate.CenterToWallThickness;
		float num2 = (message.DoBigRotation ? snappingAndAlignment.BigItemRotation : snappingAndAlignment.SmallItemRotation);
		ZoneWallPlatformObject floor = null;
		if (player.ItemInPlacement != null && player.ItemInPlacement.Item == itemToRotate && player.ItemInPlacement.LastColliderType == ColliderType.Floor)
		{
			floor = player.ItemInPlacement.LastCollidedObject.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
		}
		else if (itemToRotate.FloorPlacedOn != null)
		{
			floor = itemToRotate.FloorPlacedOn;
		}
		if (player.ItemSelected == itemToRotate && itemToRotate.IsLotMovementItem)
		{
			Vector3 position = player.ItemSelected.transform.position;
			Quaternion rotation = itemToRotate.transform.rotation;
			if (player.LotInMovementList.Count == 0)
			{
				LotManager.Instance.SetLotInMovementList(player, player.LotInMovement, position, rotation);
			}
			player.MoveLotData = new MoveLotActionData
			{
				MoveLotItem = player.ItemSelected,
				StartPosition = position,
				StartRotation = rotation
			};
			AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(player.LotInMovement);
			if (player.InitialMoveLotData == null)
			{
				player.InitialMoveLotData = new MoveLotData
				{
					LotInMovement = new List<ObjectToMove>(player.LotInMovementList),
					InitialPosition = position,
					InitialRotation = rotation,
					IsPremade = assetLot.IsPremadeLot
				};
			}
		}
		bool flag = player.ItemInPlacement != null && player.ItemInPlacement.IsNewItem;
		int actionID = 0;
		if (!flag)
		{
			actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		}
		quaternion quaternion4;
		if (num)
		{
			itemToRotate.LockWallNormalOfItemInWall = true;
			Quaternion quaternion2 = new Quaternion(itemToRotate.transform.rotation.x, itemToRotate.transform.rotation.y, itemToRotate.transform.rotation.z, itemToRotate.transform.rotation.w);
			itemToRotate.transform.forward *= -1f;
			Quaternion quaternion3 = Quaternion.LookRotation(itemToRotate.transform.forward, new Vector3(0f, 1f, 0f));
			itemToRotate.transform.rotation = quaternion3;
			quaternion4 = quaternion3 * quaternion2;
			float3 float5 = new float3(itemToRotate.transform.position.x, itemToRotate.transform.position.y, itemToRotate.transform.position.z);
			float3 float6 = MathService.RotatePointAroundPivot(itemToRotate.transform.position, itemToRotate.transform.position + itemToRotate.transform.forward * itemToRotate.WallOffset.z, new float3(0f, 180f, 0f));
			itemToRotate.CubeTransform.LocalPosition = float6;
			ItemManager.Instance.DirtyCubeTransforms.Add(itemToRotate.CubeTransform);
			if (!flag)
			{
				UndoRedoManager.Instance.AddAction(new MoveItemAction
				{
					ActionID = actionID,
					Movement = float6 - float5,
					Item = itemToRotate
				}, player.PlayerIndex);
			}
		}
		else
		{
			float y = itemToRotate.transform.eulerAngles.y;
			float num3 = AlignItemToClosestZoneWallRotation(itemToRotate, floor, num2);
			quaternion4 = quaternion.RotateY(math.radians(y - itemToRotate.transform.eulerAngles.y));
			if (num3 < snappingAndAlignment.AlignmentDifferenceTreshold)
			{
				quaternion4 = quaternion.RotateY(math.radians(message.RotateLeft ? (0f - num2) : num2));
				itemToRotate.transform.rotation = itemToRotate.transform.rotation * quaternion4;
				player.LastItemRotation = itemToRotate.transform.rotation;
			}
		}
		if (player.ItemInPlacement != null && itemToRotate == player.ItemInPlacement.Item)
		{
			RaycastHit item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: true, includeFloor: true, includeWalls: true, includeObjects: true).hit;
			Vector3 vector = itemToRotate.CubeTransform.LocalPosition - item.point;
			Vector3 localMouseOffset = Quaternion.Inverse(itemToRotate.transform.rotation) * vector;
			player.ItemInPlacement.LocalMouseOffset = localMouseOffset;
		}
		foreach (ItemObjectRoot itemsOnThi in itemToRotate.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in itemToRotate.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
		}
		if (player.ItemSelected == itemToRotate && itemToRotate.IsLotMovementItem)
		{
			SystemManager.Instance.RegisterMessage(new MessageRotateLot
			{
				ActionID = actionID,
				PlayerIndex = player.PlayerIndex
			});
		}
		if (!flag)
		{
			UndoRedoManager.Instance.AddAction(new RotateItemAction
			{
				ActionID = actionID,
				Item = itemToRotate,
				RotationDifference = quaternion4
			}, player.PlayerIndex);
		}
	}

	private float AlignItemToClosestZoneWallRotation(ItemObjectRoot item, ZoneWallPlatformObject floor, float currentRotation)
	{
		SegmentObject closestSegment = GetClosestSegment(floor, item);
		if (closestSegment == null)
		{
			return 0f;
		}
		Vector2 p = new Vector2(closestSegment.NodeA.Position.x, closestSegment.NodeA.Position.z);
		Vector2 p2 = new Vector2(closestSegment.NodeB.Position.x, closestSegment.NodeB.Position.z);
		float angleBetweenTwoVectors = MathService.GetAngleBetweenTwoVectors(p, p2, Vector2.zero, new Vector2(1f, 0f));
		float num = Mathf.Abs(angleBetweenTwoVectors - item.transform.eulerAngles.y);
		float num2 = -360f;
		float num3 = 0f;
		float num4 = float.PositiveInfinity;
		if (num % currentRotation > 0.1f && Mathf.Abs(num % currentRotation - currentRotation) > 0.1f)
		{
			for (; num2 < 360f; num2 += currentRotation)
			{
				float num5 = Mathf.Abs(angleBetweenTwoVectors + num2 - item.transform.eulerAngles.y);
				if (num5 < num4)
				{
					num3 = num2;
					num4 = num5;
				}
			}
			float y = item.transform.eulerAngles.y;
			item.transform.eulerAngles = new Vector3(0f, angleBetweenTwoVectors + num3, 0f);
			return Mathf.Abs(y - item.transform.eulerAngles.y);
		}
		return 0f;
	}

	private SegmentObject GetClosestSegment(ZoneWallPlatformObject floor, ItemObjectRoot item)
	{
		float num = float.PositiveInfinity;
		SegmentObject result = null;
		if (floor != null)
		{
			foreach (ZoneSegment segment2 in floor.WallZone.Segments)
			{
				SegmentObject segment = segment2.Segment;
				if (segment.gameObject.activeInHierarchy && !segment.IsCurved)
				{
					Vector3 vector = (segment2.FromAToB ? segment.NodeA.Position : segment.NodeB.Position);
					Vector3 vector2 = (segment2.FromAToB ? segment.NodeB.Position : segment.NodeA.Position);
					float num2 = Vector3.Distance(item.CubeTransform.LocalPosition, MathService.GetIsOnSegmentAndClosestPointOnSegment(item.CubeTransform.LocalPosition, vector, vector2).closestPointOnSegment) - item.CubeTransform.FinalSize.z * 0.5f;
					if (num2 < num)
					{
						num = num2;
						result = segment;
					}
				}
			}
		}
		else
		{
			List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(item.LotPlacedOnGUID);
			float terrainItemsRotationDistance = Settings.Get<SnappingAndAlignment>().TerrainItemsRotationDistance;
			Transform transform = item.transform;
			foreach (SegmentObject item2 in lotSegments)
			{
				if (!item2.gameObject.activeInHierarchy || item2.IsCurved)
				{
					continue;
				}
				float num3 = Vector3.Distance(transform.position, MathService.GetIsOnSegmentAndClosestPointOnSegment(transform.position, item2.NodeA.Position, item2.NodeB.Position).closestPointOnSegment) - item.CubeTransform.FinalSize.z * 0.5f;
				if (!(num3 > terrainItemsRotationDistance))
				{
					float z = item2.NodeB.Position.x - item2.NodeA.Position.x;
					float num4 = item2.NodeB.Position.z - item2.NodeA.Position.z;
					Vector3 vector3 = new Vector3(0f - num4, 0f, z);
					float num5 = Vector3.Distance(transform.position, item2.NodeA.Position + vector3);
					float num6 = Vector3.Distance(transform.position, item2.NodeA.Position - vector3);
					bool num7 = num5 > num6;
					Vector3 vector4 = (num7 ? item2.NodeA.Position : item2.NodeB.Position);
					Vector3 vector5 = (num7 ? item2.NodeB.Position : item2.NodeA.Position);
					num3 = Vector3.Distance(item.CubeTransform.LocalPosition, MathService.GetIsOnSegmentAndClosestPointOnSegment(item.CubeTransform.LocalPosition, vector4, vector5).closestPointOnSegment) - item.CubeTransform.FinalSize.z * 0.5f;
					if (num3 < num)
					{
						num = num3;
						result = item2;
					}
				}
			}
		}
		return result;
	}

	private ItemObjectRoot GetItemToRotate(Player player)
	{
		if (player.ItemSelected != null)
		{
			return player.ItemSelected;
		}
		if (player.ItemInPlacement != null)
		{
			return player.ItemInPlacement.Item;
		}
		return null;
	}
}
