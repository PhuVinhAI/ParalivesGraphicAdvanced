namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OccupationWant
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Wants), "AllWants", true)]
	public ulong Want;

	public ContextRequirement[] Requirements;
}
