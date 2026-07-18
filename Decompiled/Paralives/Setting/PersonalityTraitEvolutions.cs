namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PersonalityTraitEvolutions
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public UlongAndGuid[] Choices;
}
