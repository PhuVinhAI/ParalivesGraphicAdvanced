namespace Setting;

[ClassGUID("GUID", "FirstName", "")]
[ComposedDisplayName("LastName")]
public class CharacterName
{
	public ulong GUID;

	public bool IsCopyrighted;

	[SettingItemReference(typeof(Species), "SpeciesItems", true)]
	public ulong Species;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong Gender;

	public string FirstName;

	public string LastName;
}
