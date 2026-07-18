using Unity.Mathematics;

public class RangeLimitersToApplySetter : SetterAdHoc
{
	public RangeLimitersToApplySetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetRangeLimiterGUID(ulong rangeLimiterGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiterGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(rangeLimiterGUID);
	}

	public void SetRangeLimitsForStartValue(float2 rangeLimitsForStartValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimitsForStartValue", typeof(float2), -1, 0uL));
		Setter.SetFieldValue(rangeLimitsForStartValue);
	}

	public void SetRangeLimitsForEndValue(float2 rangeLimitsForEndValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimitsForEndValue", typeof(float2), -1, 0uL));
		Setter.SetFieldValue(rangeLimitsForEndValue);
	}
}
