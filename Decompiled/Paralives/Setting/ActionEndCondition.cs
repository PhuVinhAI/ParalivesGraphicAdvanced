namespace Setting;

public enum ActionEndCondition
{
	None,
	FixedDurationInMinutes,
	AnimationsEnded,
	RequirementsAreFulfilled,
	LocomotionEnded,
	InstantNoQueue,
	EveryoneInSocialClusterIsDone,
	AudioContainerReferencedBySkinIsDone,
	MoveToLocatorEnded,
	FlexibleDurationInMinutes,
	RealtimeDurationInSeconds,
	AfterStart
}
