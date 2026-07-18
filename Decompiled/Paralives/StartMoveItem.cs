using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class StartMoveItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemStartingPlacement == null)
		{
			return;
		}
		ItemObjectRoot itemStartingPlacement = player.ItemStartingPlacement;
		if (itemStartingPlacement.IsWallItem)
		{
			SegmentManager.Instance.ToggleDisabledVisibleColliders(visible: false);
			PlayerManager.Instance.SetTempVisibility(itemStartingPlacement);
		}
		ItemCubeTransform cubeTransform = itemStartingPlacement.CubeTransform;
		Transform transform = itemStartingPlacement.transform;
		Quaternion rotation = transform.rotation;
		UIBuildModeCancelMoveItem uIBuildModeCancelMoveItem = UI.Get<UIBuildModeCancelMoveItem>(player.PlayerIndex);
		uIBuildModeCancelMoveItem.Init(itemStartingPlacement);
		uIBuildModeCancelMoveItem.Show();
		Vector3 zero = Vector3.zero;
		Vector3 vector = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.WorldToScreenPoint(transform.position);
		Mouse.current.WarpCursorPosition(vector);
		itemStartingPlacement.ToggleColliders(enabled: false);
		itemStartingPlacement.SetNavmeshModifierImpact(PathfindingImpact.None);
		List<NodeObject> oldWallNodes = ((itemStartingPlacement.WallSectionPlacedOn == null) ? null : new List<NodeObject>
		{
			itemStartingPlacement.WallSectionPlacedOn.Wall.NodeA,
			itemStartingPlacement.WallSectionPlacedOn.Wall.NodeB
		});
		int oldWallHeight = ((!(itemStartingPlacement.WallSectionPlacedOn == null)) ? itemStartingPlacement.WallSectionPlacedOn.StartHeight : 0);
		MoveItemAction originalMoveItemAction = new MoveItemAction
		{
			Item = itemStartingPlacement,
			OldFloorPlacedOn = itemStartingPlacement.FloorPlacedOn,
			OldPlacedOnTerrain = itemStartingPlacement.PlacedOnTerrain,
			OldItemPlacedOn = itemStartingPlacement.ItemPlacedOn,
			OldItemAttachedTo = itemStartingPlacement.ItemAttachedTo,
			OldSnappedSegment = itemStartingPlacement.SegmentSnappedTo,
			OldWall = itemStartingPlacement.WallSectionPlacedOn,
			OldWallNodes = oldWallNodes,
			OldWallHeight = oldWallHeight,
			OldPlacementSlot = itemStartingPlacement.PlacementSlotPlacedOn,
			OldChairSlot = itemStartingPlacement.ChairSlotPlacedOn
		};
		player.ItemInPlacement = new ItemObjectInPlacement
		{
			IsNewItem = false,
			OriginalMoveItemAction = originalMoveItemAction,
			NeedToConsumeAMouseUp = !itemStartingPlacement.MovedItemFromUISelected,
			Item = player.ItemStartingPlacement,
			OriginalPosition = cubeTransform.LocalPosition,
			OriginalRotation = rotation,
			LocalMouseOffset = zero,
			OriginalMouseOffset = zero,
			CursorTeleported = true,
			CursorTeleportPosition = vector
		};
		itemStartingPlacement.MovedItemFromUISelected = false;
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(itemStartingPlacement.GetWorldBoundingBox());
		if (itemStartingPlacement.IsWallItem && itemStartingPlacement.PlacementSlotPlacedOn != 0L)
		{
			if (itemStartingPlacement.ItemPlacedOn != null && itemStartingPlacement.ItemPlacedOn.ItemPlacementSlots.ContainsKey(itemStartingPlacement.PlacementSlotPlacedOn))
			{
				itemStartingPlacement.ItemPlacedOn.ItemPlacementSlots[itemStartingPlacement.PlacementSlotPlacedOn].ItemOnInstanceID = -1;
			}
			itemStartingPlacement.PlacementSlotPlacedOn = 0uL;
		}
		itemStartingPlacement.PlacedOnTerrain = false;
		if (itemStartingPlacement.ItemPlacedOn != null)
		{
			itemStartingPlacement.PlacedOnData = null;
			itemStartingPlacement.ItemPlacedOn.ItemsOnThis.Remove(itemStartingPlacement);
			itemStartingPlacement.ItemPlacedOn = null;
		}
		if (itemStartingPlacement.WallSectionPlacedOn != null)
		{
			if (itemStartingPlacement.Hole != null && itemStartingPlacement.Hole.WallHole && !itemStartingPlacement.WallSectionPlacedOn.IsFence)
			{
				SegmentManager.Instance.DirtyMeshes.AddUnique(itemStartingPlacement.WallSectionPlacedOn.Wall);
			}
			itemStartingPlacement.WallSectionPlacedOn.ItemsOnThis.Remove(itemStartingPlacement);
			itemStartingPlacement.WallSectionPlacedOn = null;
		}
		if (itemStartingPlacement.FloorPlacedOn != null)
		{
			ItemManager.Instance.RefreshFloorsInLotForItemHoles(itemStartingPlacement);
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(itemStartingPlacement.FloorPlacedOn.WallZone);
			itemStartingPlacement.FloorPlacedOn.ItemsOnThis.Remove(itemStartingPlacement);
			itemStartingPlacement.FloorPlacedOn = null;
		}
		if (player.ItemStartingPlacement.ItemOffset != null)
		{
			player.ItemStartingPlacement.ItemOffset.OriginalOffset = player.ItemStartingPlacement.ItemOffset.Offset;
		}
		if (player.ItemStartingPlacement.IsCeilingItem)
		{
			player.ItemStartingPlacement.UsesCeilingRaycast = true;
		}
		player.ItemStartingPlacement = null;
		itemStartingPlacement.PreviousLotPlacedOnGUID = itemStartingPlacement.LotPlacedOnGUID;
	}
}
