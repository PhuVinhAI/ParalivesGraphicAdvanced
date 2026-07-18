using System;
using Setting;

public class GoalSetter : SetterAdHoc
{
	public ActionSetter ActionInjectToSelectedCharacter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionInjectToSelectedCharacter", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public GoalSetter Reset()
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

	public void SetGoalType(GoalType goalType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GoalType", typeof(GoalType), -1, 0uL));
		Setter.SetFieldValue(goalType);
	}

	public void SetDescription(string description)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Description", typeof(string), -1, 0uL));
		Setter.SetFieldValue(description);
	}

	public void SetIsAutoTracked(bool isAutoTracked)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsAutoTracked", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isAutoTracked);
	}

	public void SetIsHouseholdGoal(bool isHouseholdGoal)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsHouseholdGoal", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isHouseholdGoal);
	}

	public OutcomeSetter OutcomesWhenAcceptingQuest_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenAcceptingQuest", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenAcceptingQuest", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesWhenAcceptingQuest_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenAcceptingQuest", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesWhenAcceptingQuest_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenAcceptingQuest", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public GoalObjectiveSetter Objectives_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Objectives", typeof(GoalObjective[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Objectives", typeof(GoalObjective), index, guid));
		return new GoalObjectiveSetter
		{
			Setter = Setter
		};
	}

	public void Objectives_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Objectives", typeof(GoalObjective[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Objectives_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Objectives", typeof(GoalObjective[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetRarityTier(ulong rarityTier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RarityTier", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(rarityTier);
	}

	public void SetRewardGroupType(GoalRewardGroupType rewardGroupType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RewardGroupType", typeof(GoalRewardGroupType), -1, 0uL));
		Setter.SetFieldValue(rewardGroupType);
	}

	public void SetRewardGroup(ulong rewardGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RewardGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(rewardGroup);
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
