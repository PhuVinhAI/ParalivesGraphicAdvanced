using System;
using System.Collections.Generic;
using Setting;

public sealed class GoalsManager
{
	private static readonly Lazy<GoalsManager> lazy = new Lazy<GoalsManager>(() => new GoalsManager());

	public List<(ulong request, ulong requester)> CurrentRequests = new List<(ulong, ulong)>();

	public List<ItemObjectRoot> CurrentRequestBoards = new List<ItemObjectRoot>();

	public bool RequestsGeneratedOnce;

	public static GoalsManager Instance => lazy.Value;

	private GoalsManager()
	{
	}

	public void ClearRequests()
	{
		CurrentRequestBoards.Clear();
		RequestsGeneratedOnce = false;
		CurrentRequests.Clear();
	}

	public void RemoveRequest(ulong requestGUID, ulong requesterGUID)
	{
		for (int num = CurrentRequests.Count - 1; num >= 0; num--)
		{
			if (CurrentRequests[num].request == requestGUID && CurrentRequests[num].requester == requesterGUID)
			{
				CurrentRequests.RemoveAt(num);
			}
		}
	}

	public void AddTutorialGoalToCharacters(AssetHousehold household)
	{
		if (ParaTime.Day != 0)
		{
			return;
		}
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(Settings.Get<Goals>().TutorialGoal);
		if (goalByGUID == null)
		{
			return;
		}
		if (goalByGUID.IsHouseholdGoal)
		{
			AddGoalToHouseholdCharacters(household, goalByGUID.GUID, 0uL, 0uL);
			return;
		}
		AssetCharacter assetCharacter = null;
		foreach (ulong character2 in household.Data.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
			foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
			{
				if (goalsSaveDatum.GoalGUID == goalByGUID.GUID)
				{
					return;
				}
			}
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
			if (assetCharacter == null && currentLifeStageOfCharacter.RequiredToExitCharacterCreation)
			{
				assetCharacter = character;
			}
		}
		AddGoalToCharacter(assetCharacter, goalByGUID.GUID, 0uL, 0uL);
	}

	public void SetTrackedGoal(AssetCharacter character, ulong goalGUID, bool track = true)
	{
		character.Data.TrackedGoal = (track ? goalGUID : 0);
		character.IsSaveDirty = true;
	}

	public AssetCharacterGoalData GetGoalDataFromGoalGUID(AssetCharacter character, ulong goalGUID)
	{
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID == goalGUID)
			{
				return goalsSaveDatum;
			}
		}
		return null;
	}

	public void AddGoalToHouseholdCharacters(AssetHousehold household, ulong goalGUID, ulong requesterGUID = 0uL, ulong targetGUID = 0uL)
	{
		foreach (ulong character in household.Data.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
			if (!characterByGUID.Data.IsDead && !characterByGUID.IsDummy)
			{
				AddGoalToCharacter(characterByGUID, goalGUID, requesterGUID, targetGUID);
			}
		}
	}

	public void AddGoalToCharacter(AssetCharacter character, ulong goalGUID, ulong requesterGUID = 0uL, ulong targetGUID = 0uL)
	{
		if (character == null)
		{
			return;
		}
		List<AssetCharacterGoalObjectiveData> list = new List<AssetCharacterGoalObjectiveData>();
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(goalGUID);
		if (goalByGUID == null)
		{
			return;
		}
		if (goalByGUID.GoalType == GoalType.Request && goalByGUID.OutcomesWhenAcceptingQuest != null)
		{
			Outcome[] outcomesWhenAcceptingQuest = goalByGUID.OutcomesWhenAcceptingQuest;
			foreach (Outcome outcome in outcomesWhenAcceptingQuest)
			{
				OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
				{
					CharacterGUID = character.GUID
				});
			}
		}
		GoalObjective[] objectives = goalByGUID.Objectives;
		foreach (GoalObjective goalObjective in objectives)
		{
			AssetCharacterGoalObjectiveData assetCharacterGoalObjectiveData = new AssetCharacterGoalObjectiveData
			{
				GUID = goalObjective.GUID
			};
			if (goalObjective.ObjectiveType == GoalObjectiveType.Want)
			{
				assetCharacterGoalObjectiveData.WantData = new AssetCharacterWantData
				{
					WantGUID = goalObjective.GUID,
					Timestamp = ParaTime.TotalMinutes,
					Status = AssetCharacterWantStatus.Active,
					CharacterTargetGUID = targetGUID
				};
			}
			list.Add(assetCharacterGoalObjectiveData);
		}
		character.Data.GoalsSaveData.Add(new AssetCharacterGoalData
		{
			GoalGUID = goalGUID,
			OfferedBy = requesterGUID,
			TargetCharacter = targetGUID,
			Objectives = list
		});
		if (goalByGUID.GoalType == GoalType.Request)
		{
			SetStartingRequestCooldown(goalGUID);
		}
		NotificationData notificationData = new NotificationData();
		notificationData.NotificationGUID = Settings.Get<Goals>().NewGoalNotification;
		notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
		notificationData.CustomString = TranslationManager.Get("Goal_" + goalByGUID.DisplayName);
		NotificationData notificationData2 = notificationData;
		NotificationManager.Instance.ShowNotification(notificationData2);
		if (goalByGUID.IsAutoTracked && character.Data.TrackedGoal == 0L)
		{
			character.Data.TrackedGoal = goalByGUID.GUID;
		}
	}

	private void SetStartingRequestCooldown(ulong requestGUID)
	{
		List<AssetSavedGameTakenRequests> takenRequests = SavedGameManager.Instance.CurrentSavedGame.Data.TakenRequests;
		foreach (AssetSavedGameTakenRequests item in takenRequests)
		{
			if (item.RequestGUID == requestGUID)
			{
				item.Timestamp = -1f;
				return;
			}
		}
		takenRequests.Add(new AssetSavedGameTakenRequests
		{
			RequestGUID = requestGUID,
			Timestamp = -1f
		});
	}

	private void SetCompletingRequestCooldown(ulong requestGUID)
	{
		List<AssetSavedGameTakenRequests> takenRequests = SavedGameManager.Instance.CurrentSavedGame.Data.TakenRequests;
		foreach (AssetSavedGameTakenRequests item in takenRequests)
		{
			if (item.RequestGUID == requestGUID)
			{
				item.Timestamp = ParaTime.TotalMinutes;
				return;
			}
		}
		takenRequests.Add(new AssetSavedGameTakenRequests
		{
			RequestGUID = requestGUID,
			Timestamp = ParaTime.TotalMinutes
		});
	}

	public bool CheckCooldownForRequest(ulong requestGUID, float cooldown)
	{
		foreach (AssetSavedGameTakenRequests takenRequest in SavedGameManager.Instance.CurrentSavedGame.Data.TakenRequests)
		{
			if (takenRequest.RequestGUID == requestGUID && (takenRequest.Timestamp == -1f || ParaTime.TotalMinutes - takenRequest.Timestamp < cooldown))
			{
				return false;
			}
		}
		return true;
	}

	public float GetGoalObjectiveProgress(GoalObjective objective, AssetCharacterGoalObjectiveData data)
	{
		float result = 0f;
		if (objective.ObjectiveType == GoalObjectiveType.Want)
		{
			result = ((data.WantData.Status == AssetCharacterWantStatus.Completed) ? 1f : data.WantData.Progress);
		}
		if (objective.ObjectiveType == GoalObjectiveType.Money)
		{
			result = (float)MoneyManager.Instance.Money / (float)objective.MoneyAmount;
		}
		if (objective.ObjectiveType == GoalObjectiveType.Item || objective.ObjectiveType == GoalObjectiveType.SkinnedItem)
		{
			result = (float)InventoryManager.Instance.GetItemInInventoryQuantity(objective.ItemGUID, objective.SkinGUID) / (float)objective.ItemAmount;
		}
		return result;
	}

	public bool IsGoalCompleted(AssetCharacter character, ulong goalGUID)
	{
		if (character.Data.GoalsSaveData == null)
		{
			return false;
		}
		Goals goals = Settings.Get<Goals>();
		if (goals.GetGoalByGUID(goalGUID) == null)
		{
			return false;
		}
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID != goalGUID)
			{
				continue;
			}
			foreach (AssetCharacterGoalObjectiveData objective in goalsSaveDatum.Objectives)
			{
				GoalObjective goalObjectiveByGUID = goals.GetGoalObjectiveByGUID(goalsSaveDatum.GoalGUID, objective.GUID);
				if (goalObjectiveByGUID != null && !(GetGoalObjectiveProgress(goalObjectiveByGUID, objective) >= 1f))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public bool AreAllRewardsCollectedFromGoal(AssetCharacter character, ulong goalGUID)
	{
		if (character.Data.GoalsSaveData == null)
		{
			return false;
		}
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(goalGUID);
		if (goalByGUID == null)
		{
			return false;
		}
		List<GoalReward> rewards = goalByGUID.GetRewards();
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID == goalGUID)
			{
				return rewards.Count == goalsSaveDatum.ClaimedRewards.Count;
			}
		}
		return false;
	}

	public bool IsGoalRewardClaimed(AssetCharacter character, ulong goalGUID, ulong rewardGUID)
	{
		if (character.Data.GoalsSaveData == null)
		{
			return false;
		}
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID == goalGUID)
			{
				return goalsSaveDatum.ClaimedRewards.Contains(rewardGUID);
			}
		}
		return false;
	}

	public void ClaimGoalReward(AssetCharacter character, ulong goalGUID, ulong rewardGUID)
	{
		if (character.Data.GoalsSaveData == null)
		{
			return;
		}
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID == goalGUID)
			{
				goalsSaveDatum.ClaimedRewards.AddUnique(rewardGUID);
				break;
			}
		}
	}

	public AssetCharacterGoalObjectiveData GetGoalObjectiveData(AssetCharacter character, ulong goalGUID, ulong objectiveGUID)
	{
		if (character.Data.GoalsSaveData == null)
		{
			return null;
		}
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID != goalGUID)
			{
				continue;
			}
			foreach (AssetCharacterGoalObjectiveData objective in goalsSaveDatum.Objectives)
			{
				if (objective.GUID == objectiveGUID)
				{
					return objective;
				}
			}
		}
		return null;
	}

	public void CompleteWantInGoal(AssetCharacter character, ulong goalGUID, ulong objectiveGUID)
	{
		if (character.Data.GoalsSaveData == null)
		{
			return;
		}
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID != goalGUID)
			{
				continue;
			}
			foreach (AssetCharacterGoalObjectiveData objective in goalsSaveDatum.Objectives)
			{
				if (objective.GUID == objectiveGUID)
				{
					objective.WantData.Status = AssetCharacterWantStatus.Completed;
					return;
				}
			}
		}
	}

	public AssetCharacter GetRequesterFromGUID(ulong requesterGUID)
	{
		Goals goals = Settings.Get<Goals>();
		AssetCharacter result = null;
		float num = float.MaxValue;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && !character.IsInHousehold && !character.DoNotLoadVisual && CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, goals.RequirementForRequesters))
			{
				ulong num2 = ((character.GUID > requesterGUID) ? (character.GUID - requesterGUID) : (requesterGUID - character.GUID));
				if ((float)num2 < num)
				{
					result = character;
					num = num2;
				}
			}
		}
		return result;
	}

	public ulong GetRequestFromCharacter(ulong requesterGUID)
	{
		foreach (var currentRequest in CurrentRequests)
		{
			if (currentRequest.requester == requesterGUID)
			{
				return currentRequest.request;
			}
		}
		return 0uL;
	}

	public bool NPCHasRequestToTurnInWithAnyHouseholdCharacter(ulong requesterGUID)
	{
		foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID != null && GetFirstCompletableRequestGivenToCharacterByCharacter(characterByGUID, requesterGUID) != 0L)
			{
				return true;
			}
		}
		return false;
	}

	public ulong GetFirstCompletableRequestGivenToCharacterByCharacter(AssetCharacter character, ulong requesterGUID)
	{
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.OfferedBy == requesterGUID && IsGoalCompleted(character, goalsSaveDatum.GoalGUID))
			{
				return goalsSaveDatum.GoalGUID;
			}
		}
		return 0uL;
	}

	public void CancelRequestOrGoal(AssetCharacter character, ulong goalOrRequestGUID, ulong requesterGUID)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(goalOrRequestGUID);
		if (goalByGUID.GoalType == GoalType.LifeGoal)
		{
			for (int num = character.Data.GoalsSaveData.Count - 1; num >= 0; num--)
			{
				if (character.Data.GoalsSaveData[num].GoalGUID == goalOrRequestGUID)
				{
					character.Data.GoalsSaveData.RemoveAt(num);
					break;
				}
			}
		}
		else if (goalByGUID.GoalType == GoalType.Request)
		{
			TurnInRequest(character, goalOrRequestGUID, requesterGUID);
		}
	}

	public void TurnInRequest(AssetCharacter character, ulong requestGUID, ulong requesterGUID)
	{
		SetCompletingRequestCooldown(requestGUID);
		for (int num = character.Data.GoalsSaveData.Count - 1; num >= 0; num--)
		{
			if (character.Data.GoalsSaveData[num].GoalGUID == requestGUID && character.Data.GoalsSaveData[num].OfferedBy == requesterGUID)
			{
				character.Data.GoalsSaveData.RemoveAt(num);
				break;
			}
		}
	}

	public int GetNumberOfGoalNotifications(AssetCharacter character)
	{
		int num = 0;
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			if (!goalsSaveDatum.IsCompletedAndAllRewardsClaimed && (!goalsSaveDatum.HasBeenRead || (goalsSaveDatum.HasBeenCompleted && !AreAllRewardsCollectedFromGoal(character, goalsSaveDatum.GoalGUID))))
			{
				num++;
			}
		}
		return num;
	}
}
