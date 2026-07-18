public class AudioEffectRandomVolumeSetter : SetterAdHoc
{
	public AudioEffectRandomVolumeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetEnableRandomizeVolumeRange(bool enableRandomizeVolumeRange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EnableRandomizeVolumeRange", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(enableRandomizeVolumeRange);
	}

	public void SetRandomRangeStart(float randomRangeStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomRangeStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomRangeStart);
	}

	public void SetRandomRangeEnd(float randomRangeEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomRangeEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomRangeEnd);
	}
}
