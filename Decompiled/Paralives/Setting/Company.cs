using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Company
{
	public ulong GUID;

	[TranslatedText("CompanyName_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(Occupations), "AllCompanyTags", true)]
	public UlongAndGuid[] CompanyTags;

	public int2 NumberOfOffersToRandomizeRange;

	[Tooltip("can be overriden by occupation")]
	public bool IsRabbitHole = true;
}
