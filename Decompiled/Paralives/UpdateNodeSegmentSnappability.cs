using System.Collections.Generic;

public class UpdateNodeSegmentSnappability : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.PlayerActionsAreAllowed && player.State == GameStates.PlaceSegment && !player.CatalogueOpened && !BuildModeRefreshManager.IsSnappabilityRefreshed)
		{
			BuildModeRefreshManager.IsSnappabilityRefreshed = true;
			SetSnappableNodesAndSegments(player.CurrentSegmentType);
		}
	}

	private void SetSnappableNodesAndSegments(SegmentTypes segmentType)
	{
		foreach (NodeObject nodesInOwnLot in NodeManager.Instance.GetNodesInOwnLots())
		{
			nodesInOwnLot.IsSnappable = false;
		}
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			segmentsInOwnLot.IsSnappable = false;
			if (segmentsInOwnLot.PlacementPlayer != -1 || segmentsInOwnLot.SegmentType != segmentType)
			{
				continue;
			}
			bool flag = segmentsInOwnLot.gameObject.activeInHierarchy;
			if (flag && segmentType == SegmentTypes.Wall)
			{
				flag = false;
				SegmentWallObject segmentWallObject = segmentsInOwnLot as SegmentWallObject;
				if (segmentWallObject.IsOutline && segmentWallObject.OutlineSection.gameObject.activeInHierarchy)
				{
					flag = true;
				}
				foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
				{
					if (wallSection.DisabledByUser || wallSection.gameObject.activeInHierarchy)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				segmentsInOwnLot.IsSnappable = true;
				segmentsInOwnLot.NodeA.IsSnappable = true;
				segmentsInOwnLot.NodeB.IsSnappable = true;
				if (!segmentsInOwnLot.NodeA.ConnectedSegments.Contains(segmentsInOwnLot))
				{
					segmentsInOwnLot.NodeA.ConnectedSegments.Add(segmentsInOwnLot);
				}
				if (!segmentsInOwnLot.NodeB.ConnectedSegments.Contains(segmentsInOwnLot))
				{
					segmentsInOwnLot.NodeB.ConnectedSegments.Add(segmentsInOwnLot);
				}
			}
		}
		foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
		{
			bool flag2 = true;
			if (zonesInOwnLot.SegmentType == SegmentTypes.Wall)
			{
				List<ZoneWallPlatformObject> platforms = (zonesInOwnLot as ZoneWallObject).Platforms;
				flag2 = false;
				foreach (ZoneWallPlatformObject item in platforms)
				{
					if (item.gameObject.activeInHierarchy)
					{
						flag2 = true;
					}
				}
			}
			if (!flag2)
			{
				continue;
			}
			foreach (ZoneSegment segment in zonesInOwnLot.Segments)
			{
				segment.FirstNode.IsSnappable = true;
				segment.Segment.IsSnappable = true;
			}
		}
	}
}
