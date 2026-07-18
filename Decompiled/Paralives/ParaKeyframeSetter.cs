using UnityEngine;

public class ParaKeyframeSetter : SetterAdHoc
{
	public ParaKeyframeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetTime(float time)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Time", typeof(float), -1, 0uL));
		Setter.SetFieldValue(time);
	}

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}

	public void SetInTangent(float inTangent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InTangent", typeof(float), -1, 0uL));
		Setter.SetFieldValue(inTangent);
	}

	public void SetOutTangent(float outTangent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutTangent", typeof(float), -1, 0uL));
		Setter.SetFieldValue(outTangent);
	}

	public void SetInWeight(float inWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(inWeight);
	}

	public void SetOutWeight(float outWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(outWeight);
	}

	public void SetWeightedMode(WeightedMode weightedMode)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightedMode", typeof(WeightedMode), -1, 0uL));
		Setter.SetFieldValue(weightedMode);
	}
}
