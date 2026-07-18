public class SetPlayerLiveModeEvent : ParaMessageSystem<MessageSetPlayerLiveMode>
{
	public override void UpdateMessage(MessageSetPlayerLiveMode message)
	{
		PlayerManager.Instance.Players[message.PlayerIndex].BuildModeCatalogueBack();
		UndoRedoManager.Instance.ClearStack(message.PlayerIndex);
		PlayerManager.Instance.Players[message.PlayerIndex].State = GameStates.LiveMode;
		SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex));
		if (!PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			LotManager.Instance.ResetOwnedLotData();
		}
	}
}
