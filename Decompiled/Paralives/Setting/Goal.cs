using System;
using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Goal
{
	public ulong GUID;

	[TranslatedText("Goal_", "")]
	public string DisplayName;

	public GoalType GoalType;

	[VisibilityBasedOnEnumField("GoalType", 1, false, false)]
	[TranslatedText("GoalDescription_", "")]
	public string Description;

	public bool IsAutoTracked;

	public bool IsHouseholdGoal;

	[VisibilityBasedOnEnumField("GoalType", 1, false, false)]
	public Outcome[] OutcomesWhenAcceptingQuest;

	public GoalObjective[] Objectives;

	[VisibilityBasedOnEnumField("GoalType", 1, false, false)]
	[SettingItemReference(typeof(Goals), "AllGoalRarityTiers", true)]
	public ulong RarityTier;

	[Header("Rewards")]
	public GoalRewardGroupType RewardGroupType;

	[VisibilityBasedOnEnumField("RewardGroupType", new int[] { 0, 1 }, false, false)]
	[SettingItemReference(typeof(Goals), "AllGoalRewardGroups", true)]
	public ulong RewardGroup;

	[VisibilityBasedOnEnumField("RewardGroupType", new int[] { 2, 1 }, false, false)]
	public GoalReward[] Rewards;

	[Header("Debug")]
	public Action ActionInjectToSelectedCharacter;

	public List<GoalReward> GetRewards()
	{
		List<GoalReward> list = new List<GoalReward>();
		if (RewardGroupType == GoalRewardGroupType.CustomRewards || RewardGroupType == GoalRewardGroupType.PremadeRewardGroupAndCustomRewards)
		{
			list.AddRange(Rewards);
		}
		if (RewardGroupType == GoalRewardGroupType.PremadeRewardGroupAndCustomRewards || RewardGroupType == GoalRewardGroupType.PremadeRewardGroup)
		{
			GoalRewardGroup goalRewardGroupByGUID = Settings.Get<Goals>().GetGoalRewardGroupByGUID(RewardGroup);
			if (goalRewardGroupByGUID != null)
			{
				list.AddRange(goalRewardGroupByGUID.Rewards);
			}
		}
		return list;
	}
}
