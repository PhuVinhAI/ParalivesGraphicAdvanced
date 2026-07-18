using Setting;

public class GoalRewardGroupSetter : SetterAdHoc
{
	public GoalRewardGroupSetter Reset()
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

	public GoalRewardSetter Rewards_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rewards", typeof(GoalReward[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rewards", typeof(GoalReward), index, guid));
		return new GoalRewardSetter
		{
			Setter = Setter
		};
	}

	public void Rewards_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rewards", typeof(GoalReward[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Rewards_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rewards", typeof(GoalReward[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
