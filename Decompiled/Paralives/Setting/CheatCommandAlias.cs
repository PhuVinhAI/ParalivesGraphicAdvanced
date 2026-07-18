namespace Setting;

[ClassGUID("GUID", "Alias", "")]
public class CheatCommandAlias
{
	public ulong GUID;

	public string Alias;

	[Tooltip("Which command to run when calling alias. You may specify multiple commands by seperating them with a semicolon \";\"")]
	public string Command;

	[SettingItemReference(typeof(Translations), "Items", true)]
	public ulong Description;
}
