namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PossibleUnlockable
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	public ulong Unlockable;

	public int MaxLevel = 1;

	public int StartingLevel = 1;

	[Tooltip("True for mandatory classes in schools")]
	public bool IsAutoAddedWhenEnrolled;
}
