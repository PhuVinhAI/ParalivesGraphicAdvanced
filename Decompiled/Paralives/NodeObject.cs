using System.Collections.Generic;

public class NodeObject : NodeSegmentZoneBaseObject
{
	public SegmentObject NodeEditSplitStartSegment;

	public NodeObject StickToNode;

	public SegmentObject StickToSegment;

	public List<SegmentObject> ConnectedSegments = new List<SegmentObject>();

	public bool IsLeaf;

	public int NbConnectedNonLeaves;
}
