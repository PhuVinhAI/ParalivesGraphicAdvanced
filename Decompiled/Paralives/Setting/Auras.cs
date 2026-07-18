namespace Setting;

public class Auras : SettingBase
{
	public Aura[] AllAuras;

	public Aura GetAuraByGUID(ulong guid)
	{
		Aura[] allAuras = AllAuras;
		foreach (Aura aura in allAuras)
		{
			if (aura.GUID == guid)
			{
				return aura;
			}
		}
		return null;
	}
}
