namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class FloatTraitRangesForAllSexes
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("Ranges for M and F sex should have the same number of ranges")]
	public Float2AndGuid[] RangesM;

	[Tooltip("Ranges for M and F sex should have the same number of ranges")]
	public Float2AndGuid[] RangesF;
}
