using UnityEngine;

namespace Setting;

public class GeneralAudio
{
	[Header("Click")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClick;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickToggleOn;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickToggleOff;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickPositive;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickNegative;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickDenied;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTransitionIn;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioTransitionOut;

	[Header("Open and close UI windows")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPopupAppear;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPopupClose;

	[Header("Undo and redo")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUndo;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioRedo;

	[Header("Build and PAM")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCatalogueGeneralSelect;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCatalogueSecondaryOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCatalogueSecondaryClose;

	[Header("Money")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMoneySpend;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMoneyObtain;

	[Header("Notifications")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioNotificationError;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioNotificationSaveGame;

	[Header("Main Menu")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickMainMenuTitle;
}
