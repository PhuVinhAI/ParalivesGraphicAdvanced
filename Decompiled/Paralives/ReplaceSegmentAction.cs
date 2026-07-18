public class ReplaceSegmentAction : UndoRedoAction
{
	public SegmentObject NewSegment;

	public SegmentObject OldSegment;

	public bool InvertAToB;

	public override void Undo()
	{
		OldSegment.ReplacingSegment = null;
		SetActiveSegment(NewSegment, isActive: false);
		SetActiveSegment(OldSegment, isActive: true);
		SetZones(NewSegment, OldSegment);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(OldSegment);
	}

	public override void Redo()
	{
		OldSegment.ReplacingSegment = NewSegment;
		SetActiveSegment(OldSegment, isActive: false);
		SetActiveSegment(NewSegment, isActive: true);
		SetZones(OldSegment, NewSegment);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(NewSegment);
	}

	private void SetActiveSegment(SegmentObject segment, bool isActive)
	{
		segment.gameObject.SetActive(isActive);
		segment.NodeA.IsSnappable = isActive;
		segment.NodeB.IsSnappable = isActive;
		if (segment.SegmentType == SegmentTypes.Wall)
		{
			foreach (SegmentWallSectionObject wallSection in (segment as SegmentWallObject).WallSections)
			{
				ItemManager.Instance.DirtyItemOnWall.AddRange(wallSection.ItemsOnThis);
				wallSection.gameObject.SetActive(isActive && !wallSection.DisabledByUser);
			}
		}
		SegmentManager.Instance.DirtyMeshes.AddUnique(OldSegment);
		SegmentManager.Instance.DirtyMeshes.AddUnique(NewSegment);
	}

	private void SetZones(SegmentObject oldSegment, SegmentObject newSegment)
	{
		foreach (NodeObject nodesInOwnLot in NodeManager.Instance.GetNodesInOwnLots())
		{
			if (nodesInOwnLot.ConnectedSegments.Contains(oldSegment))
			{
				nodesInOwnLot.ConnectedSegments.Remove(oldSegment);
				if (!nodesInOwnLot.ConnectedSegments.Contains(newSegment))
				{
					nodesInOwnLot.ConnectedSegments.Add(newSegment);
				}
			}
		}
		foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
		{
			for (int i = 0; i < zonesInOwnLot.Segments.Count; i++)
			{
				if (zonesInOwnLot.Segments[i].Segment == oldSegment)
				{
					zonesInOwnLot.Segments[i].Segment = newSegment;
					if (InvertAToB)
					{
						zonesInOwnLot.Segments[i].FromAToB = !zonesInOwnLot.Segments[i].FromAToB;
					}
				}
			}
		}
	}

	public override void Cleanup()
	{
		SegmentManager.Instance.AllSegments.Remove(NewSegment);
		SegmentManager.Instance.DestroyOneSegment(NewSegment);
		SegmentManager.Instance.RemoveSegmentFromLot(NewSegment);
	}
}
