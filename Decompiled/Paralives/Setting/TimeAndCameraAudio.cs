using UnityEngine;

namespace Setting;

public class TimeAndCameraAudio
{
	[Header("Time")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTimePause;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTimePlay;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTimeFast;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTimeUltraFast;

	[Header("Camera")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCameraFloorDown;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCameraFloorUp;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCameraVisibilityFull;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCameraVisibilityHalf;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCameraVisibilityInvisible;
}
