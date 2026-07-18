using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdatePaintMode : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.Painting || InputManager.Instance.IsPointerOverUI(player.PlayerIndex) || !PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down)
		{
			return;
		}
		int playerIndex = player.PlayerIndex;
		if (player.SegmentSideHovered != null && !player.SegmentSideHovered.WallSection.IsFence && player.SegmentSideHovered.WallSection.Wall.SegmentType == SegmentTypes.Wall && player.PaintCategory == PaintCategory.Walls)
		{
			PaintWall(player, playerIndex, (!InputManager.Shift) ? player.PaintMode : ((player.PaintMode == PaintMode.Segment) ? PaintMode.Room : PaintMode.Segment));
		}
		if (player.PlatformHovered != null)
		{
			if (player.PaintCategory == PaintCategory.Ceilings)
			{
				PaintCeilings(player, playerIndex);
			}
			else if (player.PaintCategory == PaintCategory.Floors)
			{
				PaintFloor(player, playerIndex);
			}
		}
		if (player.ItemHovered != null)
		{
			PaintItem(player);
		}
		if ((!(player.SegmentSideHovered != null) || player.SegmentSideHovered.WallSection.Wall.SegmentType != SegmentTypes.Wall || player.SegmentSideHovered.WallSection.IsFence || player.PaintCategory != PaintCategory.Walls) && (!(player.PlatformHovered != null) || (player.PaintCategory != PaintCategory.Ceilings && player.PaintCategory != PaintCategory.Floors)) && !(player.ItemHovered != null))
		{
			return;
		}
		Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(player.SelectedSurface);
		if (surfaceByGUID != null)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(surfaceByGUID.BuildModeTags[0]);
			if (tagByGUID != null && tagByGUID.AudioForPainting != 0L)
			{
				tagByGUID.AudioForPainting.Play();
			}
			else
			{
				Settings.Get<Audio>().BuildMode.AudioPaint.Play();
			}
		}
	}

	private void PaintWall(Player player, int playerIndex, PaintMode paintMode)
	{
		Color[] selectedColors = player.SelectedColors;
		if (selectedColors == null)
		{
			return;
		}
		int actionID = UndoRedoManager.Instance.GenerateID(playerIndex);
		SegmentWallSectionRenderer segmentSideHovered = player.SegmentSideHovered;
		if (segmentSideHovered.WallSide == WallVerticalSectionPartSides.Top)
		{
			return;
		}
		List<SegmentWallSectionRenderer> list = new List<SegmentWallSectionRenderer>();
		if (paintMode == PaintMode.Segment)
		{
			list.Add(segmentSideHovered);
		}
		else
		{
			list = ZoneManager.Instance.GetRoomFromWallSection(segmentSideHovered);
		}
		foreach (SegmentWallSectionRenderer item in list)
		{
			UndoRedoManager.Instance.AddAction(new ChangeWallColorAction
			{
				WallSection = item.WallSection,
				OldColors = ((item.WallSide == WallVerticalSectionPartSides.SideA) ? item.WallSection.ColorsSideA : item.WallSection.ColorsSideB),
				NewColors = selectedColors,
				OldSurfaceGUID = ((item.WallSide == WallVerticalSectionPartSides.SideA) ? item.WallSection.SurfaceSideAGUID : item.WallSection.SurfaceSideBGUID),
				NewSurfaceGUID = player.SelectedSurface,
				Side = item.WallSide,
				Nodes = new List<NodeObject>
				{
					item.WallSection.Wall.NodeA,
					item.WallSection.Wall.NodeB
				},
				Height = item.WallSection.StartHeight,
				ActionID = actionID
			}, playerIndex);
			if (item.WallSide == WallVerticalSectionPartSides.SideA)
			{
				item.WallSection.SurfaceSideAGUID = player.SelectedSurface;
				item.WallSection.ColorsSideA = selectedColors;
			}
			else
			{
				item.WallSection.SurfaceSideBGUID = player.SelectedSurface;
				item.WallSection.ColorsSideB = selectedColors;
			}
			SegmentManager.Instance.DirtyMaterials.AddUnique(item.WallSection.Wall);
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(item.WallSection.Wall.LotPlacedOnGUID);
		}
	}

	private void PaintFloor(Player player, int playerIndex)
	{
		PaintPlatform(player, playerIndex, paintCeillings: false);
	}

	private void PaintCeilings(Player player, int playerIndex)
	{
		PaintPlatform(player, playerIndex, paintCeillings: true);
	}

	private void PaintPlatform(Player player, int playerIndex, bool paintCeillings)
	{
		Color[] selectedColors = player.SelectedColors;
		if (selectedColors == null)
		{
			return;
		}
		ZoneWallPlatformObject platformHovered = player.PlatformHovered;
		if (paintCeillings != player.PlatformHoveredIsUnderside)
		{
			return;
		}
		List<NodeObject> list = new List<NodeObject>();
		foreach (ZoneSegment segment in platformHovered.WallZone.Segments)
		{
			list.Add(segment.FirstNode);
		}
		UndoRedoManager.Instance.AddAction(new ChangePlatformColorAction
		{
			Platform = platformHovered,
			OldColors = platformHovered.Colors,
			NewColors = selectedColors,
			OldSurfaceGUID = platformHovered.SurfaceGUID,
			NewSurfaceGUID = player.SelectedSurface,
			Nodes = list,
			Height = platformHovered.Height,
			OldTimeEdited = platformHovered.WallZone.LastTimeEdited,
			NewTimeEdited = ParaTime.TotalMinutes
		}, playerIndex);
		platformHovered.SurfaceGUID = player.SelectedSurface;
		platformHovered.Colors = selectedColors;
		ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(platformHovered);
		platformHovered.WallZone.LastTimeEdited = ParaTime.TotalMinutes;
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(platformHovered.WallZone.LotPlacedOnGUID);
	}

	private void PaintItem(Player player)
	{
		if (player.SelectedColors == null || player.ItemHovered == null || player.RaycastHitCollider == null)
		{
			return;
		}
		int colorZoneIndexFromTriangleIndex = SwatchManager.Instance.GetColorZoneIndexFromTriangleIndex(player.RaycastHitCollider, player.RaycastHitTriangleIndex);
		if (colorZoneIndexFromTriangleIndex == -1)
		{
			return;
		}
		Color[] colors = player.ItemHovered.Colors;
		ulong[] surfaceOverrides = player.ItemHovered.SurfaceOverrides;
		Color[] array = player.ItemHovered.Colors.Copy();
		ulong[] array2 = player.ItemHovered.SurfaceOverrides.Copy();
		array[colorZoneIndexFromTriangleIndex] = player.SelectedColors[0];
		array2[colorZoneIndexFromTriangleIndex] = player.SelectedSurface;
		UndoRedoManager.Instance.AddAction(new ChangeItemColorAction
		{
			Item = player.ItemHovered,
			OldColors = colors,
			NewColors = array,
			OldSurfaceOverride = surfaceOverrides,
			NewSurfaceOverride = array2
		}, player.PlayerIndex);
		player.ItemHovered.Colors = array;
		player.ItemHovered.SurfaceOverrides = array2;
		foreach (ItemMeshReference child in player.ItemHovered.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.AddUnique(child);
		}
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(player.ItemHovered.LotPlacedOnGUID);
	}
}
