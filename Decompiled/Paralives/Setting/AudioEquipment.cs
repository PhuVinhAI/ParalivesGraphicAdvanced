namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AudioEquipment
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] MustHaveAnyTags;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] MustNotHaveTags;
}
