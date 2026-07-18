public class TownAutonomyScoredRuleSetter : SetterAdHoc
{
	public ContextRequirementSetter Requirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public TownAutonomyScoredRuleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetAutomaticallyFailIfFalse(bool automaticallyFailIfFalse)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutomaticallyFailIfFalse", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(automaticallyFailIfFalse);
	}

	public void SetAutomaticallyPickedIfTrue(bool automaticallyPickedIfTrue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutomaticallyPickedIfTrue", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(automaticallyPickedIfTrue);
	}

	public void SetScore(int score)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Score", typeof(int), -1, 0uL));
		Setter.SetFieldValue(score);
	}
}
