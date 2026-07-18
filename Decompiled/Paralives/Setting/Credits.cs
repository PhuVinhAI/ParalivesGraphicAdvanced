using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Credits : SettingBase
{
	public Credit[] AllCredits;

	[Header("Parameters")]
	public float ScrollSpeedInPixelsPerSecond;
}
