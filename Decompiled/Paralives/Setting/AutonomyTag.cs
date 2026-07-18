namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AutonomyTag
{
	public ulong GUID;

	public string DisplayName;

	public bool OverrideIdleCooldownTime;

	[VisibilityBasedOnBoolField("OverrideIdleCooldownTime", true)]
	[Minutes(true)]
	public float IdleCooldownTime;

	public bool BlockForcedAutonomyWhenTagActive;
}
