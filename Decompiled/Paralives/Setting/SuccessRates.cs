using UnityEngine;

namespace Setting;

public class SuccessRates : SettingBase
{
	[Header("Success rates")]
	public SuccessRateBases[] AllSuccessRates;

	public SuccessModifierGroup[] AllSuccessRateModifierGroups;

	public SuccessModifierNamedRequirement[] GlobalSuccessRateModifiers;

	public SuccessRateBases GetSuccessRateByGUID(ulong GUID)
	{
		SuccessRateBases[] allSuccessRates = AllSuccessRates;
		foreach (SuccessRateBases successRateBases in allSuccessRates)
		{
			if (successRateBases.GUID == GUID)
			{
				return successRateBases;
			}
		}
		return null;
	}

	public SuccessModifierGroup GetSuccessModifierGroupByGUID(ulong GUID)
	{
		SuccessModifierGroup[] allSuccessRateModifierGroups = AllSuccessRateModifierGroups;
		foreach (SuccessModifierGroup successModifierGroup in allSuccessRateModifierGroups)
		{
			if (successModifierGroup.GUID == GUID)
			{
				return successModifierGroup;
			}
		}
		return null;
	}
}
