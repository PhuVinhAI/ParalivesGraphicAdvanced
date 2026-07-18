using Setting;

public class ButtonAudio : ButtonAction
{
	public AudioContainerReference AudioContainer;

	protected override void OnButtonPressed()
	{
		AudioContainer.PlayAudioContainer();
	}
}
