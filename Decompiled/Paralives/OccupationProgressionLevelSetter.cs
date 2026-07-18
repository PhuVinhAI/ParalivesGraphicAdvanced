using Unity.Mathematics;

public class OccupationProgressionLevelSetter : SetterAdHoc
{
	public OccupationProgressionLevelSetter Reset()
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

	public void SetMaxNumberOfExtraSlots(int maxNumberOfExtraSlots)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxNumberOfExtraSlots", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxNumberOfExtraSlots);
	}

	public void SetBasePayPerDay(int basePayPerDay)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BasePayPerDay", typeof(int), -1, 0uL));
		Setter.SetFieldValue(basePayPerDay);
	}

	public void SetSalaryBonusPerAdditionalRank(int salaryBonusPerAdditionalRank)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SalaryBonusPerAdditionalRank", typeof(int), -1, 0uL));
		Setter.SetFieldValue(salaryBonusPerAdditionalRank);
	}

	public void SetRankRangeToRandomizeOfferFrom(int2 rankRangeToRandomizeOfferFrom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RankRangeToRandomizeOfferFrom", typeof(int2), -1, 0uL));
		Setter.SetFieldValue(rankRangeToRandomizeOfferFrom);
	}

	public void SetApplicationPointRangeToRandomizeOfferFrom(int2 applicationPointRangeToRandomizeOfferFrom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplicationPointRangeToRandomizeOfferFrom", typeof(int2), -1, 0uL));
		Setter.SetFieldValue(applicationPointRangeToRandomizeOfferFrom);
	}
}
