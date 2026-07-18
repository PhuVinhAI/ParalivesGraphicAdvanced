using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CreateAngleSnaps : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		foreach (NodeAngleSnaps nodeAngleSnap in player.NodeAngleSnaps)
		{
			if (nodeAngleSnap == null || nodeAngleSnap.IsInitialized)
			{
				continue;
			}
			nodeAngleSnap.IsInitialized = true;
			NodeObject startNode = nodeAngleSnap.StartNode;
			if (startNode == null)
			{
				continue;
			}
			if (Settings.Get<Gameplay>().UsesWallGrid && nodeAngleSnap.StartNode.ConnectedSegments.Count == 0 && nodeAngleSnap.StartNode.SegmentType != SegmentTypes.LotPerimeter)
			{
				Vector3 vector = MathService.RotatePointAroundPivot(startNode.Position + Vector3.right, startNode.Position, new Vector3(0f, 0f - player.PreviousLotData.GetGridData().Rotation, 0f));
				nodeAngleSnap.AngleSnaps.Add(((vector - startNode.Position).normalized, 0f));
				continue;
			}
			foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
			{
				if (segmentsInOwnLot == null || segmentsInOwnLot.PlacementPlayer != -1 || segmentsInOwnLot.Layer != startNode.Layer)
				{
					continue;
				}
				bool flag = true;
				if (segmentsInOwnLot.SegmentType == SegmentTypes.Wall)
				{
					flag = false;
					List<SegmentWallSectionObject> wallSections = (segmentsInOwnLot as SegmentWallObject).WallSections;
					for (int i = 0; i < wallSections.Count; i++)
					{
						flag = flag || wallSections[i].gameObject.activeInHierarchy;
					}
				}
				if (!flag)
				{
					continue;
				}
				Vector3 position = segmentsInOwnLot.NodeA.Position;
				Vector3 position2 = segmentsInOwnLot.NodeB.Position;
				if (segmentsInOwnLot.IsCurved)
				{
					Vector3 vector2 = position + segmentsInOwnLot.CurveControlPoint;
					if (segmentsInOwnLot.NodeA == startNode)
					{
						Vector3 item = Vector3.Normalize(vector2 - position);
						nodeAngleSnap.AngleSnaps.Add((item, Vector3.Distance(vector2, position)));
					}
					else if (segmentsInOwnLot.NodeB == startNode)
					{
						Vector3 item2 = Vector3.Normalize(vector2 - position2);
						nodeAngleSnap.AngleSnaps.Add((item2, Vector3.Distance(vector2, position2)));
					}
				}
				else
				{
					float item3 = Vector3.Distance(position, position2);
					if (segmentsInOwnLot.NodeA == startNode)
					{
						Vector3 item4 = Vector3.Normalize(position2 - position);
						nodeAngleSnap.AngleSnaps.Add((item4, item3));
					}
					else if (segmentsInOwnLot.NodeB == startNode)
					{
						Vector3 item5 = Vector3.Normalize(position - position2);
						nodeAngleSnap.AngleSnaps.Add((item5, item3));
					}
				}
			}
			if (startNode.NodeEditSplitStartSegment != null)
			{
				SegmentObject nodeEditSplitStartSegment = startNode.NodeEditSplitStartSegment;
				Vector3 position3 = nodeEditSplitStartSegment.NodeA.Position;
				Vector3 position4 = nodeEditSplitStartSegment.NodeB.Position;
				Vector3 position5 = startNode.Position;
				Vector3 value = position4 - position3;
				nodeAngleSnap.AngleSnaps.Add((Vector3.Normalize(value), Vector3.Distance(position4, position5)));
				value = position3 - position4;
				nodeAngleSnap.AngleSnaps.Add((Vector3.Normalize(value), Vector3.Distance(position3, position5)));
			}
		}
	}
}
