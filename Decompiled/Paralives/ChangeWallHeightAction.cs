using System.Collections.Generic;
using UnityEngine;

public class ChangeWallHeightAction : UndoRedoAction
{
	public SegmentWallObject Wall;

	public int Difference;

	public override void Undo()
	{
		SetWallHeight(-Difference);
	}

	public override void Redo()
	{
		SetWallHeight(Difference);
	}

	private void SetWallHeight(int difference)
	{
		int layer = Wall.Layer;
		int cluster = Wall.Cluster;
		int wallHeight = WallHeightManager.Instance.GetWallHeight(Wall.LotPlacedOnGUID, cluster, layer);
		int num = wallHeight;
		wallHeight += difference;
		WallHeightManager.Instance.SetWallHeight(Wall.LotPlacedOnGUID, cluster, layer, wallHeight);
		List<ItemObjectRoot> lotItems = ItemManager.Instance.GetLotItems(Wall.LotPlacedOnGUID);
		ItemManager.Instance.CheckStairs(lotItems, Wall);
		List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(Wall.LotPlacedOnGUID);
		SegmentManager.Instance.ChangedWallHeightWaitFrames = 2;
		foreach (SegmentObject item in lotSegments)
		{
			if (item.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			ItemManager.Instance.CheckStairs(lotItems, item);
			SegmentWallObject segmentWallObject = item as SegmentWallObject;
			if (segmentWallObject.Cluster != cluster)
			{
				continue;
			}
			SegmentManager.Instance.DirtyMeshes.AddUnique(segmentWallObject);
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
				{
					ItemManager.Instance.DirtyItemOnWallCheckNextFrame.Add(itemsOnThi);
				}
			}
			if (segmentWallObject.Layer != layer)
			{
				continue;
			}
			segmentWallObject.Height = wallHeight;
			foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
			{
				if (wallSection2.EndHeight == num)
				{
					wallSection2.EndHeight = wallHeight;
				}
			}
		}
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Wall);
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(Wall.LotPlacedOnGUID))
		{
			if (lotZone.IsGlobal || lotZone.Cluster != Wall.Cluster || lotZone.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (lotZone as ZoneWallObject).Platforms)
			{
				ZoneManager.Instance.DirtyPlatformsMustDirtyLot = true;
				ZoneManager.Instance.DirtyPlatformMeshes.AddUnique(platform);
				foreach (ItemObjectRoot itemsOnThi2 in platform.ItemsOnThis)
				{
					List<Object> children = itemsOnThi2.GetChildren<ItemObjectFitToRoomHeight>();
					if (children.Count > 0)
					{
						ItemManager.Instance.DirtyFitToRooms.Add((ItemObjectFitToRoomHeight)children[0]);
					}
				}
			}
		}
	}
}
