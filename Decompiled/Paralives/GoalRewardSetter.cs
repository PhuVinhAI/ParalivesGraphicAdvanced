using Setting;

public class GoalRewardSetter : SetterAdHoc
{
	public GoalRewardSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetRewardType(GoalRewardType rewardType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RewardType", typeof(GoalRewardType), -1, 0uL));
		Setter.SetFieldValue(rewardType);
	}

	public void SetItemRewarded(ulong itemRewarded)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemRewarded", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemRewarded);
	}

	public void SetMoneyAmountRewarded(int moneyAmountRewarded)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmountRewarded", typeof(int), -1, 0uL));
		Setter.SetFieldValue(moneyAmountRewarded);
	}

	public void SetExperienceReward(ulong experienceReward)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExperienceReward", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(experienceReward);
	}

	public void SetRelationshipLabel(ulong relationshipLabel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationshipLabel", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(relationshipLabel);
	}

	public void SetUsesGoalWantRequirementToGiveLabelToNonRequestNPCs(bool usesGoalWantRequirementToGiveLabelToNonRequestNPCs)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesGoalWantRequirementToGiveLabelToNonRequestNPCs", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesGoalWantRequirementToGiveLabelToNonRequestNPCs);
	}
}
