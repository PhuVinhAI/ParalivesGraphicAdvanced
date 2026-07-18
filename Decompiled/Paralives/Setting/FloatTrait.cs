namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class FloatTrait
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong DeformationGUID;

	[SettingItemReference(typeof(Genetics), "FloatTraitTypes", true)]
	public ulong Type;
}
