using System.Collections.Generic;

public class GenericEnableDisableSegmentAction : UndoRedoAction
{
	public List<SegmentObject> SegmentsEnabled = new List<SegmentObject>();

	public List<SegmentObject> SegmentsDisabled = new List<SegmentObject>();

	public override void Redo()
	{
		foreach (SegmentObject item in SegmentsEnabled)
		{
			item.gameObject.SetActive(value: true);
		}
		foreach (SegmentObject item2 in SegmentsDisabled)
		{
			item2.gameObject.SetActive(value: false);
		}
	}

	public override void Undo()
	{
		foreach (SegmentObject item in SegmentsEnabled)
		{
			item.gameObject.SetActive(value: false);
		}
		foreach (SegmentObject item2 in SegmentsDisabled)
		{
			item2.gameObject.SetActive(value: true);
		}
	}
}
