using System;

namespace Setting;

[Serializable]
public class PersonalityTraitSaveData
{
	public ulong PersonalityTrait;

	public int Points;

	public UlongAndGuid[] Evolutions;
}
