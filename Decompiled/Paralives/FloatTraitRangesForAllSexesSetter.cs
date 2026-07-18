public class FloatTraitRangesForAllSexesSetter : SetterAdHoc
{
	public FloatTraitRangesForAllSexesSetter Reset()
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

	public Float2AndGuidSetter RangesM_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesM", typeof(Float2AndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesM", typeof(Float2AndGuid), index, guid));
		return new Float2AndGuidSetter
		{
			Setter = Setter
		};
	}

	public void RangesM_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesM", typeof(Float2AndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RangesM_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesM", typeof(Float2AndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public Float2AndGuidSetter RangesF_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesF", typeof(Float2AndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesF", typeof(Float2AndGuid), index, guid));
		return new Float2AndGuidSetter
		{
			Setter = Setter
		};
	}

	public void RangesF_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesF", typeof(Float2AndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RangesF_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangesF", typeof(Float2AndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
