using UnityEngine;

namespace Setting;

public class SwatchesAudio
{
	[Header("Swatches")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemChangeColorSelectSwatch;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCreateSwatch;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSwatchConfirmation;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSwatchCancel;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOpenSwatchSelection;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCloseSwatchSelection;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEditSwatch;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSwitchColorInSwatchEdit;

	[Header("Color wheel")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSwitchColorWidget;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDragColorWheel;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDragDarknessBar;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDragSpecializedColorWheel;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioColorZoneSwitch;

	[Header("Patterns")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOpenPatternSelection;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClosePatternSelection;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSelectPattern;
}
