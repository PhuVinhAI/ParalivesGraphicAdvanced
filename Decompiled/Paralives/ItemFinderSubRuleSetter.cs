public class ItemFinderSubRuleSetter : SetterAdHoc
{
	public ItemFinderSubRuleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetMustHaveTag(ulong mustHaveTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustHaveTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(mustHaveTag);
	}

	public UlongAndGuidSetter ExtraMustHaveTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraMustHaveTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraMustHaveTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ExtraMustHaveTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraMustHaveTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ExtraMustHaveTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraMustHaveTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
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
}
