public class UsefulExpertiseSetter : SetterAdHoc
{
	public UsefulExpertiseSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetUnlockableGUID(ulong unlockableGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UnlockableGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(unlockableGUID);
	}

	public void SetMinimumLevelToBeConsidered(int minimumLevelToBeConsidered)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumLevelToBeConsidered", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minimumLevelToBeConsidered);
	}

	public void SetApplicationPointMultiplier(float applicationPointMultiplier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplicationPointMultiplier", typeof(float), -1, 0uL));
		Setter.SetFieldValue(applicationPointMultiplier);
	}
}
