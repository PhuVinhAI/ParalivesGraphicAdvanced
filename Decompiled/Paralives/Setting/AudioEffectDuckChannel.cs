namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AudioEffectDuckChannel
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Audio), "AudioChannels", true)]
	public ulong ChannelGUID;

	[Tooltip("Volume variation to apply, in decibels")]
	[Slider(-96f, 12f)]
	[Round(0)]
	public float VolumeVariation = -15f;
}
