public class ContinueGameEvent : ParaMessageSystem<MessageContinueGame>
{
	public override void UpdateMessage(MessageContinueGame message)
	{
		SavedGameManager.Instance.LoadGame(SavedGameManager.Instance.GetMostRecentSavedData().GUID);
	}
}
