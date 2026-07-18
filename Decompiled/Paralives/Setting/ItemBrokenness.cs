using UnityEngine;

namespace Setting;

public class ItemBrokenness : SettingBase
{
	public float BaseBreakingIncrement = 0.1f;

	public BreakingSpeedTier[] BreakingSpeedTiers;

	[Header("Water Items")]
	[SettingItemReference(typeof(Bills), "UsageLevels", true)]
	public UlongAndGuid[] WaterUsageLevelsReference;

	[Minutes(false)]
	public float PuddleSpawningFrequencyInMinutes;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong WaterPuddleItemGUID;

	public BreakingSpeedTier GetSpeedTierByGUID(ulong guid)
	{
		BreakingSpeedTier[] breakingSpeedTiers = BreakingSpeedTiers;
		foreach (BreakingSpeedTier breakingSpeedTier in breakingSpeedTiers)
		{
			if (breakingSpeedTier.GUID == guid)
			{
				return breakingSpeedTier;
			}
		}
		return null;
	}
}
