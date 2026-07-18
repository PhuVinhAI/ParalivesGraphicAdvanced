using Setting;
using Unity.Mathematics;

public class AutoRecoloringRuleTargetSetter : SetterAdHoc
{
	public AutoRecoloringRuleTargetSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetColorRuleType(AutoColorIndexRule colorRuleType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorRuleType", typeof(AutoColorIndexRule), -1, 0uL));
		Setter.SetFieldValue(colorRuleType);
	}

	public void SetAffectedColorID(int affectedColorID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedColorID", typeof(int), -1, 0uL));
		Setter.SetFieldValue(affectedColorID);
	}

	public void SetHSVChange(float3 hSVChange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HSVChange", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(hSVChange);
	}
}
