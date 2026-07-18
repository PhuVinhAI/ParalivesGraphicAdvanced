public class QuitToMainMenuEvent : ParaMessageSystem<MessageQuitToMainMenu>
{
	public override void UpdateMessage(MessageQuitToMainMenu message)
	{
		UI.Get<UIPrompt>().ShowSaveAndQuit(OnSaveAndQuit, OnJustQuit, 0uL, 0uL, 0uL);
	}

	private void OnSaveAndQuit()
	{
		SystemManager.Instance.RegisterMessage(new MessageSaveGame
		{
			ShouldMainMenuAfterwards = true
		});
	}

	private void OnJustQuit()
	{
		SystemManager.Instance.RegisterMessage(new MessageUnloadGame());
	}
}
