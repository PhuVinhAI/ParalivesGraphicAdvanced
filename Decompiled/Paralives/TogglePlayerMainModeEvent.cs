using Setting;

public class TogglePlayerMainModeEvent : ParaMessageSystem<MessageTogglePlayerMainMode>
{
	public override void UpdateMessage(MessageTogglePlayerMainMode message)
	{
		switch (PlayerManager.Instance.Players[message.PlayerIndex].State)
		{
		case GameStates.CharacterCreator:
			break;
		case GameStates.LiveMode:
			SystemManager.Instance.RegisterMessage(new MessageSetPlayerBuildMode
			{
				PlayerIndex = message.PlayerIndex
			});
			Settings.Get<Audio>().BuildMode.AudioEnterBuildMode.Play();
			break;
		default:
			SystemManager.Instance.RegisterMessage(new MessageSetPlayerLiveMode
			{
				PlayerIndex = message.PlayerIndex
			});
			break;
		}
	}
}
