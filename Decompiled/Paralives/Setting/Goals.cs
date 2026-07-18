using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Goals : SettingBase
{
	public Goal[] AllGoals;

	[Minutes(true)]
	public float Cooldown = 10080f;

	public bool ShowThoughtBubblesForGoals = true;

	[SettingItemReference(typeof(Goals), "AllGoals", true)]
	public ulong TutorialGoal;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NewGoalNotification;

	[Header("Requests")]
	public int MinimumDailyRequests = 1;

	public int MaximumDailyRequests = 3;

	public GoalRarityTiers[] AllGoalRarityTiers;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong RequirementForRequesters;

	[Header("Rewards")]
	public GoalRewardGroup[] AllGoalRewardGroups;

	[Header("Visuals")]
	[SettingItemReference(typeof(ThoughtBubbles), "AllThoughtBubbles", true)]
	public ulong RequestAvailableThoughtBubble;

	[SettingItemReference(typeof(ThoughtBubbles), "AllThoughtBubbles", true)]
	public ulong RequestCompletedThoughtBubble;

	[Header("Related items")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong RequestBoard;

	[Header("Notifications")]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationGoalCompleted;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationRequestCompleted;

	public override void Start()
	{
		SetActions();
	}

	public override void UpdateWhenDirty()
	{
		SetActions();
	}

	private void SetActions()
	{
		if (AllGoals == null)
		{
			return;
		}
		Goal[] allGoals = AllGoals;
		foreach (Goal goal in allGoals)
		{
			goal.ActionInjectToSelectedCharacter = delegate
			{
				ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
				if (selectedCharacterGUID != 0L)
				{
					AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
					ulong requesterGUID = 0uL;
					if (goal.GoalType == GoalType.Request)
					{
						List<AssetCharacter> list = new List<AssetCharacter>();
						foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
						{
							if (!character2.Data.IsDead && !character2.IsDummy && !character2.DoNotLoadVisual && !character2.IsInHousehold && CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, RequirementForRequesters))
							{
								list.Add(character2);
							}
						}
						if (list.Count > 0)
						{
							requesterGUID = list[Random.Range(0, list.Count)].GUID;
						}
					}
					if (goal.IsHouseholdGoal)
					{
						GoalsManager.Instance.AddGoalToHouseholdCharacters(character.Household, goal.GUID, requesterGUID, 0uL);
					}
					else
					{
						GoalsManager.Instance.AddGoalToCharacter(character, goal.GUID, requesterGUID, 0uL);
					}
				}
			};
		}
	}

	public Goal GetGoalByGUID(ulong guid)
	{
		Goal[] allGoals = AllGoals;
		foreach (Goal goal in allGoals)
		{
			if (goal.GUID == guid)
			{
				return goal;
			}
		}
		return null;
	}

	public GoalObjective GetGoalObjectiveByGUID(ulong goalGUID, ulong objectiveGUID)
	{
		Goal[] allGoals = AllGoals;
		foreach (Goal goal in allGoals)
		{
			if (goal.GUID != goalGUID)
			{
				continue;
			}
			GoalObjective[] objectives = goal.Objectives;
			foreach (GoalObjective goalObjective in objectives)
			{
				if (goalObjective.GUID == objectiveGUID)
				{
					return goalObjective;
				}
			}
		}
		return null;
	}

	public GoalRewardGroup GetGoalRewardGroupByGUID(ulong guid)
	{
		GoalRewardGroup[] allGoalRewardGroups = AllGoalRewardGroups;
		foreach (GoalRewardGroup goalRewardGroup in allGoalRewardGroups)
		{
			if (goalRewardGroup.GUID == guid)
			{
				return goalRewardGroup;
			}
		}
		return null;
	}

	public int GetGoalRarityByGUID(ulong tierGUID)
	{
		GoalRarityTiers[] allGoalRarityTiers = AllGoalRarityTiers;
		foreach (GoalRarityTiers goalRarityTiers in allGoalRarityTiers)
		{
			if (goalRarityTiers.GUID == tierGUID)
			{
				return goalRarityTiers.Weight;
			}
		}
		return 0;
	}
}
