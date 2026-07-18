using System.Collections.Generic;
using Setting;

public class GoalsSetter : SetterBase
{
	public GoalsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Goals>();
		Type = typeof(Goals);
	}

	public GoalSetter AllGoals_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoals", typeof(Goal[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoals", typeof(Goal), index, guid));
		return new GoalSetter
		{
			Setter = this
		};
	}

	public void AllGoals_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoals", typeof(Goal[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllGoals_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoals", typeof(Goal[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetCooldown(float cooldown)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Cooldown", typeof(float), -1, 0uL));
		SetFieldValue(cooldown);
	}

	public void SetShowThoughtBubblesForGoals(bool showThoughtBubblesForGoals)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowThoughtBubblesForGoals", typeof(bool), -1, 0uL));
		SetFieldValue(showThoughtBubblesForGoals);
	}

	public void SetTutorialGoal(ulong tutorialGoal)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TutorialGoal", typeof(ulong), -1, 0uL));
		SetFieldValue(tutorialGoal);
	}

	public void SetNewGoalNotification(ulong newGoalNotification)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NewGoalNotification", typeof(ulong), -1, 0uL));
		SetFieldValue(newGoalNotification);
	}

	public void SetMinimumDailyRequests(int minimumDailyRequests)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumDailyRequests", typeof(int), -1, 0uL));
		SetFieldValue(minimumDailyRequests);
	}

	public void SetMaximumDailyRequests(int maximumDailyRequests)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaximumDailyRequests", typeof(int), -1, 0uL));
		SetFieldValue(maximumDailyRequests);
	}

	public GoalRarityTiersSetter AllGoalRarityTiers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRarityTiers", typeof(GoalRarityTiers[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRarityTiers", typeof(GoalRarityTiers), index, guid));
		return new GoalRarityTiersSetter
		{
			Setter = this
		};
	}

	public void AllGoalRarityTiers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRarityTiers", typeof(GoalRarityTiers[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllGoalRarityTiers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRarityTiers", typeof(GoalRarityTiers[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetRequirementForRequesters(ulong requirementForRequesters)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementForRequesters", typeof(ulong), -1, 0uL));
		SetFieldValue(requirementForRequesters);
	}

	public GoalRewardGroupSetter AllGoalRewardGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRewardGroups", typeof(GoalRewardGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRewardGroups", typeof(GoalRewardGroup), index, guid));
		return new GoalRewardGroupSetter
		{
			Setter = this
		};
	}

	public void AllGoalRewardGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRewardGroups", typeof(GoalRewardGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllGoalRewardGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllGoalRewardGroups", typeof(GoalRewardGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetRequestAvailableThoughtBubble(ulong requestAvailableThoughtBubble)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequestAvailableThoughtBubble", typeof(ulong), -1, 0uL));
		SetFieldValue(requestAvailableThoughtBubble);
	}

	public void SetRequestCompletedThoughtBubble(ulong requestCompletedThoughtBubble)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequestCompletedThoughtBubble", typeof(ulong), -1, 0uL));
		SetFieldValue(requestCompletedThoughtBubble);
	}

	public void SetRequestBoard(ulong requestBoard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequestBoard", typeof(ulong), -1, 0uL));
		SetFieldValue(requestBoard);
	}

	public void SetNotificationGoalCompleted(ulong notificationGoalCompleted)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationGoalCompleted", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationGoalCompleted);
	}

	public void SetNotificationRequestCompleted(ulong notificationRequestCompleted)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationRequestCompleted", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationRequestCompleted);
	}

	public GoalsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
