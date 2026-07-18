using System;
using Setting;

public class BrainTriggerAndLogicSetter : SetterAdHoc
{
	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public BrainTriggerAndLogicSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetEnabled(bool enabled)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Enabled", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(enabled);
	}

	public void SetRunOn(BrainLogicRunTypes runOn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RunOn", typeof(BrainLogicRunTypes), -1, 0uL));
		Setter.SetFieldValue(runOn);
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

	public BrainTriggerSetter Triggers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Triggers", typeof(BrainTrigger[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Triggers", typeof(BrainTrigger), index, guid));
		return new BrainTriggerSetter
		{
			Setter = Setter
		};
	}

	public void Triggers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Triggers", typeof(BrainTrigger[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Triggers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Triggers", typeof(BrainTrigger[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetExecuteLogicOn(ExecuteBrainLogicOn executeLogicOn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExecuteLogicOn", typeof(ExecuteBrainLogicOn), -1, 0uL));
		Setter.SetFieldValue(executeLogicOn);
	}

	public void SetOtherCharactersMustBeInTheSameHousehold(bool otherCharactersMustBeInTheSameHousehold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharactersMustBeInTheSameHousehold", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(otherCharactersMustBeInTheSameHousehold);
	}

	public void SetOtherCharacterTargetLocationType(BrainLogicOtherCharacterTargetLocationTypes otherCharacterTargetLocationType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterTargetLocationType", typeof(BrainLogicOtherCharacterTargetLocationTypes), -1, 0uL));
		Setter.SetFieldValue(otherCharacterTargetLocationType);
	}

	public BrainLogicLineSetter Logic_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Logic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Logic", typeof(BrainLogicLine), index, guid));
		return new BrainLogicLineSetter
		{
			Setter = Setter
		};
	}

	public void Logic_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Logic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Logic_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Logic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetPrintSteps(bool printSteps)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PrintSteps", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(printSteps);
	}
}
