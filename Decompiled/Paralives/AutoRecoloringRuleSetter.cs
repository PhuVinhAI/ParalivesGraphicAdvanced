using Setting;

public class AutoRecoloringRuleSetter : SetterAdHoc
{
	public AutoRecoloringRuleSetter Reset()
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

	public UlongAndGuidSetter BaseSwatchGroups_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BaseSwatchGroups", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BaseSwatchGroups", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void BaseSwatchGroups_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BaseSwatchGroups", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void BaseSwatchGroups_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BaseSwatchGroups", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetColorRuleType(AutoColorIndexRule colorRuleType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorRuleType", typeof(AutoColorIndexRule), -1, 0uL));
		Setter.SetFieldValue(colorRuleType);
	}

	public void SetBaseColorID(int baseColorID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BaseColorID", typeof(int), -1, 0uL));
		Setter.SetFieldValue(baseColorID);
	}

	public AutoRecoloringRuleTargetSetter Targets_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Targets", typeof(AutoRecoloringRuleTarget[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Targets", typeof(AutoRecoloringRuleTarget), index, guid));
		return new AutoRecoloringRuleTargetSetter
		{
			Setter = Setter
		};
	}

	public void Targets_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Targets", typeof(AutoRecoloringRuleTarget[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Targets_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Targets", typeof(AutoRecoloringRuleTarget[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
