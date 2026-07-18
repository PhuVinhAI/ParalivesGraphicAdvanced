public class SetPlayerPipetteModeEvent : ParaMessageSystem<MessageSetPlayerPipetteMode>
{
	public override void UpdateMessage(MessageSetPlayerPipetteMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (!player.IsInIntro)
		{
			if (player.State == GameStates.Pipette)
			{
				player.State = GameStates.BuildMode;
				UI.Get<UITooltipBuildModeCatalogItem>().Hide();
			}
			else
			{
				player.State = GameStates.Pipette;
				player.BuildModeCatalogueBack();
			}
		}
	}
}
