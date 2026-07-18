using UnityEngine;

public class CancelMoveItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInPlacement == null || player.ItemInRotation != null)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		bool flag = false;
		if (hybridPlayer.ButtonDelete.Down && !player.PlayerActionBlockedByUIWindow && itemInPlacement.IsNewItem)
		{
			flag = true;
		}
		if (hybridPlayer.ButtonCancel.Down && !player.PlayerActionBlockedByUIWindow)
		{
			flag = true;
		}
		if (hybridPlayer.ButtonUndo.Down && !player.PlayerActionBlockedByUIWindow)
		{
			flag = true;
			player.LastStartUndoRedoTime = Time.unscaledTime;
		}
		if (hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick && !player.PlayerActionBlockedByUIWindow)
		{
			flag = true;
			hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
		}
		if (hybridPlayer.ButtonToggleParaBuild.Down)
		{
			flag = true;
		}
		UIInventory uIInventory = UI.Get<UIInventory>(0);
		if (player.State != GameStates.BuildMode && player.State != GameStates.Photo && !uIInventory.IsVisible && !player.IsMovingItemInLivemode)
		{
			flag = true;
		}
		UIBuildModeCancelMoveItem uIBuildModeCancelMoveItem = UI.Get<UIBuildModeCancelMoveItem>(player.PlayerIndex);
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(player.PlayerIndex);
		if (uIBuildModeCancelMoveItem.HasClickedCancel || uIBuildModeCatalog.HasClickedCancel || uIBuildModeCatalog.HasClickedSecondItem)
		{
			flag = true;
			uIBuildModeCatalog.HasClickedSecondItem = false;
		}
		if (uIBuildModeCatalog.HasClickedSwatchButton)
		{
			flag = true;
			uIBuildModeCatalog.HasClickedSwatchButton = false;
		}
		if (!flag)
		{
			return;
		}
		if (itemInPlacement.Item.IsWallItem)
		{
			SegmentManager.Instance.ToggleDisabledVisibleColliders(visible: true);
		}
		PlayerManager.Instance.ResetWallVisibility(itemInPlacement.Item);
		if (itemInPlacement.IsNewItem)
		{
			ItemManager.Instance.RemoveItem(itemInPlacement.Item);
			ItemLocatorManager.Instance.TryRemovingItem(itemInPlacement.Item);
			ItemSlotManager.Instance.TryRemoveItemFromSlotList(itemInPlacement.Item);
			if (itemInPlacement.Item.WallSectionPlacedOn != null)
			{
				ItemObjectRoot item = itemInPlacement.Item;
				SegmentManager instance = SegmentManager.Instance;
				instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
				if (item.Hole != null && item.Hole.WallHole)
				{
					foreach (SegmentObject lotSegment in instance.GetLotSegments(item.LotPlacedOnGUID))
					{
						SegmentWallObject segmentWallObject = (SegmentWallObject)lotSegment;
						if (segmentWallObject == item.WallSectionPlacedOn || !lotSegment.isActiveAndEnabled || lotSegment.SegmentType != SegmentTypes.Wall)
						{
							continue;
						}
						foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
						{
							if (instance.IsOnSameFacade(wallSection, item.WallSectionPlacedOn))
							{
								instance.DirtyMeshes.AddUnique(lotSegment);
							}
						}
					}
				}
			}
			if (itemInPlacement.LastCollidedObject != null && itemInPlacement.LastCollidedObject.TryGetComponent<ItemObjectRoot>(out var component) && itemInPlacement.Item.PlacementSlotPlacedOn != 0L && component.ItemPlacementSlots.ContainsKey(itemInPlacement.Item.PlacementSlotPlacedOn))
			{
				component.ItemPlacementSlots[itemInPlacement.Item.PlacementSlotPlacedOn].ItemOnInstanceID = -1;
				component.IsOnSlot = false;
			}
			if (itemInPlacement.LastAttachedItem != null && itemInPlacement.Item.ChairSlotPlacedOn != 0L && itemInPlacement.LastAttachedItem.ItemChairSlots.ContainsKey(itemInPlacement.Item.ChairSlotPlacedOn))
			{
				itemInPlacement.LastAttachedItem.ItemChairSlots[itemInPlacement.Item.ChairSlotPlacedOn].ItemInSlotInstanceID = -1;
				itemInPlacement.LastAttachedItem.IsOnSlot = false;
				foreach (ItemMeshReference child in itemInPlacement.LastAttachedItem.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child);
				}
			}
			Object.Destroy(itemInPlacement.Item.gameObject);
		}
		else
		{
			ItemObjectRoot item3 = itemInPlacement.Item;
			item3.ToggleColliders(enabled: true);
			item3.SetNavmeshModifierImpact(item3.PathfindingImpact);
			item3.LotPlacedOnGUID = item3.PreviousLotPlacedOnGUID;
			MoveItemAction originalMoveItemAction = itemInPlacement.OriginalMoveItemAction;
			originalMoveItemAction.NewFloorPlacedOn = item3.FloorPlacedOn;
			originalMoveItemAction.NewPlacedOnTerrain = item3.PlacedOnTerrain;
			originalMoveItemAction.NewItemPlacedOn = item3.ItemPlacedOn;
			originalMoveItemAction.NewItemAttachedTo = item3.ItemAttachedTo;
			originalMoveItemAction.NewWall = item3.WallSectionPlacedOn;
			originalMoveItemAction.NewSnappedSegment = item3.SegmentSnappedTo;
			originalMoveItemAction.NewPlacementSlot = item3.PlacementSlotPlacedOn;
			originalMoveItemAction.NewChairSlot = item3.ChairSlotPlacedOn;
			itemInPlacement.OriginalMoveItemAction.Movement = item3.CubeTransform.LocalPosition - itemInPlacement.OriginalPosition;
			Quaternion rotation = item3.transform.rotation;
			Quaternion originalRotation = player.ItemInPlacement.OriginalRotation;
			Quaternion rotation2 = Quaternion.Inverse(rotation) * originalRotation;
			originalMoveItemAction.Rotation = rotation2;
			if (item3.ItemOffset != null)
			{
				item3.ItemOffset.Offset = item3.ItemOffset.OriginalOffset;
			}
			itemInPlacement.OriginalMoveItemAction.Undo();
			foreach (ItemObjectFitToRoomHeight child2 in item3.GetChildren<ItemObjectFitToRoomHeight>())
			{
				child2.PreviousLocalMouseOffset = Vector3.zero;
			}
			if (item3.IsPositionIllegal || item3.IsWallItemNotOnWall || item3.IsCeilingItemNotOnCeiling || item3.IsHoleItemOnCurvedWall || item3.IsHoleItemOnFence)
			{
				item3.IsPositionIllegal = false;
				item3.IsWallItemNotOnWall = false;
				item3.IsCeilingItemNotOnCeiling = false;
				item3.IsHoleItemOnCurvedWall = false;
				item3.IsHoleItemOnFence = false;
				foreach (ItemMeshReference child3 in item3.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child3);
				}
			}
			if (originalMoveItemAction.OldItemPlacedOn != null && originalMoveItemAction.OldPlacementSlot != 0L && originalMoveItemAction.OldItemPlacedOn.ItemPlacementSlots.ContainsKey(originalMoveItemAction.OldPlacementSlot))
			{
				originalMoveItemAction.OldItemPlacedOn.ItemPlacementSlots[originalMoveItemAction.OldPlacementSlot].ItemOnInstanceID = item3.InstanceID;
			}
			if (itemInPlacement.LastCollidedObject != null && itemInPlacement.LastCollidedObject.TryGetComponent<ItemObjectRoot>(out var component2) && originalMoveItemAction.NewPlacementSlot != 0L && component2.ItemPlacementSlots.ContainsKey(originalMoveItemAction.NewPlacementSlot))
			{
				component2.ItemPlacementSlots[originalMoveItemAction.NewPlacementSlot].ItemOnInstanceID = -1;
				component2.IsOnSlot = false;
			}
			if (originalMoveItemAction.OldItemAttachedTo != null && originalMoveItemAction.OldChairSlot != 0L && originalMoveItemAction.OldItemAttachedTo.ItemChairSlots.ContainsKey(originalMoveItemAction.OldChairSlot))
			{
				originalMoveItemAction.OldItemAttachedTo.ItemChairSlots[originalMoveItemAction.OldChairSlot].ItemInSlotInstanceID = item3.InstanceID;
			}
			if (itemInPlacement.LastAttachedItem != null && originalMoveItemAction.NewChairSlot != 0L && itemInPlacement.LastAttachedItem.ItemChairSlots.ContainsKey(originalMoveItemAction.NewChairSlot))
			{
				itemInPlacement.LastAttachedItem.ItemChairSlots[originalMoveItemAction.NewChairSlot].ItemInSlotInstanceID = -1;
				itemInPlacement.LastAttachedItem.IsOnSlot = false;
				foreach (ItemMeshReference child4 in itemInPlacement.LastAttachedItem.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child4);
				}
			}
			if (itemInPlacement.Item.ItemAttachedTo != null)
			{
				itemInPlacement.Item.ItemAttachedTo.IsOnSlot = false;
				foreach (ItemMeshReference child5 in itemInPlacement.Item.ItemAttachedTo.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child5);
				}
			}
		}
		player.IsDoingCancelableAction = false;
		player.ItemInPlacement = null;
		player.AlreadySelected = false;
		player.FreezeCameraMovement = false;
		player.HasSnap = false;
		player.ItemAlignmentLines.Clear();
		player.ItemSnapLines.Clear();
		if (player.PlayerActionBlockedByUIWindow)
		{
			player.CatalogueOpened = false;
		}
		uIBuildModeCancelMoveItem.HasClickedCancel = false;
	}
}
