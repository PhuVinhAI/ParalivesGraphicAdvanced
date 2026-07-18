using System;

[Serializable]
public class AssetCharacterPregnancyData
{
	public bool IsPregnant;

	public ulong ImpregnatingCharacterGUID;

	public float TimeLeftInMinutes;

	public int NumberOfBabiesExpected = 1;

	public int NumberOfTrueTwins;
}
