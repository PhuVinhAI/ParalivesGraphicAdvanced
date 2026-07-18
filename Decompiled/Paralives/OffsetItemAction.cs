using UnityEngine;

public class OffsetItemAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Vector3 OffsetDifference;

	public override void Undo()
	{
		Item.ItemOffset.Offset -= OffsetDifference;
	}

	public override void Redo()
	{
		Item.ItemOffset.Offset += OffsetDifference;
	}
}
