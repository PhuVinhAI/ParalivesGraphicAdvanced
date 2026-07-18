using Setting;
using UnityEngine;

public class EndScaleItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up || player.ItemInScale == null || player.ItemInScale.Item == null)
		{
			return;
		}
		ItemObjectRoot item = player.ItemInScale.Item;
		if (item.IsPositionIllegal)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_MustStayOnLot"), item.CubeTransform.LocalPosition);
			return;
		}
		Transform transform = item.transform;
		ScaleItemAction scaleItemAction = new ScaleItemAction
		{
			ScaleDiff = transform.localScale - player.ItemInScale.OriginalItemScale,
			Item = item
		};
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(player.ItemInScale.Item);
		ItemHole hole = item.Hole;
		if (item.IsWallItem && hole != null && hole.WallHole)
		{
			SegmentManager.Instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
		}
		ItemManager.Instance.RefreshFloorsInLotForItemHoles(item);
		scaleItemAction.PreviousChairSlots = player.ItemInScale.ChairSlots;
		scaleItemAction.PreviousPlacementSlots = player.ItemInScale.PlacementSlots;
		item.ResetChairSlots();
		item.ResetItemPlacementSlots();
		foreach (ItemObjectChairSlot value in item.ItemChairSlots.Values)
		{
			if (value != null && value.isActiveAndEnabled)
			{
				scaleItemAction.NewChairSlots.Add(value);
			}
		}
		foreach (ItemObjectPlacementSlot value2 in item.ItemPlacementSlots.Values)
		{
			if (value2 != null && value2.isActiveAndEnabled)
			{
				scaleItemAction.NewPlacementSlots.Add(value2);
			}
		}
		UndoRedoManager.Instance.AddAction(scaleItemAction, player.PlayerIndex);
		player.ItemInScale = null;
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
						ItemToDelete = itemsOnThi
					});
				}
				else
				{
					ItemManager.Instance.ItemOnItemInitialize.AddUnique(itemsOnThi);
				}
			}
		}
		ItemManager.Instance.CheckItemOnItemSizes.Clear();
		player.IsDoingCancelableAction = false;
		if (item.FloorPlacedOn != null)
		{
			ItemManager.Instance.ItemOnFloorInitialize.Add(item);
		}
		if (item.WallSectionPlacedOn != null)
		{
			ItemManager.Instance.ItemOnWallInitialize.Add(item);
		}
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(item.LotPlacedOnGUID);
	}
}
