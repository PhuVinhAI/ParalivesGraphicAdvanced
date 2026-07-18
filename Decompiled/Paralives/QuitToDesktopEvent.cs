public class QuitToDesktopEvent : ParaMessageSystem<MessageQuitToDesktop>
{
	public override void UpdateMessage(MessageQuitToDesktop message)
	{
		UI.Get<UIPrompt>(message.PlayerIndex).ShowSaveAndQuit(OnSaveAndQuit, OnJustQuit, 0uL, 0uL, 0uL);
	}

	private void OnSaveAndQuit()
	{
		SystemManager.Instance.RegisterMessage(new MessageSaveGame
		{
			ShouldQuitAfterwards = true
		});
	}

	private void OnJustQuit()
	{
		SystemManager.Instance.RegisterMessage(new MessageQuitApplication());
	}
}
