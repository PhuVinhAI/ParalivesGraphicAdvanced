using System.Collections.Generic;
using Setting;

public class AnimationProceduralConstraintsSetter : SetterBase
{
	public AnimationProceduralConstraintsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<AnimationProceduralConstraints>();
		Type = typeof(AnimationProceduralConstraints);
	}

	public AnimationConstraintGroupSetter AllConstraintGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroups", typeof(AnimationConstraintGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroups", typeof(AnimationConstraintGroup), index, guid));
		return new AnimationConstraintGroupSetter
		{
			Setter = this
		};
	}

	public void AllConstraintGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroups", typeof(AnimationConstraintGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllConstraintGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroups", typeof(AnimationConstraintGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AnimationConstraintGroupsWithWeightsSetter AllConstraintGroupsWithWeights_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroupsWithWeights", typeof(AnimationConstraintGroupsWithWeights[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroupsWithWeights", typeof(AnimationConstraintGroupsWithWeights), index, guid));
		return new AnimationConstraintGroupsWithWeightsSetter
		{
			Setter = this
		};
	}

	public void AllConstraintGroupsWithWeights_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroupsWithWeights", typeof(AnimationConstraintGroupsWithWeights[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllConstraintGroupsWithWeights_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllConstraintGroupsWithWeights", typeof(AnimationConstraintGroupsWithWeights[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AnimationProceduralConstraintsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
