using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AudioChannel
{
	public ulong GUID;

	public string DisplayName;

	public string PrefixToDetect;

	public SoundUserOptionSliders TiedToUserOptionsSlider;

	[Header("Channel Effects")]
	[Tooltip("Volume increment in decibels")]
	[Slider(-96f, 12f)]
	[Round(0)]
	public float Volume;

	[Tooltip("Pitch increment in semitones")]
	[Slider(-24f, 24f)]
	[Round(1)]
	public float Pitch;

	public bool PauseAudioWhenTimeIsPaused;

	public bool HasCustomSpatialization;

	[VisibilityBasedOnBoolField("HasCustomSpatialization", true)]
	public AudioSpatialization AudioSpatialization;
}
