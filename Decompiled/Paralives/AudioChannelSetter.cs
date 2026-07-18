using Setting;

public class AudioChannelSetter : SetterAdHoc
{
	public AudioSpatializationSetter AudioSpatialization
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioSpatialization", typeof(AudioSpatialization), -1, 0uL));
			return new AudioSpatializationSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioChannelSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetPrefixToDetect(string prefixToDetect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PrefixToDetect", typeof(string), -1, 0uL));
		Setter.SetFieldValue(prefixToDetect);
	}

	public void SetTiedToUserOptionsSlider(SoundUserOptionSliders tiedToUserOptionsSlider)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TiedToUserOptionsSlider", typeof(SoundUserOptionSliders), -1, 0uL));
		Setter.SetFieldValue(tiedToUserOptionsSlider);
	}

	public void SetVolume(float volume)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Volume", typeof(float), -1, 0uL));
		Setter.SetFieldValue(volume);
	}

	public void SetPitch(float pitch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Pitch", typeof(float), -1, 0uL));
		Setter.SetFieldValue(pitch);
	}

	public void SetPauseAudioWhenTimeIsPaused(bool pauseAudioWhenTimeIsPaused)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PauseAudioWhenTimeIsPaused", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(pauseAudioWhenTimeIsPaused);
	}

	public void SetHasCustomSpatialization(bool hasCustomSpatialization)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasCustomSpatialization", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasCustomSpatialization);
	}
}
