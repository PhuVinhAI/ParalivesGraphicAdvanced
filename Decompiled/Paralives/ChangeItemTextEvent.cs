public class ChangeItemTextEvent : ParaMessageSystem<MessageChangeItemText>
{
	public override void UpdateMessage(MessageChangeItemText message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		string value = itemSelected.ItemTexts[message.TextGUID].Value;
		itemSelected.ItemTexts[message.TextGUID].Value = message.NewText;
		UndoRedoManager.Instance.AddAction(new ChangeItemTextAction
		{
			Item = itemSelected,
			OldText = value,
			NewText = message.NewText,
			TextGUID = message.TextGUID
		}, player.PlayerIndex);
		foreach (ItemObjectText child in itemSelected.GetChildren<ItemObjectText>())
		{
			if (child.Item.GUID == message.TextGUID)
			{
				ItemManager.Instance.DirtyTexts.AddUnique(child);
			}
		}
	}
}
