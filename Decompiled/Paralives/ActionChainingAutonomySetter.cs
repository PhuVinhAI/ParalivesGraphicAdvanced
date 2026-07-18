using Setting;

public class ActionChainingAutonomySetter : SetterAdHoc
{
	public ActionChainingAutonomySetter Reset()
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

	public void SetTriggeringActionGUID(ulong triggeringActionGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TriggeringActionGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(triggeringActionGUID);
	}

	public ContextRequirementSetter ContextRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ContextRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ContextRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetActionToInject(ulong actionToInject)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionToInject", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionToInject);
	}

	public void SetInteractionTargetItem(ActionChainingAutonomyTargetItem interactionTargetItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionTargetItem", typeof(ActionChainingAutonomyTargetItem), -1, 0uL));
		Setter.SetFieldValue(interactionTargetItem);
	}

	public void SetSkipTriggeringActionPostureChange(bool skipTriggeringActionPostureChange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkipTriggeringActionPostureChange", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(skipTriggeringActionPostureChange);
	}

	public void SetSkipSocialClusters(bool skipSocialClusters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkipSocialClusters", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(skipSocialClusters);
	}
}
