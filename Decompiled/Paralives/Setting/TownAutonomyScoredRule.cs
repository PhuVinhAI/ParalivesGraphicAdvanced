namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TownAutonomyScoredRule
{
	public ulong GUID;

	public ContextRequirement Requirement;

	[Tooltip("If this requirement resolves to false, the town autonomy rule will not be considered")]
	public bool AutomaticallyFailIfFalse;

	[Tooltip("If this requirement resolves to true, the town autonomy rule will be the one used")]
	public bool AutomaticallyPickedIfTrue;

	[VisibilityBasedOnBoolField("AutomaticallyPickedIfTrue", false)]
	public int Score;
}
