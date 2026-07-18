namespace Setting;

public class AudioEffectCopyEffectsFromOtherAudioUnit
{
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUnitToCopyEffectsFrom;
}
