using UnityEngine;

public class CheckToReplaceSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.SegmentInPlacement == null || player.SegmentInPlacement.IsCurved || !PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || InputManager.ControlOrCommand)
		{
			return;
		}
		SegmentObject segmentInPlacement = player.SegmentInPlacement;
		int num = 0;
		if (segmentInPlacement.SegmentType == SegmentTypes.Wall)
		{
			num = MoneyManager.GetWallCostFromWall(segmentInPlacement as SegmentWallObject);
		}
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (!segmentsInOwnLot.gameObject.activeInHierarchy || segmentsInOwnLot.PlacementPlayer != -1 || segmentsInOwnLot.IsCurved || segmentsInOwnLot.Layer != segmentInPlacement.Layer)
			{
				continue;
			}
			bool num2 = segmentsInOwnLot.NodeA.Position == segmentInPlacement.NodeA.Position && (segmentsInOwnLot.NodeB.Position == segmentInPlacement.NodeB.Position || MathService.GetIsOnSegmentAndClosestPointOnSegment(segmentsInOwnLot.NodeB.Position, segmentInPlacement.NodeA.Position, segmentInPlacement.NodeB.Position).Equals(segmentsInOwnLot.NodeB.Position));
			bool flag = segmentsInOwnLot.NodeB.Position == segmentInPlacement.NodeA.Position && (segmentsInOwnLot.NodeA.Position == segmentInPlacement.NodeB.Position || MathService.GetIsOnSegmentAndClosestPointOnSegment(segmentsInOwnLot.NodeA.Position, segmentInPlacement.NodeA.Position, segmentInPlacement.NodeB.Position).Equals(segmentsInOwnLot.NodeA.Position));
			if (!num2 && !flag)
			{
				continue;
			}
			if (segmentsInOwnLot.SegmentType != SegmentTypes.Wall)
			{
				player.NodeCursor.PositionIllegal = true;
				continue;
			}
			float length = Vector3.Distance(segmentsInOwnLot.NodeA.Position, segmentsInOwnLot.NodeB.Position);
			int num3 = 0;
			bool num4 = segmentsInOwnLot.NodeA.Position == segmentInPlacement.NodeA.Position;
			bool flag2 = segmentsInOwnLot.NodeB.Position == segmentInPlacement.NodeB.Position;
			bool flag3 = !num4 || !flag2;
			foreach (SegmentWallSectionObject wallSection in (segmentsInOwnLot as SegmentWallObject).WallSections)
			{
				if (wallSection.gameObject.activeInHierarchy)
				{
					num3 += wallSection.EndHeight - wallSection.StartHeight;
					ItemManager.Instance.ItemOnWallInitialize.AddRange(wallSection.ItemsOnThis);
					ItemManager.Instance.DirtyCheckIfItemStillOnWall.AddRange(wallSection.ItemsOnThis);
				}
			}
			int wallCost = MoneyManager.GetWallCost(num3, length);
			int moneyChange = wallCost - num;
			MoneyManager.Instance.ChangeMoney(wallCost, 0, "UpdateForPlayer", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Segments\\CheckToReplaceSegment.cs", 53);
			player.SegmentInPlacementIsReplacement = true;
			UndoRedoManager.Instance.AddAction(new ReplaceSegmentAction
			{
				OldSegment = segmentsInOwnLot,
				NewSegment = segmentInPlacement,
				MoneyChange = moneyChange,
				InvertAToB = flag3
			}, player.PlayerIndex);
			segmentsInOwnLot.ReplacingSegment = segmentInPlacement;
			foreach (NodeObject nodesInOwnLot in NodeManager.Instance.GetNodesInOwnLots())
			{
				if (nodesInOwnLot.ConnectedSegments.Contains(segmentsInOwnLot))
				{
					nodesInOwnLot.ConnectedSegments.Remove(segmentsInOwnLot);
				}
			}
			foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
			{
				for (int i = 0; i < zonesInOwnLot.Segments.Count; i++)
				{
					if (zonesInOwnLot.Segments[i].Segment == segmentsInOwnLot)
					{
						zonesInOwnLot.Segments[i].Segment = segmentInPlacement;
						if (flag3)
						{
							zonesInOwnLot.Segments[i].FromAToB = !zonesInOwnLot.Segments[i].FromAToB;
						}
					}
				}
			}
			segmentsInOwnLot.NodeA.IsSnappable = false;
			segmentsInOwnLot.NodeB.IsSnappable = false;
			segmentsInOwnLot.IsSnappable = false;
			segmentsInOwnLot.gameObject.SetActive(value: false);
		}
	}
}
