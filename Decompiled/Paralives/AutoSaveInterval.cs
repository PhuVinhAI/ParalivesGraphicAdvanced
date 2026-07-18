[ClassGUID("GUID", "DisplayName", "")]
public class AutoSaveInterval
{
	public ulong GUID;

	public string DisplayName;

	[Minutes(false)]
	public float Interval;
}
