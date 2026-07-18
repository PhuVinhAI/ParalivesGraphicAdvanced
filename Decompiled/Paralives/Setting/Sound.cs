namespace Setting;

[TranslatedLabel("Settings_AudioOptions_")]
public class Sound : SettingBase
{
	[Slider(0f, 100f)]
	[Round(0)]
	public float MasterVolume;

	[Slider(0f, 100f)]
	[Round(0)]
	public float MusicVolume;

	[Slider(0f, 100f)]
	[Round(0)]
	public float UIVolume;

	[Slider(0f, 100f)]
	[Round(0)]
	public float VoiceOversVolume;

	[Slider(0f, 100f)]
	[Round(0)]
	public float AmbianceVolume;
}
