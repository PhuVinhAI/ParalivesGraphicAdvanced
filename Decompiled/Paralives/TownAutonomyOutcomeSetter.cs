using Setting;

public class TownAutonomyOutcomeSetter : SetterAdHoc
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

	public TownAutonomyOutcomeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetTiming(ActionTiming timing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Timing", typeof(ActionTiming), -1, 0uL));
		Setter.SetFieldValue(timing);
	}
}
