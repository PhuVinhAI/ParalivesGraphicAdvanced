using System;
using Setting;

[Serializable]
public class AssetCharacterOccupationUnlockableData
{
	public ulong OccupationUnlockable;

	public int Level = 1;

	public float TimeOfLastLeveledUp;

	public float TimeAdded;

	public UnlockableWasAdded UnlockableWasAdded;

	public int Value;
}
