using System;
using Setting;

public class AnimationConstraintGroupSetter : SetterAdHoc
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

	public AnimationConstraintGroupSetter Reset()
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

	public void SetIsPAM(bool isPAM)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsPAM", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isPAM);
	}

	public void SetWeight(float weight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Weight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(weight);
	}

	public ConstraintObjectSetter ConstraintHierarchy_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintHierarchy", typeof(ConstraintObject[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintHierarchy", typeof(ConstraintObject), index, guid));
		return new ConstraintObjectSetter
		{
			Setter = Setter
		};
	}

	public void ConstraintHierarchy_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintHierarchy", typeof(ConstraintObject[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ConstraintHierarchy_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintHierarchy", typeof(ConstraintObject[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
