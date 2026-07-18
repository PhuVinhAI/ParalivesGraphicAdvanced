public class ChangeItemPictureEvent : ParaMessageSystem<MessageChangeItemPicture>
{
	public override void UpdateMessage(MessageChangeItemPicture message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		ulong assetPicture = itemSelected.ItemPictures[message.PictureGUID].AssetPicture;
		itemSelected.ItemPictures[message.PictureGUID].AssetPicture = message.PictureAssetGUID;
		UndoRedoManager.Instance.AddAction(new ChangeItemPictureAction
		{
			Item = itemSelected,
			PictureGUID = message.PictureGUID,
			PreviousTextureGUID = assetPicture,
			NewTextureGUID = message.PictureAssetGUID
		}, player.PlayerIndex);
		foreach (ItemObjectPicture child in itemSelected.GetChildren<ItemObjectPicture>())
		{
			if (child.Item.GUID == message.PictureGUID)
			{
				child.HoveredPreviewPicture = 0uL;
				child.AssetPicture = message.PictureAssetGUID;
				ItemManager.Instance.DirtyPictures.AddUnique(child);
			}
		}
		AssetManager.Instance.GetAsset(itemSelected.LotPlacedOnGUID).IsSaveDirty = true;
	}
}
