using Setting;

public class AudioEffectLoopSetter : SetterAdHoc
{
	public AudioEffectLoopSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetLoopType(AudioLoopType loopType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopType", typeof(AudioLoopType), -1, 0uL));
		Setter.SetFieldValue(loopType);
	}

	public void SetLoopCount(int loopCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopCount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(loopCount);
	}

	public void SetMinLoopCount(int minLoopCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinLoopCount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minLoopCount);
	}

	public void SetMaxLoopCount(int maxLoopCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxLoopCount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxLoopCount);
	}
}
