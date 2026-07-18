using System.Collections.Generic;

public class ChangeSegmentsConnectedToNodeAction : UndoRedoAction
{
	public NodeObject Node;

	public List<SegmentObject> SegmentsAdded = new List<SegmentObject>();

	public List<SegmentObject> SegmentsRemoved = new List<SegmentObject>();

	public override void Undo()
	{
		foreach (SegmentObject item in SegmentsAdded)
		{
			Node.ConnectedSegments.Remove(item);
		}
		foreach (SegmentObject item2 in SegmentsRemoved)
		{
			Node.ConnectedSegments.AddUnique(item2);
		}
	}

	public override void Redo()
	{
		foreach (SegmentObject item in SegmentsRemoved)
		{
			Node.ConnectedSegments.Remove(item);
		}
		foreach (SegmentObject item2 in SegmentsAdded)
		{
			Node.ConnectedSegments.AddUnique(item2);
		}
	}
}
