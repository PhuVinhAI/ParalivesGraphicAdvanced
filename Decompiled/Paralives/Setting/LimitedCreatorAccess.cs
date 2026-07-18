namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LimitedCreatorAccess
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] Tags;

	public bool ShowTrainTicket;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong[] PersonalityTraitCategories;

	public bool EditInPlace;
}
