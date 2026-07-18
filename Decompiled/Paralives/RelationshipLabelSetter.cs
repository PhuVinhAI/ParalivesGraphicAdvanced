using Setting;

public class RelationshipLabelSetter : SetterAdHoc
{
	public RelationshipLabelSetter Reset()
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

	public void SetOverrideMaxLevel(int overrideMaxLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideMaxLevel", typeof(int), -1, 0uL));
		Setter.SetFieldValue(overrideMaxLevel);
	}

	public void SetIsComboLabel(bool isComboLabel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsComboLabel", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isComboLabel);
	}

	public void SetIsHidden(bool isHidden)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsHidden", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isHidden);
	}

	public void SetHiddenWhenNotInDebugMode(bool hiddenWhenNotInDebugMode)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HiddenWhenNotInDebugMode", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hiddenWhenNotInDebugMode);
	}

	public ContextRequirementSetter RequirementsToAddInEdition_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToAddInEdition", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToAddInEdition", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void RequirementsToAddInEdition_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToAddInEdition", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RequirementsToAddInEdition_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToAddInEdition", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter EquivalentLabels_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquivalentLabels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquivalentLabels", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void EquivalentLabels_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquivalentLabels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void EquivalentLabels_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquivalentLabels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public SymmetricalLabelOutcomeSetter ExtraLabelsToAdd_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraLabelsToAdd", typeof(SymmetricalLabelOutcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraLabelsToAdd", typeof(SymmetricalLabelOutcome), index, guid));
		return new SymmetricalLabelOutcomeSetter
		{
			Setter = Setter
		};
	}

	public void ExtraLabelsToAdd_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraLabelsToAdd", typeof(SymmetricalLabelOutcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ExtraLabelsToAdd_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraLabelsToAdd", typeof(SymmetricalLabelOutcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter NotificationsWhenUnlocked_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationsWhenUnlocked", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationsWhenUnlocked", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void NotificationsWhenUnlocked_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationsWhenUnlocked", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void NotificationsWhenUnlocked_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationsWhenUnlocked", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
