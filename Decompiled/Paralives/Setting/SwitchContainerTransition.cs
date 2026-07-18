namespace Setting;

public class SwitchContainerTransition
{
	public bool CanTransition;

	[VisibilityBasedOnBoolField("CanTransition", true)]
	public float FadeInDuration;

	[VisibilityBasedOnBoolField("CanTransition", true)]
	public bool OnlyFadeInIfTrackWasAlreadyStarted = true;

	[VisibilityBasedOnBoolField("CanTransition", true)]
	public float FadeOutDuration;

	[VisibilityBasedOnBoolField("CanTransition", true)]
	public bool StopAudioUnitAfterFadeOut;

	[Tooltip("Delay before fading in")]
	[VisibilityBasedOnBoolField("CanTransition", true)]
	public float TransitionDuration;
}
