using System.Collections.Generic;
using UnityEngine;

public class ResizeItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Vector3 SizeDiff;

	public Vector3 MoveDiff;

	public SegmentWallSectionObject PreviousWallSection;

	public SegmentWallSectionObject NewWallSection;

	public List<NodeObject> PreviousSectionNodes;

	public int PreviousSectionHeight;

	public List<NodeObject> NewSectionNodes;

	public int NewSectionHeight;

	public List<ItemObjectChairSlot> PreviousChairSlots = new List<ItemObjectChairSlot>();

	public List<ItemObjectPlacementSlot> PreviousPlacementSlots = new List<ItemObjectPlacementSlot>();

	public List<ItemObjectChairSlot> NewChairSlots = new List<ItemObjectChairSlot>();

	public List<ItemObjectPlacementSlot> NewPlacementSlots = new List<ItemObjectPlacementSlot>();

	public bool HasMovedWall => PreviousWallSection != NewWallSection;

	public override void Undo()
	{
		RefreshWallSections();
		if (Item.IsWallItem && NewWallSection != null && PreviousWallSection != null)
		{
			NewWallSection.ItemsOnThis.Remove(Item);
			PreviousWallSection.ItemsOnThis.AddUnique(Item);
			Item.WallSectionPlacedOn = PreviousWallSection;
		}
		RefreshSlots(PreviousChairSlots, PreviousPlacementSlots);
		SetSize(-MoveDiff, -SizeDiff);
	}

	public override void Redo()
	{
		RefreshWallSections();
		if (Item.IsWallItem && NewWallSection != null && PreviousWallSection != null)
		{
			PreviousWallSection.ItemsOnThis.Remove(Item);
			NewWallSection.ItemsOnThis.AddUnique(Item);
			Item.WallSectionPlacedOn = NewWallSection;
		}
		RefreshSlots(NewChairSlots, NewPlacementSlots);
		SetSize(MoveDiff, SizeDiff);
	}

	private void RefreshWallSections()
	{
		if (HasMovedWall && Item.IsWallItem)
		{
			if (PreviousWallSection == null && PreviousSectionNodes != null)
			{
				PreviousWallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(PreviousSectionNodes, PreviousSectionHeight);
			}
			if (NewWallSection == null && PreviousSectionNodes != null)
			{
				NewWallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(NewSectionNodes, NewSectionHeight);
			}
		}
	}

	private void SetSize(Vector3 moveDiff, Vector3 sizeDiff)
	{
		Item.CubeTransform.LocalPosition += moveDiff;
		Item.CubeTransform.Size += sizeDiff;
		Item.CubeTransform.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(Item.Item, Item.CubeTransform);
		NotifyChanges();
	}

	private void RefreshSlots(List<ItemObjectChairSlot> chairSlots, List<ItemObjectPlacementSlot> placementSlots)
	{
		Item.ResetChairSlots();
		Item.ResetItemPlacementSlots();
		foreach (ItemObjectChairSlot chairSlot in chairSlots)
		{
			if (chairSlot.ItemInSlotInstanceID != -1)
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(chairSlot.ItemInSlotInstanceID);
				itemByInstanceID.ChairSlotPlacedOn = chairSlot.GUID;
				itemByInstanceID.ItemAttachedTo = Item;
				Item.ItemsAttachedToThis.AddUnique(itemByInstanceID);
			}
		}
		foreach (ItemObjectChairSlot chairSlot2 in chairSlots)
		{
			if (Item.ItemChairSlots.ContainsKey(chairSlot2.GUID))
			{
				Item.ItemChairSlots[chairSlot2.GUID].ItemInSlotInstanceID = chairSlot2.ItemInSlotInstanceID;
				continue;
			}
			Item.ItemChairSlots[chairSlot2.GUID] = chairSlot2;
			Item.ItemChairSlots[chairSlot2.GUID].ItemInSlotInstanceID = chairSlot2.ItemInSlotInstanceID;
		}
		foreach (ItemObjectRoot itemsAttachedToThi in Item.ItemsAttachedToThis)
		{
			if (itemsAttachedToThi.ChairSlotPlacedOn != 0L)
			{
				ItemManager.Instance.DirtyItemAttachedToItemWaitForFrames.AddUnique(new ItemWithFrameCounter
				{
					Root = itemsAttachedToThi,
					FramesToWait = 2
				});
			}
		}
		foreach (ItemObjectPlacementSlot placementSlot in placementSlots)
		{
			if (placementSlot.ItemOnInstanceID != -1)
			{
				ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID(placementSlot.ItemOnInstanceID);
				if (!(itemByInstanceID2 == null))
				{
					itemByInstanceID2.PlacementSlotPlacedOn = placementSlot.GUID;
					itemByInstanceID2.ItemPlacedOn = Item;
					Item.ItemsOnThis.AddUnique(itemByInstanceID2);
				}
			}
		}
		foreach (ItemObjectPlacementSlot placementSlot2 in placementSlots)
		{
			if (Item.ItemPlacementSlots.ContainsKey(placementSlot2.GUID))
			{
				Item.ItemPlacementSlots[placementSlot2.GUID].ItemOnInstanceID = placementSlot2.ItemOnInstanceID;
				continue;
			}
			Item.ItemPlacementSlots[placementSlot2.GUID] = placementSlot2;
			Item.ItemPlacementSlots[placementSlot2.GUID].ItemOnInstanceID = placementSlot2.ItemOnInstanceID;
		}
		foreach (ItemObjectRoot itemsOnThi in Item.ItemsOnThis)
		{
			if (itemsOnThi.PlacementSlotPlacedOn != 0L)
			{
				ItemManager.Instance.DirtyItemOnItemToItemWaitForFrames.AddUnique(new ItemWithFrameCounter
				{
					Root = itemsOnThi,
					FramesToWait = 2
				});
			}
		}
	}

	public void NotifyChanges()
	{
		if (Item.IsWallItem && Item.WallSectionPlacedOn != null && Item.Hole != null && Item.Hole.WallHole)
		{
			ItemManager.Instance.RefreshWallsInFacadeForItemHoles(Item);
		}
		foreach (ItemObjectFitToRoomHeight child in Item.GetChildren<ItemObjectFitToRoomHeight>())
		{
			ItemManager.Instance.DirtyFitToRooms.Add(child);
		}
		ItemManager.Instance.RefreshFloorsInLotForItemHoles(Item);
		foreach (ItemCubeTransform child2 in Item.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child2);
			ItemManager.Instance.DirtySizes.AddUnique(child2);
		}
		foreach (ItemMeshReference child3 in Item.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child3);
		}
		foreach (ItemObjectRoot itemsOnThi in Item.ItemsOnThis)
		{
			if (itemsOnThi.PlacementSlotPlacedOn == 0L)
			{
				ItemManager.Instance.ItemOnItemInitialize.AddUnique(itemsOnThi);
			}
		}
		foreach (ItemObjectRoot itemsAttachedToThi in Item.ItemsAttachedToThis)
		{
			if (itemsAttachedToThi.ChairSlotPlacedOn == 0L)
			{
				ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
			}
		}
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(Item);
		if (Item.FloorPlacedOn != null)
		{
			ItemManager.Instance.ItemOnFloorInitialize.Add(Item);
		}
		if (Item.WallSectionPlacedOn != null)
		{
			ItemManager.Instance.ItemOnWallInitialize.Add(Item);
		}
	}
}
