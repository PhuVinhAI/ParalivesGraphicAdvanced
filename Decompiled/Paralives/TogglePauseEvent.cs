using Setting;

public class TogglePauseEvent : ParaMessageSystem<MessageTogglePause>
{
	public override void UpdateMessage(MessageTogglePause message)
	{
		ParaTime.IsPausedByPlayer = !ParaTime.IsPausedByPlayer;
		if (ParaTime.IsPausedByPlayer)
		{
			Settings.Get<Audio>().TimeAndCamera.AudioTimePause.Play();
		}
		else
		{
			Settings.Get<Audio>().TimeAndCamera.AudioTimePlay.Play();
		}
	}
}
