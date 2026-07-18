using UnityEngine;

namespace Setting;

public class Timing : SettingBase
{
	[Header("Time Speeds")]
	public TimeSpeed[] TimeSpeeds;

	[Header("Alterations")]
	public TimeSpeedAlteration[] TimeSpeedAlterations;

	[SettingItemReference(typeof(Timing), "TimeSpeedAlterations", true)]
	public ulong AlterationUsedBySpecialTimeSpeedBoostButton;

	[Header("Durations and dates")]
	public int NumberOfWeeksInAMonth;

	public ParaMonths[] Months;

	public int StartYear;

	public TimeSpeedAlteration GetSpeedAlterationByGUID(ulong GUID)
	{
		TimeSpeedAlteration[] timeSpeedAlterations = TimeSpeedAlterations;
		foreach (TimeSpeedAlteration timeSpeedAlteration in timeSpeedAlterations)
		{
			if (timeSpeedAlteration.GUID == GUID)
			{
				return timeSpeedAlteration;
			}
		}
		return null;
	}
}
