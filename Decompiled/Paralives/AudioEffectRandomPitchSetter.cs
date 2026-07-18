public class AudioEffectRandomPitchSetter : SetterAdHoc
{
	public AudioEffectRandomPitchSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetEnableRandomizePitchRange(bool enableRandomizePitchRange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EnableRandomizePitchRange", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(enableRandomizePitchRange);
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
