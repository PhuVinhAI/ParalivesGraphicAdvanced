public class OccupationOfferSetter : SetterAdHoc
{
	public OccupationOfferSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetOccupation(ulong occupation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Occupation", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(occupation);
	}

	public void SetStartingRank(int startingRank)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartingRank", typeof(int), -1, 0uL));
		Setter.SetFieldValue(startingRank);
	}

	public void SetRequiredApplicationPoints(int requiredApplicationPoints)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequiredApplicationPoints", typeof(int), -1, 0uL));
		Setter.SetFieldValue(requiredApplicationPoints);
	}
}
