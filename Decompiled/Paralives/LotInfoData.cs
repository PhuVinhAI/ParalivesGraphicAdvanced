using Setting;

public class LotInfoData
{
	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public ulong LotType;

	[SettingItemReference(typeof(Occupations), "AllCompanies", true)]
	public ulong[] Companies;

	public int LayerOffset;

	public int MinimumLayer;
}
