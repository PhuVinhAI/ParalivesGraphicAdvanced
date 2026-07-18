public class AudioEffectLowAndHighPassFiltersSetter : SetterAdHoc
{
	public AudioEffectLowAndHighPassFiltersSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetLowPassCutoffFrenquency(float lowPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(lowPassCutoffFrenquency);
	}

	public void SetLowPassResonanceQ(float lowPassResonanceQ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowPassResonanceQ", typeof(float), -1, 0uL));
		Setter.SetFieldValue(lowPassResonanceQ);
	}

	public void SetHighPassCutoffFrenquency(float highPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HighPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(highPassCutoffFrenquency);
	}

	public void SetHighPassResonanceQ(float highPassResonanceQ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HighPassResonanceQ", typeof(float), -1, 0uL));
		Setter.SetFieldValue(highPassResonanceQ);
	}
}
