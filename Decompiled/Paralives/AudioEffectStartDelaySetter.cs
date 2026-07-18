public class AudioEffectStartDelaySetter : SetterAdHoc
{
	public AudioEffectStartDelaySetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetRandomDelayMin(float randomDelayMin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomDelayMin", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomDelayMin);
	}

	public void SetRandomDelayMax(float randomDelayMax)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomDelayMax", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomDelayMax);
	}
}
