using Setting;

public class AnimationConstraintGroupsWithWeightsSetter : SetterAdHoc
{
	public AnimationConstraintGroupsWithWeightsSetter Reset()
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

	public void SetConstraintGroupGUID(ulong constraintGroupGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintGroupGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(constraintGroupGUID);
	}

	public AnimationRiggingConstraintWeightSetter WeightsToApply_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightsToApply", typeof(AnimationRiggingConstraintWeight[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightsToApply", typeof(AnimationRiggingConstraintWeight), index, guid));
		return new AnimationRiggingConstraintWeightSetter
		{
			Setter = Setter
		};
	}

	public void WeightsToApply_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightsToApply", typeof(AnimationRiggingConstraintWeight[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void WeightsToApply_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightsToApply", typeof(AnimationRiggingConstraintWeight[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public LocatorTagOverrideSetter OverrideLocators_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLocators", typeof(LocatorTagOverride[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLocators", typeof(LocatorTagOverride), index, guid));
		return new LocatorTagOverrideSetter
		{
			Setter = Setter
		};
	}

	public void OverrideLocators_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLocators", typeof(LocatorTagOverride[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OverrideLocators_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLocators", typeof(LocatorTagOverride[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
