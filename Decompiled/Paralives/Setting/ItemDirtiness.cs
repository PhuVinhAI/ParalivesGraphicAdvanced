namespace Setting;

public class ItemDirtiness : SettingBase
{
	public float BaseDirtinessIncrement = 0.1f;

	public DirtinessSpeedTier[] DirtinessSpeedTiers;

	public DirtinessSpeedTier GetSpeedTierByGUID(ulong guid)
	{
		DirtinessSpeedTier[] dirtinessSpeedTiers = DirtinessSpeedTiers;
		foreach (DirtinessSpeedTier dirtinessSpeedTier in dirtinessSpeedTiers)
		{
			if (dirtinessSpeedTier.GUID == guid)
			{
				return dirtinessSpeedTier;
			}
		}
		return null;
	}
}
