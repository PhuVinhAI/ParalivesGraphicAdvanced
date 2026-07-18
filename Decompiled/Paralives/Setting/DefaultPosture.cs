namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class DefaultPosture
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public ulong Posture;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;
}
