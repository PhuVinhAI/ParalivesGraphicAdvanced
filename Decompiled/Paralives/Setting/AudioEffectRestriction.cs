namespace Setting;

public class AudioEffectRestriction
{
	public AudioVariableTypes ValueType;

	[Tooltip("If ValueType is Time, set the minimum time (in seconds) before this audio container can be played again since the last time it was played.\nIf ValueType is something else than Time, it's a custom value passed by the code but it works similarly.")]
	public float MinimumValueDifferenceAllowed = 0.1f;
}
