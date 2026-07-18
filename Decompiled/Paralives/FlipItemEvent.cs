public class FlipItemEvent : ParaMessageSystem<MessageFlipItem>
{
	public override void UpdateMessage(MessageFlipItem message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (!(itemSelected == null))
		{
			itemSelected.IsFlipped = !itemSelected.IsFlipped;
			ItemManager.Instance.DirtyFlips.AddUnique(itemSelected);
			if (itemSelected.IsWallItem && itemSelected.WallSectionPlacedOn != null && itemSelected.Hole != null && itemSelected.Hole.WallHole)
			{
				ItemManager.Instance.RefreshWallsInFacadeForItemHoles(itemSelected);
			}
			UndoRedoManager.Instance.AddAction(new ToggleItemFlipAction
			{
				Item = itemSelected
			}, player.PlayerIndex);
		}
	}
}
