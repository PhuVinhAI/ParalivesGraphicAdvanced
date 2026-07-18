using UnityEngine;

public class MoveNodeAction : UndoRedoAction
{
	public NodeObject Node;

	public SegmentObject MovedSegment;

	public Vector3 Movement;

	public override void Undo()
	{
		MoveAndResfreshSegment(-Movement);
	}

	public override void Redo()
	{
		MoveAndResfreshSegment(Movement);
	}

	private void MoveAndResfreshSegment(Vector3 movement)
	{
		Node.Position += movement;
		SegmentManager.Instance.RefreshSegments(MovedSegment);
	}
}
