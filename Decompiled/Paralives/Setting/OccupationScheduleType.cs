namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OccupationScheduleType
{
	public ulong GUID;

	public string DisplayName;

	public EnumAndGuid<ScheduleDaysOfWeek>[] PossibleOccupiedDays;

	public OccupiedHours[] PossibleOccupiedHours;
}
