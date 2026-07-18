namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PostureGroupForMultitaskingValidation
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public UlongAndGuid[] Postures;
}
