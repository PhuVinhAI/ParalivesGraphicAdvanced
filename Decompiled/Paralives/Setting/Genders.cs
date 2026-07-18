using UnityEngine;

namespace Setting;

public class Genders : SettingBase
{
	public Gender[] AllGenders;

	[Header("References")]
	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong FemaleGender;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong MaleGender;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong OtherGender;

	public Gender GetGenderByGUID(ulong guid)
	{
		Gender[] allGenders = AllGenders;
		foreach (Gender gender in allGenders)
		{
			if (gender.GUID == guid)
			{
				return gender;
			}
		}
		return null;
	}

	public int GetGenderVariationIndex(ulong guid)
	{
		if (guid == 0L)
		{
			return 1;
		}
		int num = 0;
		Gender[] allGenders = AllGenders;
		for (int i = 0; i < allGenders.Length; i++)
		{
			if (allGenders[i].GUID == guid)
			{
				return num;
			}
			num++;
		}
		return -1;
	}
}
