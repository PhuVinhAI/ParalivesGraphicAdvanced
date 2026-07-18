public class PossibleUnlockableSetter : SetterAdHoc
{
	public PossibleUnlockableSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetUnlockable(ulong unlockable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Unlockable", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(unlockable);
	}

	public void SetMaxLevel(int maxLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxLevel", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxLevel);
	}

	public void SetStartingLevel(int startingLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartingLevel", typeof(int), -1, 0uL));
		Setter.SetFieldValue(startingLevel);
	}

	public void SetIsAutoAddedWhenEnrolled(bool isAutoAddedWhenEnrolled)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsAutoAddedWhenEnrolled", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isAutoAddedWhenEnrolled);
	}
}
