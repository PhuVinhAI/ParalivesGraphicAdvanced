namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class GameVersionData
{
	public ulong GUID;

	[TranslatedText("GameVersion_", "")]
	public string DisplayName;

	[Tooltip("The game version at which this version starts. This should be a plain integer number such as 3996.")]
	public int StartsAtVersion;

	[Tooltip("Append a more user and marketing friendly game version number to the real game version number. For instance, if you input [0.1.], the game version will be displayed as [0.1.3996] instead of just [3996]")]
	public string VersionPrefix;

	[Tooltip("If activated, the game version will be displayed as [DisplayName 0.1.3996] instead of just [0.1.3996]")]
	public bool AppendDisplayNameToVersionPrefix;
}
