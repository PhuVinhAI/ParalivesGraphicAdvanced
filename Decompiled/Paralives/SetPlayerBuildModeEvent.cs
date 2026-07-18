public class SetPlayerBuildModeEvent : ParaMessageSystem<MessageSetPlayerBuildMode>
{
	public override void UpdateMessage(MessageSetPlayerBuildMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (player.CanGoToBuildMode() && player.State != GameStates.BuildMode)
		{
			player.State = GameStates.BuildMode;
			SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex));
			UICharacters orNull = UI.GetOrNull<UICharacters>(message.PlayerIndex);
			if (orNull != null)
			{
				orNull.SetTutorialBuildModeOverlay(isVisible: false);
			}
		}
	}
}
