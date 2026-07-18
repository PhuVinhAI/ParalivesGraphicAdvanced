public class AudioEffectStopConditionsSetter : SetterAdHoc
{
	public AudioEffectStopConditionsSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public ContextRequirementSetter Requirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void Requirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Requirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCanOnlyStopOnTheBeat(bool canOnlyStopOnTheBeat)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyStopOnTheBeat", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canOnlyStopOnTheBeat);
	}

	public void SetBeatTimeIntervalInSeconds(float beatTimeIntervalInSeconds)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BeatTimeIntervalInSeconds", typeof(float), -1, 0uL));
		Setter.SetFieldValue(beatTimeIntervalInSeconds);
	}
}
