public class SetPlayerMoldingModeEvent : ParaMessageSystem<MessageSetPlayerMoldingMode>
{
	public override void UpdateMessage(MessageSetPlayerMoldingMode message)
	{
		PlayerManager.Instance.Players[message.PlayerIndex].State = GameStates.Molding;
		PlayerManager.Instance.Players[message.PlayerIndex].SelectedMolding = 0uL;
		UI.Get<UIBuildModeCatalog>(message.PlayerIndex).Show();
	}
}
