public class AnimationToPlayOnEquipSetter : SetterAdHoc
{
	public AnimationToPlayOnEquipSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCharacterRequirements(ulong characterRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirements", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterRequirements);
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

	public void SetAnimationToPlay(ulong animationToPlay)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationToPlay", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationToPlay);
	}
}
