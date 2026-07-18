public class AudioEffectDuckChannelSetter : SetterAdHoc
{
	public AudioEffectDuckChannelSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetChannelGUID(ulong channelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChannelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(channelGUID);
	}

	public void SetVolumeVariation(float volumeVariation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VolumeVariation", typeof(float), -1, 0uL));
		Setter.SetFieldValue(volumeVariation);
	}
}
