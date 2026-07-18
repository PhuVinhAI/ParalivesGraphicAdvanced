public class SetPlayerPaintingModeEvent : ParaMessageSystem<MessageSetPlayerPaintingMode>
{
	public override void UpdateMessage(MessageSetPlayerPaintingMode message)
	{
		PlayerManager.Instance.Players[message.PlayerIndex].State = GameStates.Painting;
	}
}
