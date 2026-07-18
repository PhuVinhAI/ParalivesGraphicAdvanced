using Setting;

[ArrayItemNameBasedOnGUIDField("State", "")]
public class StateEffectRule
{
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong State;

	public StateRuleEffect StateEffect;

	[VisibilityBasedOnEnumField("StateEffect", new int[] { 1, 2, 3 }, false, false)]
	public float Value;
}
