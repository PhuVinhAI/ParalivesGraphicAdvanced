public class ChangeItemPictureFitEvent : ParaMessageSystem<MessageChangeItemPictureFit>
{
	public override void UpdateMessage(MessageChangeItemPictureFit message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		bool isFitted = itemSelected.ItemPictures[message.PictureGUID].IsFitted;
		itemSelected.ItemPictures[message.PictureGUID].IsFitted = !isFitted;
		UndoRedoManager.Instance.AddAction(new ToggleItemPictureFitAction
		{
			Item = itemSelected,
			PictureGUID = message.PictureGUID
		}, player.PlayerIndex);
		foreach (ItemObjectPicture child in itemSelected.GetChildren<ItemObjectPicture>())
		{
			if (child.Item.GUID == message.PictureGUID)
			{
				ItemManager.Instance.DirtyFitPictures.AddUnique(child);
			}
		}
		AssetManager.Instance.GetAsset(itemSelected.LotPlacedOnGUID).IsSaveDirty = true;
	}
}
