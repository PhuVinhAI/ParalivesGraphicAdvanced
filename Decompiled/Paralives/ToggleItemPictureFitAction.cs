public class ToggleItemPictureFitAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public ulong PictureGUID;

	public override void Undo()
	{
		ToggleIsFitted();
	}

	public override void Redo()
	{
		ToggleIsFitted();
	}

	private void ToggleIsFitted()
	{
		Item.ItemPictures[PictureGUID].IsFitted = !Item.ItemPictures[PictureGUID].IsFitted;
		foreach (ItemObjectPicture child in Item.GetChildren<ItemObjectPicture>())
		{
			if (child.Item.GUID == PictureGUID)
			{
				ItemManager.Instance.DirtyFitPictures.AddUnique(child);
			}
		}
	}
}
