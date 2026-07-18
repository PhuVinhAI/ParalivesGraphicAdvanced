namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OccupationOffer
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Occupations), "AllOccupations", true)]
	public ulong Occupation;

	public int StartingRank;

	public int RequiredApplicationPoints;
}
