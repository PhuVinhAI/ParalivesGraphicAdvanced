using UnityEngine;

namespace Setting;

public class AutoSaves : SettingBase
{
	public AutoSaveInterval[] Intervals;

	public int AutoSaveCount = 3;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong HardDriveSpaceErrorNotification;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool PrintAutoSaveTimer;

	public float GetInterval(ulong guid)
	{
		float num = Intervals[0].Interval;
		if (Intervals != null)
		{
			AutoSaveInterval[] intervals = Intervals;
			foreach (AutoSaveInterval autoSaveInterval in intervals)
			{
				if (autoSaveInterval.GUID == guid)
				{
					num = autoSaveInterval.Interval * 60f;
					break;
				}
			}
		}
		if (num < 60f)
		{
			num = 60f;
		}
		return num;
	}
}
