namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ScoreModifier
{
	[AlwaysHidden]
	public ulong GUID;

	public int Modifier;

	[Tooltip("If true, score modifier = Modifier + Multiplier * Float result of contextRequirement")]
	public bool IsMultipliedByContextRequirementValue;

	public ContextRequirement ContextRequirement;
}
