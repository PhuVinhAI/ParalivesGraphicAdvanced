public class LODQualitiesSetter : SetterAdHoc
{
	public LODQualitiesSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetDistanceOnLow(int distanceOnLow)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceOnLow", typeof(int), -1, 0uL));
		Setter.SetFieldValue(distanceOnLow);
	}

	public void SetDistanceOnMedium(int distanceOnMedium)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceOnMedium", typeof(int), -1, 0uL));
		Setter.SetFieldValue(distanceOnMedium);
	}

	public void SetDistanceOnHigh(int distanceOnHigh)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceOnHigh", typeof(int), -1, 0uL));
		Setter.SetFieldValue(distanceOnHigh);
	}

	public void SetDistanceOnVeryHigh(int distanceOnVeryHigh)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceOnVeryHigh", typeof(int), -1, 0uL));
		Setter.SetFieldValue(distanceOnVeryHigh);
	}
}
