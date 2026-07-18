public class ChangeNodesOfSegmentAction : UndoRedoAction
{
	public SegmentObject Segment;

	public NodeObject OldNodeA;

	public NodeObject OldNodeB;

	public NodeObject NewNodeA;

	public NodeObject NewNodeB;

	public override void Undo()
	{
		if (OldNodeA != null)
		{
			Segment.NodeA = OldNodeA;
		}
		if (OldNodeB != null)
		{
			Segment.NodeB = OldNodeB;
		}
	}

	public override void Redo()
	{
		if (NewNodeA != null)
		{
			Segment.NodeA = NewNodeA;
		}
		if (NewNodeB != null)
		{
			Segment.NodeB = NewNodeB;
		}
	}
}
