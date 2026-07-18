using System;

[Serializable]
public class ItemTimerStateEffectRule : StateEffectRule
{
	[Minutes(true)]
	public float Timer;

	[Tooltip("If the timer should reset after finishing to reaffect the item")]
	public bool Reset;

	[VisibilityBasedOnBoolField("Reset", true)]
	[Tooltip("Value of the state where it should stop resetting")]
	public float EndValue;

	[VisibilityBasedOnBoolField("Reset", true)]
	public bool RemoveOnEndValue = true;
}
