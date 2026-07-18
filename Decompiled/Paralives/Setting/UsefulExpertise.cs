using System;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class UsefulExpertise
{
	public ulong GUID;

	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	public ulong UnlockableGUID;

	public int MinimumLevelToBeConsidered = 1;

	[Tooltip("The unlockable level will be multiplied by this value to give an amount of application points")]
	public float ApplicationPointMultiplier = 1f;
}
