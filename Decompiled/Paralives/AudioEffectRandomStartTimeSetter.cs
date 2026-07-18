public class AudioEffectRandomStartTimeSetter : SetterAdHoc
{
	public AudioEffectRandomStartTimeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetRandomStartTimeMin(float randomStartTimeMin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomStartTimeMin", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomStartTimeMin);
	}

	public void SetRandomStartTimeMax(float randomStartTimeMax)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomStartTimeMax", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomStartTimeMax);
	}
}
