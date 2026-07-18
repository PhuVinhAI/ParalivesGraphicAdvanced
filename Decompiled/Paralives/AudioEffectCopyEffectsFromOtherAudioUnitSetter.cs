public class AudioEffectCopyEffectsFromOtherAudioUnitSetter : SetterAdHoc
{
	public AudioEffectCopyEffectsFromOtherAudioUnitSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetAudioUnitToCopyEffectsFrom(ulong audioUnitToCopyEffectsFrom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioUnitToCopyEffectsFrom", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioUnitToCopyEffectsFrom);
	}
}
