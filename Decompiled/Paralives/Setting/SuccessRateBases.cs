namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SuccessRateBases
{
	public ulong GUID;

	public string DisplayName;

	public float SuccessRate;

	[SettingItemReference(typeof(SuccessRates), "AllSuccessRateModifierGroups", true)]
	public UlongAndGuid[] SuccessModifierGroups;
}
