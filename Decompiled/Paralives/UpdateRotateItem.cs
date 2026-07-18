using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateRotateItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		Vector3 cursorPosition = InputManager.Instance.GetCursorPosition(player.PlayerIndex);
		Vector2 vector = Vector2.zero;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.IsUsingGamePad)
		{
			vector = hybridPlayer.CameraMovement.Value;
		}
		ItemObjectInRotation itemInRotation = player.ItemInRotation;
		if (itemInRotation == null)
		{
			return;
		}
		ItemObjectRoot item = itemInRotation.Item;
		Transform transform = item.transform;
		if (item.IsWallItem)
		{
			return;
		}
		float num = math.distance(cursorPosition, itemInRotation.MouseScreenPositionOnStartRotation);
		float3 float5 = float3.zero;
		bool flag = false;
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		if (num >= snappingAndAlignment.MouseDragRotateDistanceTreshold)
		{
			Vector3 vector2 = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, cursorPosition, itemInRotation.ItemPositionOnStartRotation, 0uL);
			float5 = vector2 - itemInRotation.ItemPositionOnStartRotation;
			flag = !vector2.Equals(float3.zero);
		}
		else if (vector.magnitude > 0.5f)
		{
			float5 = (Vector3)PlaneCastService.GetXZPlanePosition(inputPosition: cursorPosition + new Vector3(vector.x, vector.y, 0f), playerIndex: player.PlayerIndex, inPoint: itemInRotation.ItemPositionOnStartRotation, lotGUID: 0uL) - itemInRotation.ItemPositionOnStartRotation;
			flag = true;
		}
		if (!flag)
		{
			ItemManager.Instance.ShowMoveItemKeybindingTips(item);
			return;
		}
		itemInRotation.DidRotate = true;
		float tresholdForWallAlignmentRotation = snappingAndAlignment.TresholdForWallAlignmentRotation;
		if (player.HasSnap)
		{
			player.HasSnap = false;
		}
		CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().RotateItemCursor;
		if (math.length(itemInRotation.StartObjectLookDirection) == 0f)
		{
			itemInRotation.StartObjectLookDirection = float5;
		}
		float num2 = MathExtensions.SignedAngle(float5, itemInRotation.StartObjectLookDirection, math.up());
		quaternion quaternion2 = math.mul(quaternion.AxisAngle(new float3(0f, 1f, 0f), 0f - num2), itemInRotation.RotationOnStartRotation);
		if (player.ItemRotationWallSnap.Count > 0 && !InputManager.Alt)
		{
			Quaternion quaternion3 = new Quaternion(quaternion2.value.x, quaternion2.value.y, quaternion2.value.z, quaternion2.value.w);
			ItemCubeTransform cubeTransform = item.CubeTransform;
			Vector3 vector3 = new Vector3(cubeTransform.FinalSize.x * 0.5f, 0f, 0f);
			Vector3 vector4 = cubeTransform.LocalPosition - vector3;
			Vector3 vector5 = cubeTransform.LocalPosition + vector3;
			float3 float6 = MathService.RotatePointAroundPivot(vector4, cubeTransform.LocalPosition, quaternion2);
			float num3 = Vector3.SignedAngle(MathService.RotatePointAroundPivot(vector5, cubeTransform.LocalPosition, quaternion2) - float6, Vector3.forward, Vector3.up);
			bool flag2 = false;
			foreach (var (num4, z) in player.ItemRotationWallSnap)
			{
				if (math.abs(num3 - num4) < tresholdForWallAlignmentRotation || 360f - math.abs(num3 - num4) < tresholdForWallAlignmentRotation)
				{
					flag2 = true;
					quaternion3.eulerAngles = new Vector3(quaternion3.eulerAngles.x, quaternion3.eulerAngles.y + num3 - num4, quaternion3.eulerAngles.z);
					quaternion2 = quaternion3;
					Vector3 vector6 = cubeTransform.LocalPosition - new Vector3(0f, 0f, cubeTransform.FinalSize.z * 0.5f);
					Vector3 vector7 = vector6 - new Vector3(0f, 0f, z);
					vector6 = MathService.RotatePointAroundPivot(vector6, cubeTransform.LocalPosition, quaternion2);
					vector7 = MathService.RotatePointAroundPivot(vector7, cubeTransform.LocalPosition, quaternion2);
					AlignmentLineService.DrawFiniteLine(player.PlayerIndex, new ItemAlignmentLine
					{
						AlignmentPosition = AlignmentPositions.Middle,
						StartPoint = vector6,
						Direction = vector7
					}, 2, IsOnWall: false);
				}
			}
			if (!flag2)
			{
				AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 2);
			}
		}
		ItemObjectRoot itemObjectRoot = ((item.ItemPlacedOn != null) ? item.ItemPlacedOn : ((player.ItemInPlacement != null && (bool)player.ItemInPlacement.LastCollidedObject) ? player.ItemInPlacement.LastCollidedObject.GetComponent<ItemObjectRoot>() : null));
		if (itemObjectRoot != null && itemInRotation.ItemPlacementSlot != 0L && itemObjectRoot.ItemPlacementSlots.ContainsKey(itemInRotation.ItemPlacementSlot))
		{
			ItemObjectPlacementSlot itemObjectPlacementSlot = itemObjectRoot.ItemPlacementSlots[itemInRotation.ItemPlacementSlot];
			if (itemObjectPlacementSlot.transform.rotation != quaternion2)
			{
				item.PlacementSlotPlacedOn = 0uL;
				itemObjectPlacementSlot.ItemOnInstanceID = -1;
				itemObjectPlacementSlot.Item.Root.IsOnSlot = false;
			}
			else
			{
				item.PlacementSlotPlacedOn = itemInRotation.ItemPlacementSlot;
				itemObjectPlacementSlot.ItemOnInstanceID = item.InstanceID;
				itemObjectPlacementSlot.Item.Root.IsOnSlot = true;
			}
			if (itemObjectPlacementSlot.Item.Root != null)
			{
				foreach (ItemMeshReference child in itemObjectPlacementSlot.Item.Root.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child);
				}
			}
		}
		if (item.ItemAttachedTo != null && itemInRotation.ChairSlot != 0L)
		{
			ItemObjectChairSlot itemObjectChairSlot = item.ItemAttachedTo.ItemChairSlots[itemInRotation.ChairSlot];
			if (itemObjectChairSlot.transform.rotation != quaternion2)
			{
				item.ChairSlotPlacedOn = 0uL;
				itemObjectChairSlot.ItemInSlotInstanceID = -1;
				itemObjectChairSlot.Item.Root.IsOnSlot = false;
			}
			else
			{
				item.ChairSlotPlacedOn = itemInRotation.ChairSlot;
				itemObjectChairSlot.ItemInSlotInstanceID = item.InstanceID;
				itemObjectChairSlot.Item.Root.IsOnSlot = true;
			}
			if (itemObjectChairSlot.Item.Root != null)
			{
				foreach (ItemMeshReference child2 in itemObjectChairSlot.Item.Root.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child2);
				}
			}
		}
		if (itemInRotation.Item.IsLotMovementItem && Settings.Get<Gameplay>().UsesWallGrid && !InputManager.Alt)
		{
			Quaternion quaternion4 = new Quaternion(quaternion2.value.x, quaternion2.value.y, quaternion2.value.z, quaternion2.value.w);
			ItemCubeTransform cubeTransform2 = item.CubeTransform;
			Vector3 vector8 = new Vector3(0.5f, 0f, 0f);
			Vector3 vector9 = cubeTransform2.LocalPosition - vector8;
			Vector3 vector10 = cubeTransform2.LocalPosition + vector8;
			float3 float7 = MathService.RotatePointAroundPivot(vector9, cubeTransform2.LocalPosition, quaternion2);
			float angle = Vector3.SignedAngle(MathService.RotatePointAroundPivot(vector10, cubeTransform2.LocalPosition, quaternion2) - float7, Vector3.forward, Vector3.up);
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(itemInRotation.Item.LotPlacedOnGUID);
			if (lotByGUID == null)
			{
				return;
			}
			float rotation = lotByGUID.GetGridData().Rotation;
			rotation = NormalizeAngle(rotation);
			angle = NormalizeAngle(angle);
			float num5 = Mathf.Round(NormalizeAngle(angle - rotation) / 90f) * 90f;
			float num6 = NormalizeAngle(num5 + rotation);
			quaternion4.eulerAngles = new Vector3(quaternion4.eulerAngles.x, 0f - num6, quaternion4.eulerAngles.z);
			quaternion2 = quaternion4;
		}
		transform.rotation = quaternion2;
		foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
		}
	}

	private float NormalizeAngle(float angle)
	{
		angle %= 360f;
		if (angle < 0f)
		{
			angle += 360f;
		}
		return angle;
	}
}
