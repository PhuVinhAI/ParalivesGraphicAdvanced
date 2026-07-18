public class LoadGameEvent : ParaMessageSystem<MessageLoadGame>
{
	public override void UpdateMessage(MessageLoadGame message)
	{
		GameLoadingManager.Instance.CreateRequest(message.SaveGameGUID, message.OnGameLoaded, message.ShowTutorial, message.FromNewGame);
	}
}
