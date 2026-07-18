public class DeleteSegmentAction : UndoRedoAction
{
	public SegmentObject Segment;

	public bool RedoOnly;

	public override void Undo()
	{
		if (!RedoOnly)
		{
			SetActiveSegment(isActive: true);
		}
	}

	public override void Redo()
	{
		SetActiveSegment(isActive: false);
	}

	private void SetActiveSegment(bool isActive)
	{
		SegmentManager.Instance.SetSegmentActive(isActive, Segment, base.PlayerIndex);
	}
}
