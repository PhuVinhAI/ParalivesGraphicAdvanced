using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EndResizeItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up || player.ItemInResize == null || player.ItemInResize.Item == null)
		{
			return;
		}
		ItemObjectRoot item = player.ItemInResize.Item;
		if (item.IsPositionIllegal)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_MustStayOnLot"), item.CubeTransform.LocalPosition);
			return;
		}
		ResizeItemAction resizeItemAction = new ResizeItemAction
		{
			Item = item,
			SizeDiff = item.CubeTransform.Size - player.ItemInResize.OriginalItemSize,
			MoveDiff = item.CubeTransform.LocalPosition - player.ItemInResize.OriginalPosition
		};
		if (item.WallSectionPlacedOn != null)
		{
			GameObject gameObject = ItemManager.Instance.FindNewSegmentWallItemPlacedOn(item);
			if (gameObject != null)
			{
				resizeItemAction.PreviousWallSection = item.WallSectionPlacedOn;
				resizeItemAction.NewWallSection = gameObject.GetComponent<SegmentWallSectionRenderer>().WallSection;
				resizeItemAction.PreviousWallSection.ItemsOnThis.Remove(item);
				resizeItemAction.NewWallSection.ItemsOnThis.AddUnique(item);
				item.WallSectionPlacedOn = resizeItemAction.NewWallSection;
				item.PlacedOnData = null;
				ItemManager.Instance.ItemOnWallInitialize.AddUnique(item);
				if (item.Hole != null && item.Hole.WallHole)
				{
					SegmentManager.Instance.DirtyMeshes.AddUnique(resizeItemAction.NewWallSection.Wall);
				}
				resizeItemAction.PreviousSectionHeight = resizeItemAction.PreviousWallSection.StartHeight;
				resizeItemAction.NewSectionHeight = resizeItemAction.NewWallSection.StartHeight;
				resizeItemAction.PreviousSectionNodes = new List<NodeObject>
				{
					resizeItemAction.PreviousWallSection.Wall.NodeA,
					resizeItemAction.PreviousWallSection.Wall.NodeB
				};
				resizeItemAction.NewSectionNodes = new List<NodeObject>
				{
					resizeItemAction.NewWallSection.Wall.NodeA,
					resizeItemAction.NewWallSection.Wall.NodeB
				};
			}
		}
		resizeItemAction.PreviousChairSlots = player.ItemInResize.ChairSlots;
		resizeItemAction.PreviousPlacementSlots = player.ItemInResize.PlacementSlots;
		item.ResetChairSlots();
		item.ResetItemPlacementSlots();
		foreach (ItemObjectChairSlot value in item.ItemChairSlots.Values)
		{
			if (value != null && value.isActiveAndEnabled)
			{
				resizeItemAction.NewChairSlots.Add(value);
			}
		}
		foreach (ItemObjectPlacementSlot value2 in item.ItemPlacementSlots.Values)
		{
			if (value2 != null && value2.isActiveAndEnabled)
			{
				resizeItemAction.NewPlacementSlots.Add(value2);
			}
		}
		UndoRedoManager.Instance.AddAction(resizeItemAction, player.PlayerIndex);
		resizeItemAction.NotifyChanges();
		ItemHole hole = item.Hole;
		if (item.IsWallItem && hole != null && hole.WallHole && item.WallSectionPlacedOn != null)
		{
			SegmentManager.Instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
		}
		ItemManager.Instance.RefreshFloorsInLotForItemHoles(item);
		player.ItemInResize = null;
		player.ItemSnapLines.Clear();
		player.ItemAlignmentLines.Clear();
		foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
		{
			if (ItemManager.Instance.CheckItemOnItemSizes.Contains(itemsOnThi))
			{
				if (itemsOnThi.IsPositionIllegal)
				{
					player.ItemSelected = null;
					SystemManager.Instance.RegisterMessage(new MessageDeleteItem
					{
						CombineWithLastUndoRedo = true,
						ItemToDelete = itemsOnThi,
						PlayerIndex = player.PlayerIndex
					});
				}
				else
				{
					ItemManager.Instance.ItemOnItemInitialize.AddUnique(itemsOnThi);
				}
			}
		}
		ItemManager.Instance.CheckItemOnItemSizes.Clear();
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(item.LotPlacedOnGUID);
		player.IsDoingCancelableAction = false;
		foreach (ItemMeshDeformation child in item.GetChildren<ItemMeshDeformation>())
		{
			ItemManager.Instance.DirtyMeshDeformations.Add(child);
		}
		if (item.FloorPlacedOn != null)
		{
			ItemManager.Instance.ItemOnFloorInitialize.Add(item);
		}
		if (item.WallSectionPlacedOn != null)
		{
			ItemManager.Instance.ItemOnWallInitialize.Add(item);
		}
	}
}
