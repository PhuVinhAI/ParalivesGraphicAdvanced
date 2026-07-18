public class ChangeItemPictureAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public ulong PictureGUID;

	public ulong PreviousTextureGUID;

	public ulong NewTextureGUID;

	public override void Undo()
	{
		SetTexture(PreviousTextureGUID);
	}

	public override void Redo()
	{
		SetTexture(NewTextureGUID);
	}

	private void SetTexture(ulong textureGUID)
	{
		Item.ItemPictures[PictureGUID].AssetPicture = textureGUID;
		foreach (ItemObjectPicture child in Item.GetChildren<ItemObjectPicture>())
		{
			ItemManager.Instance.DirtyPictures.AddUnique(child);
		}
	}
}
