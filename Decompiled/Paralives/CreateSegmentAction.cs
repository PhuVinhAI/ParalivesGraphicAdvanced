using UnityEngine;

public class CreateSegmentAction : UndoRedoAction
{
	public SegmentObject Segment;

	public override void Undo()
	{
		SetActiveSegment(isActive: false);
	}

	public override void Redo()
	{
		SetActiveSegment(isActive: true);
	}

	private void SetActiveSegment(bool isActive)
	{
		Segment.gameObject.SetActive(isActive);
		NodeObject nodeA = Segment.NodeA;
		NodeObject nodeB = Segment.NodeB;
		nodeA.IsSnappable = isActive;
		nodeB.IsSnappable = isActive;
		if (isActive)
		{
			if (!nodeA.ConnectedSegments.Contains(Segment))
			{
				nodeA.ConnectedSegments.Add(Segment);
			}
			if (!nodeB.ConnectedSegments.Contains(Segment))
			{
				nodeB.ConnectedSegments.Add(Segment);
			}
		}
		else
		{
			nodeA.ConnectedSegments.Remove(Segment);
			nodeB.ConnectedSegments.Remove(Segment);
		}
		if (Segment.SegmentType == SegmentTypes.Wall)
		{
			foreach (SegmentWallSectionObject wallSection in (Segment as SegmentWallObject).WallSections)
			{
				ItemManager.Instance.ItemOnWallInitialize.AddRange(wallSection.ItemsOnThis);
				ItemManager.Instance.DirtyItemOnWall.AddRange(wallSection.ItemsOnThis);
				if (wallSection.gameObject.activeInHierarchy)
				{
					wallSection.gameObject.SetActive(isActive);
				}
			}
		}
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(Segment);
		SegmentManager.Instance.DirtyMeshes.AddUnique(Segment);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(Segment);
	}

	public override void Cleanup()
	{
		bool flag = false;
		bool flag2 = false;
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (!(segmentsInOwnLot == Segment))
			{
				if (segmentsInOwnLot.NodeA == Segment.NodeA || segmentsInOwnLot.NodeB == Segment.NodeA)
				{
					flag = true;
				}
				if (segmentsInOwnLot.NodeA == Segment.NodeB || segmentsInOwnLot.NodeB == Segment.NodeB)
				{
					flag2 = true;
				}
			}
		}
		if (!flag)
		{
			NodeManager.Instance.AllNodes.Remove(Segment.NodeA);
			NodeManager.Instance.RemoveNodeFromLot(Segment.NodeA);
			Object.Destroy(Segment.NodeA.gameObject);
		}
		if (!flag2)
		{
			NodeManager.Instance.AllNodes.Remove(Segment.NodeB);
			NodeManager.Instance.RemoveNodeFromLot(Segment.NodeB);
			Object.Destroy(Segment.NodeB.gameObject);
		}
		SegmentManager.Instance.RemoveSegmentFromLot(Segment);
		SegmentManager.Instance.AllSegments.Remove(Segment);
		SegmentManager.Instance.DestroyOneSegment(Segment);
	}
}
