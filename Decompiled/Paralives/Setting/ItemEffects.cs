using System;

namespace Setting;

public class ItemEffects : StateEffectRule
{
	[Minutes(false)]
	public float Duration;

	[Tooltip("If Based on state component uses has a time between a state to another, make it instant")]
	[VisibilityBasedOnRootClass(new Type[] { typeof(Animations) })]
	public bool Instant;

	public float Timer { get; set; }

	public float InitialValue { get; set; }
}
