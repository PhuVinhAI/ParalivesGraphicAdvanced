using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[InspectorComponentHeader(true, "https://paralives.wiki.gg/wiki/Changing_a_Sound")]
public class Audio : SettingBase
{
	public AudioUnit[] AudioContainers;

	[Header("UI Sound Effects")]
	[IgnoreGenerateSettingAPI]
	public GeneralAudio General;

	[IgnoreGenerateSettingAPI]
	public BuildModeAudio BuildMode;

	[IgnoreGenerateSettingAPI]
	public SwatchesAudio Swatches;

	[IgnoreGenerateSettingAPI]
	public CharacterCreatorAudio CharacterCreator;

	[IgnoreGenerateSettingAPI]
	public LiveModeAudio LiveMode;

	[IgnoreGenerateSettingAPI]
	public TimeAndCameraAudio TimeAndCamera;

	[Header("Default Audio Spatialization")]
	public AudioSpatialization DefaultAudioSpatialization;

	[Header("Audio Materials")]
	[SettingItemReference(typeof(Audio), "AudioMaterials", true)]
	public ulong DefaultAudioMaterial;

	public AudioMaterial[] AudioMaterials;

	[Header("Audio Equipment")]
	public AudioEquipment[] AudioEquipments;

	[Header("Audio Channels")]
	public AudioChannel[] AudioChannels;

	[Header("Debug")]
	[IgnoreGenerateSettingAPI]
	[Dangerous(true, 0f)]
	public bool LogAudioTime;

	[IgnoreGenerateSettingAPI]
	public int MSThreshold = 1;
}
