using System.Collections.Generic;
using Setting;

public class BrainLogicSetter : SetterBase
{
	public BrainLogicSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<BrainLogic>();
		Type = typeof(BrainLogic);
	}

	public BrainTriggerAndLogicSetter BrainTriggersAndLogics_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BrainTriggersAndLogics", typeof(BrainTriggerAndLogic[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BrainTriggersAndLogics", typeof(BrainTriggerAndLogic), index, guid));
		return new BrainTriggerAndLogicSetter
		{
			Setter = this
		};
	}

	public void BrainTriggersAndLogics_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BrainTriggersAndLogics", typeof(BrainTriggerAndLogic[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BrainTriggersAndLogics_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BrainTriggersAndLogics", typeof(BrainTriggerAndLogic[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetMaximumMemoryLifetime(float maximumMemoryLifetime)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaximumMemoryLifetime", typeof(float), -1, 0uL));
		SetFieldValue(maximumMemoryLifetime);
	}

	public void SetRequirementMemoryRefreshDuration(float requirementMemoryRefreshDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementMemoryRefreshDuration", typeof(float), -1, 0uL));
		SetFieldValue(requirementMemoryRefreshDuration);
	}

	public BrainLogicSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
