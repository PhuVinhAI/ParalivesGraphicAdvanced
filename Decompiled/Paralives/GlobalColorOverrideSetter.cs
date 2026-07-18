public class GlobalColorOverrideSetter : SetterAdHoc
{
	public GlobalColorOverrideSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public ContextRequirementSetter Requirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void Requirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Requirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public ColorAndGuidSetter OverrideColors_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideColors", typeof(ColorAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideColors", typeof(ColorAndGuid), index, guid));
		return new ColorAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void OverrideColors_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideColors", typeof(ColorAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OverrideColors_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideColors", typeof(ColorAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
