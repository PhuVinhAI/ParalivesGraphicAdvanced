using Setting;

public class UpdateFenceReplacementMode : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.ReplaceWallWithFence && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down && !(player.SegmentHovered == null) && player.SegmentHovered.SegmentType == SegmentTypes.Wall)
		{
			SegmentWallObject wall = player.SegmentHovered as SegmentWallObject;
			ReplaceWallWithFence(wall, player);
		}
	}

	private void ReplaceWallWithFence(SegmentWallObject wall, Player player)
	{
		if (wall.IsCurved)
		{
			UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CurvedWallToFence"), player.CurrentObjectRaycastWorldPosition);
			return;
		}
		SystemManager.Instance.RegisterMessage(new MessageToggleWallSectionFence
		{
			PlayerIndex = player.PlayerIndex,
			WallToToggle = wall,
			IsFence = true,
			FenceGUID = player.SelectedFence,
			Colors = player.SelectedColors
		});
	}
}
