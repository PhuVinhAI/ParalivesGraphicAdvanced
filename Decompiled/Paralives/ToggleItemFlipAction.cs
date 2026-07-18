public class ToggleItemFlipAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public override void Undo()
	{
		ToggleFlip();
	}

	public override void Redo()
	{
		ToggleFlip();
	}

	private void ToggleFlip()
	{
		Item.IsFlipped = !Item.IsFlipped;
		ItemManager.Instance.DirtyFlips.AddUnique(Item);
		if (Item.IsWallItem && Item.WallSectionPlacedOn != null && Item.Hole != null && Item.Hole.WallHole)
		{
			ItemManager.Instance.RefreshWallsInFacadeForItemHoles(Item);
		}
	}
}
