public class SetPlayerBulldozerModeEvent : ParaMessageSystem<MessageSetPlayerBulldozerMode>
{
	public override void UpdateMessage(MessageSetPlayerBulldozerMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (!player.IsInIntro)
		{
			if (player.State == GameStates.Bulldozer)
			{
				player.State = GameStates.BuildMode;
				UI.Get<UITooltipBuildModeCatalogItem>().Hide();
			}
			else
			{
				player.State = GameStates.Bulldozer;
			}
		}
	}
}
