public class UpdateBulldozerMode : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down && player.State == GameStates.Bulldozer && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			if (player.ItemHovered != null)
			{
				player.ItemBulldozed = player.ItemHovered;
				SystemManager.Instance.RegisterMessage(new MessageDeleteItem
				{
					ItemToDelete = player.ItemHovered,
					PlayerIndex = player.PlayerIndex
				});
			}
			if (player.SegmentHovered != null)
			{
				player.SegmentBulldozed = player.SegmentHovered;
				int segmentSectionIndex = (InputManager.Shift ? player.SegmentSectionHoveredIndex : (-1));
				SystemManager.Instance.RegisterMessage(new MessageDeleteSegment
				{
					SegmentToDelete = player.SegmentHovered,
					PlayerIndex = player.PlayerIndex,
					SegmentSectionIndex = segmentSectionIndex
				});
			}
			if (player.MoldingHovered != null)
			{
				SystemManager.Instance.RegisterMessage(new MessageDeleteMolding
				{
					MoldingToDelete = player.MoldingHovered,
					PlayerIndex = player.PlayerIndex
				});
			}
			if (player.PlatformHovered != null)
			{
				SystemManager.Instance.RegisterMessage(new MessageDeleteFloor
				{
					Platform = player.PlatformHovered,
					PlayerIndex = player.PlayerIndex
				});
			}
		}
	}
}
