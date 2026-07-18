namespace Setting;

public enum InjectionPriority
{
	CancelAllActions,
	CancelCurrentAction,
	AtTheEndOfInteractionQueue,
	AfterCurrentAction,
	AfterCurrentActionOrCancelCurrentActionIfCancellable
}
