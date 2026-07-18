namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class UsedAllele
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Genetics), "AllAlleles", true)]
	public ulong AlleleGUID;

	public bool IsForbidden;
}
