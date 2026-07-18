using System.Collections.Generic;
using UnityEngine;

public class MoveItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Vector3 Movement;

	public Vector3 ResizeOffset;

	public SegmentWallSectionObject OldWall;

	public SegmentWallSectionObject NewWall;

	public Quaternion Rotation;

	public List<NodeObject> OldWallNodes;

	public int OldWallHeight;

	public List<NodeObject> NewWallNodes;

	public int NewWallHeight;

	public SegmentObject OldSnappedSegment;

	public SegmentObject NewSnappedSegment;

	public ZoneWallPlatformObject OldFloorPlacedOn;

	public ZoneWallPlatformObject NewFloorPlacedOn;

	public bool OldPlacedOnTerrain;

	public bool NewPlacedOnTerrain;

	public ItemObjectRoot OldItemPlacedOn;

	public ItemObjectRoot NewItemPlacedOn;

	public ItemObjectRoot OldItemAttachedTo;

	public ItemObjectRoot NewItemAttachedTo;

	public ulong OldPlacementSlot;

	public ulong NewPlacementSlot;

	public ulong OldChairSlot;

	public ulong NewChairSlot;

	public bool HasMovedWall => OldWall != NewWall;

	public override void Undo()
	{
		if (HasMovedWall)
		{
			if (OldWall == null && OldWallNodes != null)
			{
				OldWall = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(OldWallNodes, OldWallHeight);
			}
			if (NewWall == null && OldWallNodes != null)
			{
				NewWall = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(NewWallNodes, NewWallHeight);
			}
			Item.transform.rotation *= Rotation;
		}
		Item.SegmentSnappedTo = OldSnappedSegment;
		NotifyChanges(redo: false);
		SetMovement(-Movement - ResizeOffset);
		RefreshItemPlacementSlot(OldItemPlacedOn, OldPlacementSlot, NewItemPlacedOn, NewPlacementSlot);
		RefreshItemChairSlot(OldItemAttachedTo, OldChairSlot, NewItemAttachedTo, NewChairSlot);
	}

	public override void Redo()
	{
		if (HasMovedWall)
		{
			if (OldWall == null && OldWallNodes != null)
			{
				OldWall = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(OldWallNodes, OldWallHeight);
			}
			if (NewWall == null && OldWallNodes != null)
			{
				NewWall = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(NewWallNodes, NewWallHeight);
			}
			Item.transform.rotation *= Quaternion.Inverse(Rotation);
		}
		Item.SegmentSnappedTo = NewSnappedSegment;
		NotifyChanges(redo: true);
		SetMovement(Movement);
		RefreshItemPlacementSlot(NewItemPlacedOn, NewPlacementSlot, OldItemPlacedOn, OldPlacementSlot);
		RefreshItemChairSlot(NewItemAttachedTo, NewChairSlot, OldItemAttachedTo, OldChairSlot);
	}

	private void ChangeWall(SegmentWallSectionObject oldWall, SegmentWallSectionObject newWall)
	{
		if (oldWall != null)
		{
			oldWall.ItemsOnThis.Remove(Item);
			if (Item.Hole != null && Item.Hole.WallHole)
			{
				RefreshWallOnSameFacade(oldWall);
			}
		}
		if (newWall != null)
		{
			newWall.ItemsOnThis.Add(Item);
			if (Item.Hole != null && Item.Hole.WallHole)
			{
				RefreshWallOnSameFacade(newWall);
			}
			Item.Layer = newWall.Wall.Layer;
		}
		Item.WallSectionPlacedOn = newWall;
	}

	private void ChangeTerrainPlacedOn(bool oldPlacedOnTerrain, bool newPlacedOnTerrain, Vector3 oldPosition)
	{
		if (oldPlacedOnTerrain)
		{
			PathfindingManager.Instance.SetTerrainDirtyAt(oldPosition);
		}
		if (oldPlacedOnTerrain != newPlacedOnTerrain && newPlacedOnTerrain)
		{
			Item.Layer = 0;
		}
		Item.PlacedOnTerrain = newPlacedOnTerrain;
	}

	private void ChangeItemPlacedOn(ItemObjectRoot oldItemPlacedOn, ItemObjectRoot newItemPlacedOn)
	{
		if (oldItemPlacedOn != null && oldItemPlacedOn != newItemPlacedOn)
		{
			oldItemPlacedOn.ItemsOnThis.Remove(Item);
		}
		if (newItemPlacedOn != null)
		{
			newItemPlacedOn.ItemsOnThis.AddUnique(Item);
			ItemManager.Instance.ItemOnItemInitialize.AddUnique(Item);
			Item.Layer = newItemPlacedOn.Layer;
		}
		Item.ItemPlacedOn = newItemPlacedOn;
	}

	private void ChangeItemAttachedTo(ItemObjectRoot oldItemAttachedTo, ItemObjectRoot newItemAttachedTo)
	{
		if (oldItemAttachedTo != null && oldItemAttachedTo != newItemAttachedTo)
		{
			oldItemAttachedTo.ItemsAttachedToThis.Remove(Item);
		}
		if (newItemAttachedTo != null)
		{
			newItemAttachedTo.ItemsAttachedToThis.AddUnique(Item);
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(Item);
		}
		Item.ItemAttachedTo = newItemAttachedTo;
	}

	private void ChangeFloorPlacedOn(ZoneWallPlatformObject oldFloorPlacedOn, ZoneWallPlatformObject newFloorPlacedOn)
	{
		ZoneManager.Instance.DirtyPlatformsMustDirtyLot = true;
		if (oldFloorPlacedOn != null)
		{
			oldFloorPlacedOn.ItemsOnThis.Remove(Item);
			ZoneManager.Instance.DirtyPlatformMeshes.AddUnique(oldFloorPlacedOn);
			if (oldFloorPlacedOn != newFloorPlacedOn)
			{
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(oldFloorPlacedOn.WallZone);
			}
		}
		if (newFloorPlacedOn != null)
		{
			newFloorPlacedOn.ItemsOnThis.Add(Item);
			ZoneManager.Instance.DirtyPlatformMeshes.AddUnique(newFloorPlacedOn);
			Item.Layer = newFloorPlacedOn.WallZone.Layer;
			if (newFloorPlacedOn.IsCeiling && !Item.IsCeilingItem)
			{
				Item.Layer++;
			}
			else if (!newFloorPlacedOn.IsCeiling && Item.IsCeilingItem)
			{
				Item.Layer--;
			}
			ItemManager.Instance.ItemOnFloorInitialize.AddUnique(Item);
		}
		Item.FloorPlacedOn = newFloorPlacedOn;
	}

	private void SetMovement(Vector3 movement)
	{
		Item.CubeTransform.LocalPosition += movement;
		Item.CubeTransform.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(Item.Item, Item.CubeTransform);
		ItemManager.Instance.DirtyCubeTransforms.AddUnique(Item.CubeTransform);
	}

	public void NotifyChanges(bool redo)
	{
		ItemManager instance = ItemManager.Instance;
		if (Item.IsWallItem)
		{
			instance.ItemOnWallInitialize.AddUnique(Item);
		}
		ItemHole hole = Item.Hole;
		if (hole != null && hole.WallHole)
		{
			instance.DirtyItemOnWall.AddUnique(Item);
			if (Item.WallSectionPlacedOn != null)
			{
				SegmentManager.Instance.DirtyMeshes.AddUnique(Item.WallSectionPlacedOn.Wall);
			}
		}
		foreach (ItemObjectRoot itemsOnThi in Item.ItemsOnThis)
		{
			instance.DirtyItemOnItem.AddUnique(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in Item.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
		}
		if (Item.TryGetComponent<ItemObjectDoor>(out var component))
		{
			component.UpdateDoorNavmeshLink();
		}
		if (redo)
		{
			ChangeItemPlacedOn(OldItemPlacedOn, NewItemPlacedOn);
			ChangeItemAttachedTo(OldItemAttachedTo, NewItemAttachedTo);
			ChangeWall(OldWall, NewWall);
			ChangeFloorPlacedOn(OldFloorPlacedOn, NewFloorPlacedOn);
			ChangeTerrainPlacedOn(OldPlacedOnTerrain, NewPlacedOnTerrain, Item.CubeTransform.LocalPosition - Movement);
		}
		else
		{
			ChangeItemPlacedOn(NewItemPlacedOn, OldItemPlacedOn);
			ChangeItemAttachedTo(NewItemAttachedTo, OldItemAttachedTo);
			ChangeWall(NewWall, OldWall);
			ChangeFloorPlacedOn(NewFloorPlacedOn, OldFloorPlacedOn);
			ChangeTerrainPlacedOn(NewPlacedOnTerrain, OldPlacedOnTerrain, Item.CubeTransform.LocalPosition + Movement);
		}
		foreach (ItemMeshReference child in Item.GetChildren<ItemMeshReference>())
		{
			instance.DirtyMaterials.Add(child);
		}
		instance.RefreshFloorsInLotForItemHoles(Item);
		foreach (ItemObjectFitToRoomHeight child2 in Item.GetChildren<ItemObjectFitToRoomHeight>())
		{
			child2.PlacedOn = Item.FloorPlacedOn;
			instance.DirtyFitToRooms.Add(child2);
		}
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(Item);
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
	}

	private void RefreshWallOnSameFacade(SegmentWallSectionObject wallSection)
	{
		SegmentManager instance = SegmentManager.Instance;
		instance.DirtyMeshes.AddUnique(wallSection.Wall);
		foreach (SegmentObject lotSegment in instance.GetLotSegments(Item.LotPlacedOnGUID))
		{
			SegmentWallObject segmentWallObject = (SegmentWallObject)lotSegment;
			if (segmentWallObject == wallSection.Wall || !lotSegment.isActiveAndEnabled || lotSegment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
			{
				if (instance.IsOnSameFacade(wallSection2, wallSection))
				{
					instance.DirtyMeshes.AddUnique(lotSegment);
				}
			}
		}
	}

	private void RefreshItemPlacementSlot(ItemObjectRoot oldRoot, ulong oldSlot, ItemObjectRoot newRoot, ulong newSlot)
	{
		if (oldRoot != null && oldRoot.ItemPlacementSlots.ContainsKey(oldSlot))
		{
			oldRoot.ItemPlacementSlots[oldSlot].ItemOnInstanceID = Item.InstanceID;
		}
		Item.PlacementSlotPlacedOn = oldSlot;
		if (newRoot != null && newRoot.ItemPlacementSlots.ContainsKey(newSlot) && (oldSlot != newSlot || oldRoot != newRoot))
		{
			newRoot.ItemPlacementSlots[newSlot].ItemOnInstanceID = -1;
		}
	}

	private void RefreshItemChairSlot(ItemObjectRoot oldRoot, ulong oldSlot, ItemObjectRoot newRoot, ulong newSlot)
	{
		if (oldRoot != null && oldRoot.ItemChairSlots.ContainsKey(oldSlot))
		{
			oldRoot.ItemChairSlots[oldSlot].ItemInSlotInstanceID = Item.InstanceID;
		}
		Item.ChairSlotPlacedOn = oldSlot;
		if (newRoot != null && newRoot.ItemChairSlots.ContainsKey(newSlot) && (oldSlot != newSlot || oldRoot != newRoot))
		{
			newRoot.ItemChairSlots[newSlot].ItemInSlotInstanceID = -1;
		}
	}
}
