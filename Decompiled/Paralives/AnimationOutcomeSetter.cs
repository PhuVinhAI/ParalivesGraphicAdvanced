using Setting;

public class AnimationOutcomeSetter : SetterAdHoc
{
	public OutcomeSetter Outcome
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcome", typeof(Outcome), -1, 0uL));
			return new OutcomeSetter
			{
				Setter = Setter
			};
		}
	}

	public AnimationOutcomeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetStartTimePercentage(float startTimePercentage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartTimePercentage", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startTimePercentage);
	}

	public void SetEndTimePercentage(float endTimePercentage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndTimePercentage", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endTimePercentage);
	}

	public void SetTiming(ActionTiming timing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Timing", typeof(ActionTiming), -1, 0uL));
		Setter.SetFieldValue(timing);
	}
}
