public class ChangeItemPicturePreviewEvent : ParaMessageSystem<MessageChangeItemPicturePreview>
{
	public override void UpdateMessage(MessageChangeItemPicturePreview message)
	{
		ItemObjectRoot itemSelected = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		foreach (ItemObjectPicture child in itemSelected.GetChildren<ItemObjectPicture>())
		{
			child.HoveredPreviewPicture = message.PreviewPictureGUID;
			ItemManager.Instance.DirtyPictures.AddUnique(child);
		}
	}
}
