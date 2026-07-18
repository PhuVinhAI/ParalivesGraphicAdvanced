using Paralives.UIAnimations;
using Setting;

public class AnimationEventSound : AnimationEvent
{
	public AudioContainerReference Audio;

	public override void ExecuteEvent()
	{
		Audio.PlayAudioContainer();
	}
}
