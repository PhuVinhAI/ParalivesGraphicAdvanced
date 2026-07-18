using System;
using Setting;

public class TogetherCard2ReferencedOutcomeSetter : SetterAdHoc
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

	public TogetherCard2ReferencedOutcomeSetter Reset()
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

	public BrainLogicLineSetter OutcomesLogic_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine), index, guid));
		return new BrainLogicLineSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesLogic_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesLogic_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
