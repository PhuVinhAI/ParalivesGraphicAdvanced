namespace Setting;

public class ItemAutoTiling : SettingBase
{
	public AutoTiling[] AutoTilingPresets;

	public AutoTiling GetAutoTilingByGUID(ulong guid)
	{
		AutoTiling[] autoTilingPresets = AutoTilingPresets;
		foreach (AutoTiling autoTiling in autoTilingPresets)
		{
			if (autoTiling.GUID == guid)
			{
				return autoTiling;
			}
		}
		return null;
	}
}
