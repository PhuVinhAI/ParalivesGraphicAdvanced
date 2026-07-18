using System.Collections.Generic;
using UnityEngine;

public class ScaleItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Vector3 ScaleDiff;

	public List<ItemObjectChairSlot> PreviousChairSlots = new List<ItemObjectChairSlot>();

	public List<ItemObjectPlacementSlot> PreviousPlacementSlots = new List<ItemObjectPlacementSlot>();

	public List<ItemObjectChairSlot> NewChairSlots = new List<ItemObjectChairSlot>();

	public List<ItemObjectPlacementSlot> NewPlacementSlots = new List<ItemObjectPlacementSlot>();

	public override void Undo()
	{
		SetScale(-ScaleDiff);
		RefreshSlots(PreviousChairSlots, PreviousPlacementSlots);
	}

	public override void Redo()
	{
		SetScale(ScaleDiff);
		RefreshSlots(NewChairSlots, NewPlacementSlots);
	}

	private void SetScale(Vector3 scaleDiff)
	{
		Item.CubeTransform.LocalScale += scaleDiff;
		foreach (ItemCubeTransform child in Item.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
			ItemManager.Instance.DirtySizes.AddUnique(child);
		}
		foreach (ItemMeshReference child2 in Item.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child2);
		}
		foreach (ItemObjectRoot itemsOnThi in Item.ItemsOnThis)
		{
			if (itemsOnThi.PlacementSlotPlacedOn == 0L)
			{
				ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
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
		ItemHole hole = Item.Hole;
		if (Item.IsWallItem && hole != null && hole.WallHole)
		{
			ItemManager.Instance.RefreshWallsInFacadeForItemHoles(Item);
		}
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
				if (!(itemByInstanceID == null))
				{
					itemByInstanceID.ChairSlotPlacedOn = chairSlot.GUID;
					itemByInstanceID.ItemAttachedTo = Item;
					Item.ItemsAttachedToThis.AddUnique(itemByInstanceID);
				}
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
				itemByInstanceID2.PlacementSlotPlacedOn = placementSlot.GUID;
				itemByInstanceID2.ItemPlacedOn = Item;
				Item.ItemsOnThis.AddUnique(itemByInstanceID2);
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
}
