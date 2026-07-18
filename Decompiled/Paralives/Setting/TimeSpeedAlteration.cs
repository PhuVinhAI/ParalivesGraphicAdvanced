namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TimeSpeedAlteration
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Timing), "TimeSpeeds", true)]
	public UlongAndGuid[] AffectedTimeSpeeds;

	public ContextRequirement[] Requirements;

	public bool RequiresToBeActivatedByCode;

	public TimeSpeedAlterationTypes AlterationType;

	public float Value;

	public bool ActivatedByCode { get; set; }
}
