namespace Setting;

public class AudioEffectStopConditions
{
	public ContextRequirement[] Requirements;

	public bool CanOnlyStopOnTheBeat;

	[VisibilityBasedOnBoolField("CanOnlyStopOnTheBeat", true)]
	public float BeatTimeIntervalInSeconds;
}
