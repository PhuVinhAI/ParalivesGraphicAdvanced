using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EndMoveItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up)
		{
			return;
		}
		bool flag = false;
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement == null || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			return;
		}
		ItemObjectRoot item = itemInPlacement.Item;
		if (item.IsPositionIllegal)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_MustStayOnLot"), item.CubeTransform.LocalPosition);
			return;
		}
		if (item.IsWallItemNotOnWall)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_WallItemsMustBeOnWalls"), item.CubeTransform.LocalPosition);
			return;
		}
		if (item.IsCeilingItemNotOnCeiling)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_CeilingItemsMustBeOnCeilings"), item.CubeTransform.LocalPosition);
			return;
		}
		if (item.IsHoleItemOnCurvedWall)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_HoleItemsCannotBeOnCurvedWalls"), item.CubeTransform.LocalPosition);
			return;
		}
		if (item.IsHoleItemOnFence)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_HoleItemsCannotBeOnFences"), item.CubeTransform.LocalPosition);
			return;
		}
		ItemCubeTransform cubeTransform = item.CubeTransform;
		Transform transform = item.transform;
		Vector3 finalSize = cubeTransform.FinalSize;
		int actionID = 0;
		if (itemInPlacement.NeedToConsumeAMouseUp)
		{
			itemInPlacement.NeedToConsumeAMouseUp = false;
		}
		else
		{
			actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
			TryPlaceItem(item, player, actionID);
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		if (item.IsWallItem)
		{
			SegmentManager.Instance.ToggleDisabledVisibleColliders(visible: true);
		}
		if (player.State != GameStates.Photo)
		{
			if (player.ItemInPlacement.InventoryItem != null)
			{
				InventoryManager.Instance.RemoveFromInventory(player.ItemInPlacement.InventoryItem);
				UndoRedoManager.Instance.AddAction(new RemoveFromInventoryAction
				{
					Item = player.ItemInPlacement.InventoryItem,
					ActionID = actionID
				}, player.PlayerIndex);
			}
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
			Vector3 localPosition = cubeTransform.LocalPosition;
			Quaternion rotation = transform.rotation;
			if (item.IsWallItem)
			{
				localPosition.y += finalSize.y / 2f;
			}
			finalSize *= 1.1f;
			ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.GetParticleEffectSetting(ParticleEffectTypes.ItemPlace), localPosition, rotation, finalSize, (int)(finalSize.x * finalSize.y * finalSize.z * 10f) + 3);
			AnimationTween animationTween = itemByGUID.GetAnimationTween();
			if (animationTween != null && item.SegmentSnappedTo == null)
			{
				item.IsAnimated = true;
				ItemManager.Instance.AnimatedItems.AddUnique(new ItemAnimation
				{
					Item = item,
					Tween = animationTween,
					StartingPosition = transform.localPosition,
					StartingRotation = transform.rotation,
					StartingScale = transform.localScale
				});
			}
			else
			{
				item.IsAnimated = false;
			}
			if (player.ItemInPlacement.InventoryItem == null && MoneyManager.Instance.CanPurchase(item.GetPrice()) && itemByGUID.IsMultipurchasable() && itemInPlacement.IsNewItem)
			{
				SystemManager.Instance.RegisterMessage(new MessageDuplicateItem
				{
					ItemToDuplicateOverride = item,
					PlayerIndex = player.PlayerIndex,
					NeedToConsumeMouseUp = false
				});
			}
			else if (itemInPlacement.IsNewItem && itemByGUID.IsAutoSelect())
			{
				player.IsDoingCancelableAction = false;
				player.ItemSelected = item;
				player.ToOpenFrameUI = true;
			}
			else
			{
				player.IsDoingCancelableAction = false;
				PlayerManager.Instance.ResetWallVisibility(item);
			}
			ItemManager.Instance.RemoveLotItem(item);
			ItemManager.Instance.AddLotItem(item.LotPlacedOnGUID, item);
		}
		else
		{
			player.IsDoingCancelableAction = false;
		}
		player.ItemInPlacement = null;
		player.IsMovingItemInLivemode = false;
		if (item.IsLotMovementItem)
		{
			player.ItemSelected = item;
		}
		if (item.SegmentSnappedTo != null)
		{
			ItemManager.Instance.CheckStairs(new List<ItemObjectRoot> { item }, item.SegmentSnappedTo, immediate: false);
		}
		if (item.IsWallItem)
		{
			Settings.Get<Audio>().BuildMode.AudioItemPlaceOnWall.Play();
		}
		else
		{
			Settings.Get<Audio>().BuildMode.AudioItemPlacement.Play();
		}
	}

	private void TryPlaceItem(ItemObjectRoot root, Player player, int actionID)
	{
		player.HasSnap = false;
		player.ItemAlignmentLines.Clear();
		player.ItemSnapLines.Clear();
		player.FreezeCameraMovement = false;
		if (player.ItemInPlacement.IsNewItem && player.ItemInPlacement.InventoryItem == null)
		{
			if (HouseholdManager.Instance.HasCurrentHousehold)
			{
				foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
				{
					MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(character), MemoryLogType.LotItemPurchased, new MemoryData
					{
						ItemGUID = root.CatalogueGUID,
						ItemInstanceID = root.InstanceID,
						LotGUID = root.LotPlacedOnGUID
					}, forceEvenPaused: true);
				}
			}
			MoneyManager.Instance.ChangeMoney(-root.GetPrice(), player.PlayerIndex, "TryPlaceItem", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\EndMoveItem.cs", 152);
		}
		root.ToggleColliders(enabled: true);
		root.SetNavmeshModifierImpact(root.PathfindingImpact);
		if (root.IsLotMovementItem)
		{
			return;
		}
		if (player.ItemInPlacement.IsNewItem)
		{
			UndoRedoManager.Instance.AddAction(new CreateItemAction
			{
				Item = root,
				MoneyChange = -root.GetPrice(),
				ActionID = actionID
			}, player.PlayerIndex);
		}
		MoveItemAction originalMoveItemAction = player.ItemInPlacement.OriginalMoveItemAction;
		if (originalMoveItemAction == null)
		{
			if (!player.ItemInPlacement.IsNewItem)
			{
				player.ItemSelected = root;
			}
			return;
		}
		originalMoveItemAction.ActionID = actionID;
		originalMoveItemAction.Movement = root.CubeTransform.LocalPosition - player.ItemInPlacement.OriginalPosition;
		originalMoveItemAction.ResizeOffset = player.ItemInPlacement.ResizeMoveOffset;
		originalMoveItemAction.NewFloorPlacedOn = root.FloorPlacedOn;
		originalMoveItemAction.NewPlacedOnTerrain = root.PlacedOnTerrain;
		originalMoveItemAction.NewItemPlacedOn = root.ItemPlacedOn;
		originalMoveItemAction.NewItemAttachedTo = root.ItemAttachedTo;
		originalMoveItemAction.NewWall = root.WallSectionPlacedOn;
		originalMoveItemAction.NewSnappedSegment = root.SegmentSnappedTo;
		originalMoveItemAction.NewPlacementSlot = root.PlacementSlotPlacedOn;
		originalMoveItemAction.NewChairSlot = root.ChairSlotPlacedOn;
		if (player.ItemInPlacement.LastCollidedObject != null)
		{
			if (player.ItemInPlacement.LastColliderType == ColliderType.Wall)
			{
				originalMoveItemAction.NewWall = player.ItemInPlacement.LastCollidedObject.GetComponent<SegmentWallSectionObject>();
			}
			else if (player.ItemInPlacement.LastColliderType == ColliderType.Object)
			{
				originalMoveItemAction.NewItemPlacedOn = player.ItemInPlacement.LastCollidedObject.GetComponent<ItemObjectRoot>();
			}
			else if (player.ItemInPlacement.LastColliderType == ColliderType.Floor)
			{
				originalMoveItemAction.NewFloorPlacedOn = player.ItemInPlacement.LastCollidedObject.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
			}
			else if (player.ItemInPlacement.LastColliderType == ColliderType.Terrain)
			{
				originalMoveItemAction.NewPlacedOnTerrain = true;
			}
		}
		if (root.ItemAttachedTo != null || (originalMoveItemAction.NewItemPlacedOn != null && originalMoveItemAction.NewItemPlacedOn.ItemPlacementSlots.ContainsKey(root.PlacementSlotPlacedOn)))
		{
			ItemObjectRoot itemObjectRoot = ((root.ItemAttachedTo != null) ? root.ItemAttachedTo : ((originalMoveItemAction.NewItemPlacedOn != null) ? originalMoveItemAction.NewItemPlacedOn : null));
			itemObjectRoot.IsOnSlot = false;
			if (itemObjectRoot != null)
			{
				foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child);
				}
			}
		}
		if (!player.ItemInPlacement.IsNewItem)
		{
			if (!player.IsMovingItemInLivemode)
			{
				player.ItemSelected = root;
			}
			if (Vector3.Distance(root.CubeTransform.LocalPosition, player.ItemInPlacement.OriginalPosition) > 0.01f)
			{
				if (root.ItemOffset != null)
				{
					UndoRedoManager.Instance.AddAction(new OffsetItemAction
					{
						Item = root,
						OffsetDifference = root.ItemOffset.Offset - root.ItemOffset.OriginalOffset,
						ActionID = actionID
					}, player.PlayerIndex);
				}
				if (originalMoveItemAction.OldWall != null && player.ItemInPlacement.LastColliderType == ColliderType.Wall && originalMoveItemAction.OldWall != originalMoveItemAction.NewWall)
				{
					Quaternion rotation = root.transform.rotation;
					Quaternion originalRotation = player.ItemInPlacement.OriginalRotation;
					Quaternion rotation2 = Quaternion.Inverse(rotation) * originalRotation;
					originalMoveItemAction.Rotation = rotation2;
					originalMoveItemAction.NewWallNodes = new List<NodeObject>
					{
						originalMoveItemAction.NewWall.Wall.NodeA,
						originalMoveItemAction.NewWall.Wall.NodeB
					};
					originalMoveItemAction.NewWallHeight = originalMoveItemAction.NewWall.StartHeight;
				}
			}
			UndoRedoManager.Instance.AddAction(originalMoveItemAction, player.PlayerIndex);
		}
		else
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(root.CatalogueGUID);
			if (itemByGUID.RopeItems != null && itemByGUID.RopeItems.Length != 0)
			{
				player.InstanceIDOfLastItemPlacedForConnectingItemsWithRopeItems = root.InstanceID;
			}
			ItemManager.Instance.SetupComponents(root);
		}
		player.ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfilePlaceItem);
		originalMoveItemAction.NotifyChanges(redo: true);
		foreach (ItemMeshDeformation child2 in root.GetChildren<ItemMeshDeformation>())
		{
			ItemManager.Instance.DirtyMeshDeformations.Add(child2);
		}
		foreach (ItemObjectFitToRoomHeight child3 in root.GetChildren<ItemObjectFitToRoomHeight>())
		{
			child3.PreviousLocalMouseOffset = Vector3.zero;
		}
		LerpBasedOnState componentInChildren = root.GetComponentInChildren<LerpBasedOnState>();
		if ((bool)componentInChildren)
		{
			componentInChildren.RefreshDefaultPosition();
		}
	}
}
