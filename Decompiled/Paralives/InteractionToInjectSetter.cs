using Setting;

public class InteractionToInjectSetter : SetterAdHoc
{
	public InteractionToInjectSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetInjectedInteraction(ulong injectedInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectedInteraction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(injectedInteraction);
	}

	public void SetPriority(InjectionPriority priority)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Priority", typeof(InjectionPriority), -1, 0uL));
		Setter.SetFieldValue(priority);
	}

	public void SetTargetPosition(TargetPositionOfInjectedInteraction targetPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetPosition", typeof(TargetPositionOfInjectedInteraction), -1, 0uL));
		Setter.SetFieldValue(targetPosition);
	}

	public void SetTargetOtherCharacter(TargetOtherCharacterOfInjectedInteraction targetOtherCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetOtherCharacter", typeof(TargetOtherCharacterOfInjectedInteraction), -1, 0uL));
		Setter.SetFieldValue(targetOtherCharacter);
	}

	public void SetInjectToFirstCharacterOnly(bool injectToFirstCharacterOnly)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectToFirstCharacterOnly", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectToFirstCharacterOnly);
	}

	public void SetInjectItemSlotAsTargetItem(bool injectItemSlotAsTargetItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectItemSlotAsTargetItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectItemSlotAsTargetItem);
	}

	public void SetInjectOtherCharacterAsTargetCharacter(bool injectOtherCharacterAsTargetCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectOtherCharacterAsTargetCharacter", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectOtherCharacterAsTargetCharacter);
	}

	public ContextRequirementSetter OtherCharacterRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void OtherCharacterRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OtherCharacterRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
