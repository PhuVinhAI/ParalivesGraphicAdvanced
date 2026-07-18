using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class UpdateCharacterActions : ParaSystemBase
{
	public enum OnActionCancelResult
	{
		ContinueCurrentAction,
		RunNextAction,
		MarkInteractionToBeDeleted,
		MarkInteractionPending
	}

	public enum TryTransitionResult
	{
		None,
		KeepRunning,
		RunNextAction
	}

	public enum UpdateCharacterInteractionResult
	{
		Continue,
		RerunCurrentInteraction,
		EndCurrentAction,
		IgnoreCurrentAction,
		DeleteInteraction,
		CancelInteraction
	}

	private readonly List<(AssetCharacter Character, AssetCharacterDataInteraction InteractionToInsert, int InsertAtIndex)> _interactionsToInsertAtUpdateEnd = new List<(AssetCharacter, AssetCharacterDataInteraction, int)>();

	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		Actions actionsSetting = Settings.Get<Actions>();
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = assetCharacter.Data.CurrentInteractionsInQueue;
			int num = 0;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.ToBeStarted)
				{
					CreateCharacterInteraction(assetCharacter, assetCharacterDataInteraction);
				}
				if (assetCharacterDataInteraction.IsCancelling && UpdateCancelCharacterInteraction(assetCharacter, assetCharacterDataInteraction) == OnActionCancelResult.MarkInteractionToBeDeleted)
				{
					assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeDeleted;
				}
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running)
				{
					UpdateCharacterInteractionResult updateCharacterInteractionResult = UpdateCharacterInteraction(actionsSetting, assetCharacter, assetCharacterDataInteraction, j);
					switch (updateCharacterInteractionResult)
					{
					case UpdateCharacterInteractionResult.RerunCurrentInteraction:
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(assetCharacter, assetCharacterDataInteraction, $"was marked as {updateCharacterInteractionResult}", "Update", 57, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						j--;
						break;
					case UpdateCharacterInteractionResult.DeleteInteraction:
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(assetCharacter, assetCharacterDataInteraction, $"was marked as {updateCharacterInteractionResult}", "Update", 62, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeDeleted;
						break;
					case UpdateCharacterInteractionResult.CancelInteraction:
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(assetCharacter, assetCharacterDataInteraction, $"was marked as {updateCharacterInteractionResult}", "Update", 67, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.Cancelling;
						break;
					}
				}
				else if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Cancelling)
				{
					assetCharacterDataInteraction.IsCancelling = true;
					OnActionCancelResult onActionCancelResult = CancelCharacterInteraction(actionsSetting, assetCharacter, assetCharacterDataInteraction);
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(assetCharacter, assetCharacterDataInteraction, $"was cancelled and marked as {onActionCancelResult}", "Update", 75, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					switch (onActionCancelResult)
					{
					case OnActionCancelResult.MarkInteractionToBeDeleted:
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeDeleted;
						break;
					case OnActionCancelResult.ContinueCurrentAction:
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.Running;
						j--;
						break;
					case OnActionCancelResult.MarkInteractionPending:
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.Pending;
						break;
					}
				}
				num++;
			}
		}
		foreach (var (assetCharacter2, item, num2) in _interactionsToInsertAtUpdateEnd)
		{
			if (num2 == -1)
			{
				assetCharacter2.Data.CurrentInteractionsInQueue.Add(item);
			}
			else if (num2 >= assetCharacter2.Data.CurrentInteractionsInQueue.Count)
			{
				assetCharacter2.Data.CurrentInteractionsInQueue.Add(item);
			}
			else
			{
				assetCharacter2.Data.CurrentInteractionsInQueue.Insert(num2, item);
			}
		}
		_interactionsToInsertAtUpdateEnd.Clear();
	}

	private void CreateCharacterInteraction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction)
	{
		interaction.CurrentActionList = new List<CurrentAction>();
		interaction.State = AssetCharacterDataInteractionState.Running;
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interaction.InteractionSettingGUID);
		if (interactionByGUID == null)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"Can't find interaction {interaction.InteractionSettingGUID}, not added.", "CreateCharacterInteraction", 118, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			UnityEngine.Debug.LogError($"Can't find interaction {interaction.InteractionSettingGUID}, not added.");
			return;
		}
		if (interactionByGUID.ActionGUID == 0L)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"Can't find action {interactionByGUID.ActionGUID}, not added.", "CreateCharacterInteraction", 124, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			UnityEngine.Debug.LogError($"Interaction {interactionByGUID.DisplayName} ({interactionByGUID.ActionGUID}) Has no action.");
			return;
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"Creating interaction {interactionByGUID.DisplayName}({interactionByGUID.ActionGUID}) on target {interaction.Target}.", "CreateCharacterInteraction", 129, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		AddAction(interaction, -1, interactionByGUID.ActionGUID);
		interaction.CurrentActionListIndex = 0;
		interaction.IsActionPerformedVisually = true;
	}

	private UpdateCharacterInteractionResult UpdateCharacterInteraction(Actions actionsSetting, AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, int interactionIndex)
	{
		if (interaction.CurrentActionListIndex >= interaction.CurrentActionList.Count)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"CurrentActionListIndex is out of bound ({interaction.CurrentActionListIndex} >= {interaction.CurrentActionList.Count}), deleting interaction", "UpdateCharacterInteraction", 140, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return UpdateCharacterInteractionResult.DeleteInteraction;
		}
		CurrentAction currentAction = interaction.CurrentActionList[interaction.CurrentActionListIndex];
		ActionUnit actionByGUID = actionsSetting.GetActionByGUID(currentAction.ActionSettingGUID);
		if (actionByGUID == null)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"Action {currentAction.ActionSettingGUID} not found", "UpdateCharacterInteraction", 149, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			UnityEngine.Debug.LogError($"Interaction {Settings.Get<Interactions>().GetInteractionByGUID(interaction.InteractionSettingGUID)?.DisplayName} refers NULL action with GUID {currentAction.ActionSettingGUID}");
			return UpdateCharacterInteractionResult.CancelInteraction;
		}
		if (interaction.ForceInjectActionGUID != 0)
		{
			ActionUnit actionByGUID2 = actionsSetting.GetActionByGUID(interaction.ForceInjectActionGUID);
			if (actionByGUID2 != null)
			{
				AddAction(interaction, interaction.CurrentActionListIndex, interaction.ForceInjectActionGUID);
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, "Force injected action " + actionByGUID2.DisplayName + " instead of current action " + actionByGUID.DisplayName, "UpdateCharacterInteraction", 160, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				interaction.ForceInjectActionGUID = 0uL;
				return UpdateCharacterInteractionResult.RerunCurrentInteraction;
			}
			interaction.ForceInjectActionGUID = 0uL;
			UnityEngine.Debug.LogError($"Can't find action with GUID {interaction.ForceInjectActionGUID} to force inject");
		}
		if (currentAction.State == AssetCharacterDataCurrentActionState.Done)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, "Action " + actionByGUID.DisplayName + " is already done, moving to the next action", "UpdateCharacterInteraction", 173, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			interaction.CurrentActionListIndex++;
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (actionByGUID.Type == ActionUnitType.Sequence)
		{
			UpdateSocialActivityActionStarted(characterAsset, interaction, actionByGUID);
			SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
			int num = interaction.CurrentActionListIndex + 1;
			ActionUnitBackpack[] items = actionByGUID.Items;
			foreach (ActionUnitBackpack actionUnitBackpack in items)
			{
				AddAction(interaction, num++, actionUnitBackpack.ActionUnit);
			}
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Unwraping sequence {actionByGUID.DisplayName} into {actionByGUID?.Items.Count() ?? 0} actions", "UpdateCharacterInteraction", 186, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			interaction.CurrentActionListIndex++;
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (actionByGUID.Type == ActionUnitType.PickFromSuccessRate)
		{
			SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
			UpdateSocialActivityActionStarted(characterAsset, interaction, actionByGUID);
			SolvePickFromSuccessRateContainer(characterAsset, interaction, actionByGUID);
			interaction.CurrentActionListIndex++;
			return UpdateCharacterInteractionResult.Continue;
		}
		if (actionByGUID.Type == ActionUnitType.SocialGroupActivity)
		{
			return UpdateSocialGroupActivity(characterAsset, interaction, currentAction, actionByGUID);
		}
		if (actionByGUID.Type == ActionUnitType.Single)
		{
			if (!currentAction.HasDoneOnStart)
			{
				if (!currentAction.HasDoneOnPreStart)
				{
					currentAction.HasDoneOnPreStart = true;
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action " + actionByGUID.DisplayName + " doing PreStart", "UpdateCharacterInteraction", 215, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					CharacterManager.Instance.ProcessOutcomes(characterAsset, interaction, currentAction, actionByGUID, ActionTiming.Prestart, delegate(string msg)
					{
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, msg, "UpdateCharacterInteraction", 216, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					});
					UpdateCharacterInteractionResult updateCharacterInteractionResult = OnActionPreStart(characterAsset, interaction, interactionIndex, actionsSetting, actionByGUID, currentAction);
					switch (updateCharacterInteractionResult)
					{
					case UpdateCharacterInteractionResult.EndCurrentAction:
						OnActionEnd(characterAsset, interaction, currentAction, actionByGUID);
						return CompleteTheAction(characterAsset, interaction, currentAction, actionByGUID);
					case UpdateCharacterInteractionResult.IgnoreCurrentAction:
						return CompleteTheAction(characterAsset, interaction, currentAction, actionByGUID);
					default:
						return updateCharacterInteractionResult;
					case UpdateCharacterInteractionResult.Continue:
						break;
					}
				}
				OnActionStart(characterAsset, interaction, actionByGUID, currentAction);
			}
			UpdateCharacterInteractionResult updateCharacterInteractionResult2 = OnActionUpdate(characterAsset, interaction, actionByGUID, currentAction);
			switch (updateCharacterInteractionResult2)
			{
			case UpdateCharacterInteractionResult.EndCurrentAction:
				OnActionEnd(characterAsset, interaction, currentAction, actionByGUID);
				return CompleteTheAction(characterAsset, interaction, currentAction, actionByGUID);
			case UpdateCharacterInteractionResult.IgnoreCurrentAction:
				return CompleteTheAction(characterAsset, interaction, currentAction, actionByGUID);
			default:
				return updateCharacterInteractionResult2;
			case UpdateCharacterInteractionResult.Continue:
				if (ShouldActionComplete(characterAsset, interaction, actionByGUID, currentAction))
				{
					OnActionEnd(characterAsset, interaction, currentAction, actionByGUID);
					return CompleteTheAction(characterAsset, interaction, currentAction, actionByGUID);
				}
				return UpdateCharacterInteractionResult.Continue;
			}
		}
		if (actionByGUID.Type == ActionUnitType.Skinned)
		{
			UpdateSocialActivityActionStarted(characterAsset, interaction, actionByGUID);
			SkinProperty property = Settings.Get<Skins>().GetSkinByGUID(interaction.SkinGUID).GetProperty(actionByGUID.SkinTag);
			if (property != null)
			{
				int num2 = interaction.CurrentActionListIndex + 1;
				for (int num3 = 0; num3 < property.SkinnedSteps.Length; num3++)
				{
					AddAction(interaction, num2++, property.SkinnedSteps[num3].ActionUnit).Data.SkinnedActionStep = num3;
				}
			}
			SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
			interaction.CurrentActionListIndex++;
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (actionByGUID.Type == ActionUnitType.SkinnedStepBasedOnItemState)
		{
			UpdateSocialActivityActionStarted(characterAsset, interaction, actionByGUID);
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(interaction.ItemCreatedInstanceID);
			int num4 = 0;
			if (itemByInstanceID.StateValues.ContainsKey(actionByGUID.ItemStateSkinStepValue))
			{
				num4 = (int)itemByInstanceID.StateValues[actionByGUID.ItemStateSkinStepValue];
			}
			SkinProperty property2 = Settings.Get<Skins>().GetSkinByGUID(interaction.SkinGUID).GetProperty(actionByGUID.SkinTag);
			if (property2 != null)
			{
				for (int num5 = num4; num5 < property2.SkinnedSteps.Length; num5++)
				{
					AddAction(interaction, -1, property2.SkinnedSteps[num5].ActionUnit).Data.SkinnedActionStep = num5;
				}
			}
			interaction.CurrentActionListIndex++;
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (actionByGUID.Type == ActionUnitType.SwitchOnContextRequirement)
		{
			SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
			if (actionByGUID.Items.Length != actionByGUID.SwitchRequirements.Length)
			{
				UnityEngine.Debug.LogError($"Action {actionByGUID.DisplayName} has a different number of items ({actionByGUID.Items.Length}) than switch requirements({actionByGUID.SwitchRequirements.Length}).");
				return UpdateCharacterInteractionResult.DeleteInteraction;
			}
			UpdateSocialActivityActionStarted(characterAsset, interaction, actionByGUID);
			ContextData data = new ContextData
			{
				CharacterGUID = characterAsset.GUID,
				OtherCharacterGUID = interaction.TargetCharacterGUID,
				ItemInstanceID = interaction.ItemInstanceID,
				SocialGroupGUID = interaction.SocialGroupGUID
			};
			for (int num6 = 0; num6 < actionByGUID.SwitchRequirements.Length; num6++)
			{
				if (ContextEvaluationManager.Instance.Evaluate(actionByGUID.SwitchRequirements[num6], data))
				{
					ulong actionUnit = actionByGUID.Items[num6].ActionUnit;
					CurrentAction currentAction2 = AddAction(interaction, interaction.CurrentActionListIndex + 1, actionUnit);
					string controlPanelDisplayName = ContextEvaluationManager.Instance.GetControlPanelDisplayName(actionByGUID.SwitchRequirements[num6]);
					ActionUnit actionByGUID3 = actionsSetting.GetActionByGUID(actionUnit);
					string arg = ((actionByGUID3 == null) ? "Unknown" : actionByGUID3.DisplayName);
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Switched to index {num6}, action {arg} because switch requirement {controlPanelDisplayName} was met", "UpdateCharacterInteraction", 319, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					interaction.CurrentActionListIndex++;
					currentAction2.Data = currentAction.Data.Copy();
					return UpdateCharacterInteractionResult.RerunCurrentInteraction;
				}
			}
			AddAction(interaction, interaction.CurrentActionListIndex + 1, actionsSetting.DefaultHangoutAction);
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "No switch requirement was met for action " + actionByGUID.DisplayName + ". Adding default hangout action.", "UpdateCharacterInteraction", 328, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			interaction.CurrentActionListIndex++;
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		throw new NotImplementedException($"Action {actionByGUID.DisplayName} use action type {actionByGUID.Type} not supported");
	}

	private UpdateCharacterInteractionResult UpdateSocialGroupActivity(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(interaction.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "SocialGroup not found, deleting interaction", "UpdateSocialGroupActivity", 343, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return UpdateCharacterInteractionResult.DeleteInteraction;
		}
		SocialGroupInteraction interactionByGUID = socialGroupByGUID.GetInteractionByGUID(interaction.GUID);
		if (interactionByGUID == null)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "currentSocialInteraction not found, deleting interaction", "UpdateSocialGroupActivity", 350, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return UpdateCharacterInteractionResult.DeleteInteraction;
		}
		if (interactionByGUID.CurrentActivity == null)
		{
			List<ulong> actions = actionUnit.Items.Select((ActionUnitBackpack x) => x.ActionUnit).ToList();
			SocialGroupActivityManager.Instance.CreateSocialGroupActivityInGroup(socialGroupByGUID, interactionByGUID, actions, actionUnit.SocialActivityType, interaction.ClickedWorldPosition, interaction.ItemInstanceID, actionUnit.SocialActivityItemFinderRule, actionUnit.HasToUseTheSameItem, actionUnit.SkipWaitingPreActivityForCharacterCondition);
		}
		SocialGroupActivity.CharacterState characterState = interactionByGUID.CurrentActivity.GetCharacterState(characterAsset.GUID);
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"SocialGroupActivity, CurrentActivityState: {characterState}", "UpdateSocialGroupActivity", 361, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		return characterState switch
		{
			SocialGroupActivity.CharacterState.None => UpdateCharacterInteractionResult.CancelInteraction, 
			SocialGroupActivity.CharacterState.PreJoin => TryAddSocialGroupActivityAction(characterAsset, interaction, currentAction, socialGroupByGUID, actionUnit, interactionByGUID, characterState), 
			SocialGroupActivity.CharacterState.DoingActivity => UpdateSocialGroupActivityOnDoingActivity(characterAsset, interaction, currentAction, socialGroupByGUID, actionUnit, interactionByGUID), 
			SocialGroupActivity.CharacterState.WaitingAfterActivity => UpdateSocialGroupActivityWaitingAfterActivity(characterAsset, interaction, currentAction, socialGroupByGUID, actionUnit, interactionByGUID), 
			SocialGroupActivity.CharacterState.Done => UpdateSocialGroupActivityDone(characterAsset, interaction, currentAction), 
			_ => throw new NotImplementedException($"Character state {characterState} not supported"), 
		};
	}

	private UpdateCharacterInteractionResult UpdateSocialGroupActivityWaitingAfterActivity(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, ActionUnit actionUnit, SocialGroupInteraction currentSocialInteraction)
	{
		if (actionUnit.SocialActivityType == SocialActivityType.Performer)
		{
			if (currentSocialInteraction.CurrentActivity.LeaderIsDoneWithActivity)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Leader is done with the activity, deleting interaction", "UpdateSocialGroupActivityWaitingAfterActivity", 382, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return UpdateCharacterInteractionResult.DeleteInteraction;
			}
			UnityEngine.Debug.Log($"{characterAsset.Data.FirstName} is waiting for the leader {currentSocialInteraction.CurrentActivity.LeaderCharacterGUID} in social group {interaction.SocialGroupGUID} to finish their activity");
			return UpdateCharacterInteractionResult.Continue;
		}
		return UpdateCharacterInteractionResult.Continue;
	}

	private UpdateCharacterInteractionResult UpdateSocialGroupActivityDone(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction)
	{
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "CharacterState.Done, deleting interaction", "UpdateSocialGroupActivityDone", 397, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		return UpdateCharacterInteractionResult.DeleteInteraction;
	}

	private UpdateCharacterInteractionResult UpdateSocialGroupActivityOnDoingActivity(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, ActionUnit actionUnit, SocialGroupInteraction socialGroupInteraction)
	{
		if (interaction.SocialGroupIsSolo && !actionUnit.KeepSocialActivityWhenAlone)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Solo social group, deleting interaction", "UpdateSocialGroupActivityOnDoingActivity", 406, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return UpdateCharacterInteractionResult.DeleteInteraction;
		}
		if (socialGroupInteraction.CurrentActivity.LeaderCharacterGUID == characterAsset.GUID && actionUnit.SocialActivityType == SocialActivityType.Performer && socialGroupInteraction.CurrentActivity.LeaderIsDoingActivity)
		{
			socialGroupInteraction.CurrentActivity.LeaderIsDoingActivity = false;
			socialGroupInteraction.CurrentActivity.LeaderIsDoneWithActivity = true;
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Leader is done with the activity", "UpdateSocialGroupActivityOnDoingActivity", 416, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return UpdateCharacterInteractionResult.DeleteInteraction;
		}
		Settings.Get<Actions>();
		if (actionUnit.SocialActivityType == SocialActivityType.RepeatAndEachTurn)
		{
			if (socialGroupInteraction.CurrentActivity.RoundRobinLeaderOrder.Count == 0)
			{
				socialGroupInteraction.CurrentActivity.RoundRobinLeaderOrder.AddRange(socialGroup.CharactersInGroup);
			}
			int index = (socialGroupInteraction.CurrentActivity.RoundRobinLeaderOrder.IndexOf(socialGroupInteraction.CurrentActivity.LeaderCharacterGUID) + 1) % socialGroupInteraction.CurrentActivity.RoundRobinLeaderOrder.Count;
			Logger<UpdateCharacterActions>.GetLogger()?.LogSocialGroup(socialGroup, $"Leader {socialGroupInteraction.CurrentActivity.LeaderCharacterGUID} is done, switching to next leader {socialGroupInteraction.CurrentActivity.RoundRobinLeaderOrder[index]}", "UpdateSocialGroupActivityOnDoingActivity", 431, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			socialGroupInteraction.CurrentActivity.LeaderCharacterGUID = socialGroupInteraction.CurrentActivity.RoundRobinLeaderOrder[index];
			socialGroupInteraction.CurrentActivity.LeaderIsDoingActivity = false;
			interaction.UsedItem = ItemIDAndSlotOption.None;
			interaction.TargetItem = ItemIDAndSlotOption.None;
			socialGroupInteraction.CurrentActivity.SetCharacterState(characterAsset.GUID, SocialGroupActivity.CharacterState.PreJoin);
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Leader is done, setting to rejoin the activity", "UpdateSocialGroupActivityOnDoingActivity", 438, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		socialGroupInteraction.CurrentActivity.SetCharacterState(characterAsset.GUID, SocialGroupActivity.CharacterState.WaitingAfterActivity);
		interaction.SocialClusterIndex++;
		AddWaitForOthersHangoutAction(characterAsset, interaction, currentAction, socialGroup, socialGroupInteraction);
		return UpdateCharacterInteractionResult.RerunCurrentInteraction;
	}

	private void AddWaitForOthersHangoutAction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction)
	{
		interaction.ClickedWorldPosition = currentSocialInteraction.CurrentActivity.HangoutLocation;
		interaction.ItemInstanceID = -1;
		interaction.UsedItem = ItemIDAndSlotOption.None;
		interaction.TargetItem = ItemIDAndSlotOption.None;
		ulong waitForOthersHangoutActionForActivity = Settings.Get<SocialClusters>().WaitForOthersHangoutActionForActivity;
		AddAction(interaction, interaction.CurrentActionListIndex, waitForOthersHangoutActionForActivity);
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Added {Settings.Get<Actions>().GetActionByGUID(waitForOthersHangoutActionForActivity).DisplayName} to wait for others in social group {interaction.SocialGroupGUID}", "AddWaitForOthersHangoutAction", 471, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
	}

	private UpdateCharacterInteractionResult TryAddSocialGroupActivityAction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, ActionUnit actionUnit, SocialGroupInteraction currentSocialInteraction, SocialGroupActivity.CharacterState characterCurrentActivityState)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interaction.InteractionSettingGUID);
		if (!CharacterManager.Instance.AnyCharacterHasCharacterRequirement(new ulong[1] { characterAsset.GUID }, interactionByGUID.CharacterRequirement))
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Character doesn't meet the character requirement of the interaction {interactionByGUID.DisplayName}, setting as {SocialGroupActivity.CharacterState.WaitingAfterActivity} with activity", "TryAddSocialGroupActivityAction", 480, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			currentSocialInteraction.CurrentActivity.SetCharacterState(characterAsset.GUID, SocialGroupActivity.CharacterState.WaitingAfterActivity);
			interaction.SocialClusterIndex++;
			AddWaitForOthersHangoutAction(characterAsset, interaction, currentAction, socialGroup, currentSocialInteraction);
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		CurrentAction currentAction2 = currentSocialInteraction.CurrentActivity.SocialActivityType switch
		{
			SocialActivityType.Default => TryAddSocialGroupActivityDefault(characterAsset, interaction, currentAction, socialGroup, currentSocialInteraction), 
			SocialActivityType.Performer => TryAddSocialGroupActivityPerformer(characterAsset, interaction, currentAction, socialGroup, currentSocialInteraction), 
			SocialActivityType.UNUSED => TryAddSocialGroupActivityUseItemTogether(characterAsset, interaction, currentAction, socialGroup, currentSocialInteraction), 
			SocialActivityType.RepeatAndEachTurn => TryAddSocialGroupActivityRepeatAndEachTheirTurn(characterAsset, interaction, currentAction, socialGroup, currentSocialInteraction), 
			_ => throw new NotImplementedException($"SocialActivityType {actionUnit.SocialActivityType} not supported"), 
		};
		if (currentAction2 != null)
		{
			ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(currentAction2.ActionSettingGUID);
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Added action {actionByGUID.DisplayName} on item {interaction.ItemInstanceID}", "TryAddSocialGroupActivityAction", 499, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			if (characterCurrentActivityState == SocialGroupActivity.CharacterState.WaitingBeforeActivity)
			{
				SetCurrentActionToDone(characterAsset, interaction, currentAction, actionUnit);
			}
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (actionUnit.LeaveGroupIfCantFindTarget)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Leaving Group {interaction.SocialGroupGUID} because can't Find Target ", "TryAddSocialGroupActivityAction", 509, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(interaction.SocialGroupGUID, characterAsset.GUID);
			return UpdateCharacterInteractionResult.CancelInteraction;
		}
		if (characterCurrentActivityState == SocialGroupActivity.CharacterState.PreJoin)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Waiting until a target is available ", "TryAddSocialGroupActivityAction", 515, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			currentSocialInteraction.CurrentActivity.SetCharacterState(characterAsset.GUID, SocialGroupActivity.CharacterState.WaitingBeforeActivity);
			AddWaitForOthersHangoutAction(characterAsset, interaction, currentAction, socialGroup, currentSocialInteraction);
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		return UpdateCharacterInteractionResult.Continue;
	}

	private CurrentAction TryAddSocialGroupActivityDefault(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction)
	{
		Actions actions = Settings.Get<Actions>();
		LogStringBuilder logStringBuilder = (Settings.Get<Loggers>().LogCharacterActions ? new LogStringBuilder() : null);
		ActionUnit[] array = new ActionUnit[currentSocialInteraction.CurrentActivity.Actions.Count];
		List<(ActionUnit, int)> list = new List<(ActionUnit, int)>();
		logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg("Trying to add action for Social Activity of type (Default) with actions : ", 533, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
		for (int i = 0; i < currentSocialInteraction.CurrentActivity.Actions.Count; i++)
		{
			ulong gUID = currentSocialInteraction.CurrentActivity.Actions[i];
			array[i] = actions.GetActionByGUID(gUID);
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg($" - {array[i].DisplayName} (GUID: {array[i].GUID})", 539, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
		}
		LogStringBuilder logStringBuilder2 = new LogStringBuilder();
		ContextData contextData = new ContextData
		{
			CharacterGUID = characterAsset.GUID,
			OtherCharacterGUID = 0uL,
			ItemInstanceID = -1,
			LogStringBuilder = logStringBuilder2
		};
		if (currentSocialInteraction.CurrentActivity.SkipWaitingPreActivityForCharacterCondition != null && ContextEvaluationManager.Instance.Evaluate(currentSocialInteraction.CurrentActivity.SkipWaitingPreActivityForCharacterCondition, contextData))
		{
			if (logStringBuilder != null)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, logStringBuilder.ToString(), "TryAddSocialGroupActivityDefault", 550, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			}
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, Logger<UpdateCharacterActions>.GetUrledMsg("SkipWaitingPreActivityForCharacterCondition is met, character will skip waiting and directly start the activity", 551, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"), "TryAddSocialGroupActivityDefault", 551, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			currentSocialInteraction.CurrentActivity.SetCharacterState(characterAsset.GUID, SocialGroupActivity.CharacterState.WaitingAfterActivity);
			return null;
		}
		int num = interaction.ItemInstanceID;
		if (currentSocialInteraction.CurrentActivity.HasToUseTheSameItem && currentSocialInteraction.CurrentActivity.TargetItemInstanceID != -1)
		{
			num = currentSocialInteraction.CurrentActivity.TargetItemInstanceID;
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg($"Activity has HasToUseTheSameItem true, using target item from activity {num} instead of interaction target item {interaction.ItemInstanceID}", 562, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
		}
		else
		{
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg($"Activity has HasToUseTheSameItem false, using interaction target item {interaction.ItemInstanceID}", 566, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
		}
		ActionUnit[] array2;
		if (num != -1)
		{
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg($"Trying to find an action that can use the target item {num} with item finder rules", 571, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
			array2 = array;
			foreach (ActionUnit actionUnit in array2)
			{
				var (navigateToFirstActionWithItemFinderResult, actionUnit2) = ItemFinderRuleManager.NavigateToFirstActionWithItemFinder(actionUnit, interaction.SkinGUID, contextData);
				logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg(string.Format("Trying to find item for action {0}, result was {1}, itemFinderingAction was {2} with item finder rule {3}", actionUnit.DisplayName, navigateToFirstActionWithItemFinderResult, (actionUnit2 == null) ? "null" : actionUnit2.DisplayName, (actionUnit2 == null) ? "" : actionUnit2.ItemFinderRule.ToString()), 575, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
				if (navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found)
				{
					logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError($" - Can't find itemFinder SubAction for action {actionUnit.DisplayName} with item finder rule {actionUnit.ItemFinderRule}, result was {navigateToFirstActionWithItemFinderResult}", 578, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
					continue;
				}
				if (actionUnit2.RequiredSlotType == 0L && actionUnit2.ItemFinderRule == 0L)
				{
					CurrentAction result = AddActivityAction(characterAsset, interaction, currentAction, actionUnit, -1, currentSocialInteraction);
					logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgGood(" - Closest action " + actionUnit.DisplayName + " on no item", 585, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
					if (logStringBuilder != null)
					{
						Logger<UpdateCharacterActions> logger = Logger<UpdateCharacterActions>.GetLogger();
						if (logger == null)
						{
							return result;
						}
						logger.LogCharacterAction(characterAsset, interaction, currentAction, logStringBuilder.ToString(), "TryAddSocialGroupActivityDefault", 587, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					}
					return result;
				}
				LogStringBuilder logStringBuilder3 = (Settings.Get<Loggers>().LogCharacterActions ? new LogStringBuilder() : null);
				if (IsItemFreeAndUsable(num, actionUnit2.ItemFinderRule, actionUnit2.RequiredSlotType, logStringBuilder3))
				{
					CurrentAction currentAction2 = AddActivityAction(characterAsset, interaction, currentAction, actionUnit, num, currentSocialInteraction);
					currentAction2.Data.SkipSocialClusters = true;
					logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgGood($" - Closest action {actionUnit.DisplayName} on target item {num} is free and usable", 596, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
					if (logStringBuilder != null)
					{
						Logger<UpdateCharacterActions> logger2 = Logger<UpdateCharacterActions>.GetLogger();
						if (logger2 == null)
						{
							return currentAction2;
						}
						logger2.LogCharacterAction(characterAsset, interaction, currentAction, logStringBuilder.ToString(), "TryAddSocialGroupActivityDefault", 598, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					}
					return currentAction2;
				}
				if (logStringBuilder3 != null)
				{
					logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError($" - Closest action {actionUnit.DisplayName} on target item {num} is not free and usable for action {actionUnit.DisplayName} because : ...", 605, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
					logStringBuilder?.AppendLine(logStringBuilder3.ToString());
				}
			}
			if (currentSocialInteraction.CurrentActivity.HasToUseTheSameItem)
			{
				logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError($"No action found that can use the target item {num} while HasToUseTheSameItem is true, can't join the activity", 613, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
				if (logStringBuilder != null)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, logStringBuilder.ToString(), "TryAddSocialGroupActivityDefault", 615, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
				return null;
			}
		}
		logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg($"Trying to find an action that can use any item with item finder rules because no actions can use the target item {num} or no target item was specified", 620, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
		array2 = array;
		foreach (ActionUnit actionUnit3 in array2)
		{
			var (navigateToFirstActionWithItemFinderResult2, actionUnit4) = ItemFinderRuleManager.NavigateToFirstActionWithItemFinder(actionUnit3, interaction.SkinGUID, contextData);
			switch (navigateToFirstActionWithItemFinderResult2)
			{
			case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.ActionRequiresNoItemFinder:
				logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgGood("Adding candidate action " + actionUnit3.DisplayName + " has it doesn't require Item", 627, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
				list.Add((actionUnit3, -1));
				break;
			default:
				logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError($"Trying to find item for action {actionUnit3.DisplayName} with item finder rule {actionUnit3.ItemFinderRule}, result was {navigateToFirstActionWithItemFinderResult2}", 633, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
				break;
			case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found:
			{
				int num2 = FindItemToTarget(characterAsset, interaction, currentAction, actionUnit4, currentSocialInteraction);
				if (num2 != -1)
				{
					logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgGood($" - Candidate action {actionUnit3.DisplayName} with itemfinder SubAction {actionUnit4.DisplayName} found item candidate item {num2}", 640, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, string.Format("Social Activity({0}), Action {1} with itemfinder SubAction {2} found item candidate item found is {3}", "Default", actionUnit3.DisplayName, actionUnit4.DisplayName, num2), "TryAddSocialGroupActivityDefault", 641, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					list.Add((actionUnit3, num2));
				}
				else
				{
					logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError(" - Candidate action " + actionUnit3.DisplayName + " with itemfinder SubAction " + actionUnit4.DisplayName + " can't find any item", 646, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
				}
				break;
			}
			}
		}
		float num3 = float.MaxValue;
		(ActionUnit, int) tuple3 = list.FirstOrDefault();
		if (tuple3.Item1 != null && tuple3.Item2 != -1)
		{
			num3 = Vector3.Distance(ItemManager.Instance.GetItemByInstanceID(tuple3.Item2).transform.position, interaction.ClickedWorldPosition);
		}
		for (int k = 1; k < list.Count; k++)
		{
			(ActionUnit, int) tuple4 = list[k];
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(tuple4.Item2);
			float num4 = ((!(itemByInstanceID == null)) ? Vector3.Distance(itemByInstanceID.transform.position, interaction.ClickedWorldPosition) : float.MaxValue);
			if (num4 < num3)
			{
				num3 = num4;
				tuple3 = tuple4;
			}
		}
		if (tuple3.Item1 == null)
		{
			return null;
		}
		if (logStringBuilder != null)
		{
			string text = ((tuple3.Item2 != -1) ? $" on item {tuple3.Item2}" : " with no item");
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgGood("->Closest action is " + tuple3.Item1.DisplayName + text, 688, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, logStringBuilder.ToString(), "TryAddSocialGroupActivityDefault", 689, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		CurrentAction currentAction3 = AddActivityAction(characterAsset, interaction, currentAction, tuple3.Item1, tuple3.Item2, currentSocialInteraction);
		if (tuple3.Item2 != -1)
		{
			currentAction3.Data.SkipSocialClusters = true;
		}
		return currentAction3;
	}

	private CurrentAction TryAddSocialGroupActivityPerformer(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction)
	{
		Actions actions = Settings.Get<Actions>();
		if (currentSocialInteraction.CurrentActivity.LeaderCharacterGUID == characterAsset.GUID)
		{
			ActionUnit actionByGUID = actions.GetActionByGUID(currentSocialInteraction.CurrentActivity.Actions[0]);
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Leader {characterAsset.GUID} trying to do action {actionByGUID.DisplayName}", "TryAddSocialGroupActivityPerformer", 707, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return TryAddActionFromActivity(characterAsset, interaction, currentAction, actionByGUID, currentSocialInteraction);
		}
		foreach (ulong item in currentSocialInteraction.CurrentActivity.Actions.Skip(1))
		{
			ActionUnit actionByGUID2 = actions.GetActionByGUID(item);
			CurrentAction currentAction2 = TryAddActionFromActivity(characterAsset, interaction, currentAction, actionByGUID2, currentSocialInteraction);
			if (currentAction2 != null)
			{
				return currentAction2;
			}
		}
		return null;
	}

	private CurrentAction TryAddSocialGroupActivityUseItemTogether(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction)
	{
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(currentSocialInteraction.CurrentActivity.Actions[0]);
		if (actionByGUID.RequiredSlotType == 0L || actionByGUID.ItemFinderRule == 0L)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Action " + actionByGUID.DisplayName + " has no RequiredSlotType or no ItemFinderRule, adding the action", "TryAddSocialGroupActivityUseItemTogether", 731, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return null;
		}
		if (currentSocialInteraction.CurrentActivity.TargetItemInstanceID == 0)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Action " + actionByGUID.DisplayName + " has no target item, adding the action", "TryAddSocialGroupActivityUseItemTogether", 737, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return null;
		}
		return TryAddActionFromActivity(characterAsset, interaction, currentAction, actionByGUID, currentSocialInteraction);
	}

	private CurrentAction TryAddSocialGroupActivityRepeatAndEachTheirTurn(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction)
	{
		Actions actions = Settings.Get<Actions>();
		if (currentSocialInteraction.CurrentActivity.LeaderCharacterGUID == characterAsset.GUID)
		{
			ActionUnit actionByGUID = actions.GetActionByGUID(currentSocialInteraction.CurrentActivity.Actions[0]);
			bool flag = currentSocialInteraction.CurrentActivity.Actions.Contains(currentAction.ActionSettingGUID);
			CurrentAction currentAction2 = TryAddActionFromActivity(characterAsset, interaction, currentAction, actionByGUID, currentSocialInteraction);
			if (currentAction2 != null)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, New Leader {characterAsset.GUID} to do action {actionByGUID.DisplayName}", "TryAddSocialGroupActivityRepeatAndEachTheirTurn", 757, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				if (flag)
				{
					SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
				}
				return currentAction2;
			}
			UnityEngine.Debug.Log($"Social Activity, Leader {characterAsset.GUID} can't find an action to do, what to do ?!?");
		}
		foreach (ulong item in currentSocialInteraction.CurrentActivity.Actions.Skip(1))
		{
			ActionUnit actionByGUID2 = actions.GetActionByGUID(item);
			CurrentAction currentAction3 = TryAddActionFromActivity(characterAsset, interaction, currentAction, actionByGUID2, currentSocialInteraction);
			if (currentAction3 != null)
			{
				return currentAction3;
			}
		}
		return null;
	}

	private CurrentAction TryAddActionFromActivity(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit, SocialGroupInteraction currentSocialInteraction)
	{
		if (actionUnit.RequiredSlotType == 0L || actionUnit.ItemFinderRule == 0L)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Action " + actionUnit.DisplayName + " has no RequiredSlotType or no ItemFinderRule.", "TryAddActionFromActivity", 783, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			int targetItem = ((currentSocialInteraction.CurrentActivity != null) ? currentSocialInteraction.CurrentActivity.TargetItemInstanceID : (-1));
			return AddActivityAction(characterAsset, interaction, currentAction, actionUnit, targetItem, currentSocialInteraction);
		}
		int num = FindItemToTarget(characterAsset, interaction, currentAction, actionUnit, currentSocialInteraction);
		if (num == -1)
		{
			return null;
		}
		return AddActivityAction(characterAsset, interaction, currentAction, actionUnit, num, currentSocialInteraction);
	}

	private CurrentAction AddActivityAction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit, int targetItem, SocialGroupInteraction currentSocialInteraction)
	{
		interaction.ItemInstanceID = targetItem;
		interaction.UsedItem = ItemIDAndSlotOption.None;
		interaction.TargetItem = ItemIDAndSlotOption.None;
		CurrentAction result = AddAction(interaction, interaction.CurrentActionListIndex, actionUnit.GUID);
		currentSocialInteraction.CurrentActivity.SetCharacterAction(characterAsset.GUID, actionUnit.GUID);
		currentSocialInteraction.CurrentActivity.SetCharacterState(characterAsset.GUID, SocialGroupActivity.CharacterState.MovingToActivity);
		if (actionUnit.LeaveGroupOnStart)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Leaving Group {interaction.SocialGroupGUID} because LeaveGroupOnStart is true", "AddActivityAction", 809, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(interaction.SocialGroupGUID, characterAsset.GUID, stayInCurrentInteraction: true);
		}
		return result;
	}

	private static int FindItemToTarget(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit, SocialGroupInteraction currentSocialInteraction)
	{
		if (actionUnit.RequiredSlotType == 0L || actionUnit.ItemFinderRule == 0L)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Action " + actionUnit.DisplayName + " has no RequiredSlotType or no ItemFinderRule.", "FindItemToTarget", 820, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return -1;
		}
		if (currentSocialInteraction.CurrentActivity.TargetItemInstanceID != -1)
		{
			if (actionUnit.SittingItemFinderRule != 0)
			{
				if (!ItemFinderRuleManager.Instance.ItemMatchAnyItemFinderSubrules(interaction.ItemInstanceID, actionUnit.SittingItemFinderRule))
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Action {actionUnit.DisplayName} can't use the currently targeted item ({currentSocialInteraction.CurrentActivity.TargetItemInstanceID}) because it doesn't meet the sitting item finder rule {actionUnit.SittingItemFinderRule}", "FindItemToTarget", 831, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
				if (actionUnit.SitOnConnectedSitting)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Using sitting item finder rule {actionUnit.SittingItemFinderRule} for action {actionUnit.DisplayName} with SitOnConnectedSitting enabled.", "FindItemToTarget", 836, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					SittingItemFinderRule sittingRuleByGUID = Settings.Get<ItemFinderRules>().GetSittingRuleByGUID(actionUnit.SittingItemFinderRule);
					ItemFinderRuleManager.FindSittingItemFinderParams parameters = new ItemFinderRuleManager.FindSittingItemFinderParams(characterAsset, actionUnit.RequiredSlotType, actionUnit.ItemLocatorToLocomotionTo, actionUnit.ExtraItemLocatorToLocomotionTo, actionUnit.PlacementSlotTag, actionUnit.PlacementSlotTag != 0, sittingRuleByGUID.ItemSlotTypeForSitting, sittingRuleByGUID.PlacementSlotRule, sittingRuleByGUID.TargetItemIsOnPlacementSlot);
					Result<ItemSlotManager.SittingItemSlotResult> result = null;
					if (sittingRuleByGUID.TargetItemIsOnPlacementSlot)
					{
						result = ItemFinderRuleManager.Instance.GetUsableConnectedSittingForItem(interaction.ItemInstanceID, parameters);
					}
					else
					{
						Result<List<ItemSlotManager.SittingItemSlotResult>> freeSittingAndItemSlotsAndLocators = ItemSlotManager.Instance.GetFreeSittingAndItemSlotsAndLocators(parameters, interaction.ItemInstanceID, 0uL);
						if (freeSittingAndItemSlotsAndLocators.IsSuccess(out var value))
						{
							float num = float.MaxValue;
							foreach (ItemSlotManager.SittingItemSlotResult item in value)
							{
								float sqrMagnitude = (characterAsset.Data.Position - item.ChairIDAndSlot.LocatorPosition).sqrMagnitude;
								if (sqrMagnitude < num)
								{
									num = sqrMagnitude;
									result = item;
								}
							}
						}
						else
						{
							result = Result<ItemSlotManager.SittingItemSlotResult>.Fail($"ItemFinderRuleManager failed to find a connected sitting locator for item {interaction.ItemInstanceID} with sitting rule {actionUnit.SittingItemFinderRule}, error: {freeSittingAndItemSlotsAndLocators.Error}");
							Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, result.Error, "FindItemToTarget", 876, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						}
					}
					if (result.IsSuccess(out var _))
					{
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"ItemFinderRuleManager found a connected sitting locator for item {interaction.ItemInstanceID} with sitting rule {actionUnit.SittingItemFinderRule})", "FindItemToTarget", 887, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						return currentSocialInteraction.CurrentActivity.TargetItemInstanceID;
					}
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"ItemFinderRuleManager failed to find a connected sitting locator for item {interaction.ItemInstanceID} with sitting rule {actionUnit.SittingItemFinderRule}, error: {result.Error}", "FindItemToTarget", 883, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
			}
			else
			{
				if (actionUnit.RequiredSlotType != Settings.Get<ItemSlots>().GenericSlotGUID && !ItemSlotManager.Instance.ItemsWithSlots.ContainsKey(currentSocialInteraction.CurrentActivity.TargetItemInstanceID))
				{
					ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(currentSocialInteraction.CurrentActivity.TargetItemInstanceID);
					if (itemByInstanceID != null && itemByInstanceID.ItemPlacedOn != null && itemByInstanceID.PlacementSlotPlacedOn != 0L && itemByInstanceID.ItemPlacedOn.ItemPlacementSlots.ContainsKey(itemByInstanceID.PlacementSlotPlacedOn))
					{
						currentSocialInteraction.CurrentActivity.TargetItemInstanceID = itemByInstanceID.ItemPlacedOn.InstanceID;
					}
				}
				LogStringBuilder logStringBuilder = (Settings.Get<Loggers>().LogCharacterActions ? new LogStringBuilder() : null);
				if (!ItemSlotManager.Instance.HasAnyFreeSlotOfType(currentSocialInteraction.CurrentActivity.TargetItemInstanceID, actionUnit.RequiredSlotType, checkPendingInteractions: true, null, logStringBuilder))
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Action {actionUnit.DisplayName} <color=red>can't use the currently targeted item ({currentSocialInteraction.CurrentActivity.TargetItemInstanceID})</color> because it doesn't have any free slot of type {actionUnit.RequiredSlotType} because ...\n{logStringBuilder?.ToString()}", "FindItemToTarget", 905, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
				else
				{
					if (ItemFinderRuleManager.Instance.ItemMatchAnyItemFinderSubrules(currentSocialInteraction.CurrentActivity.TargetItemInstanceID, actionUnit.ItemFinderRule, logStringBuilder))
					{
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Action {actionUnit.DisplayName} has found a free slot on the currently targeted item ({currentSocialInteraction.CurrentActivity.TargetItemInstanceID})", "FindItemToTarget", 913, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						return currentSocialInteraction.CurrentActivity.TargetItemInstanceID;
					}
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Action {actionUnit.DisplayName} <color=red>can't use the currently targeted item ({currentSocialInteraction.CurrentActivity.TargetItemInstanceID})</color> because it doesn't meet the item finder rule {actionUnit.ItemFinderRule} because ...\n{logStringBuilder?.ToString()}", "FindItemToTarget", 909, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
			}
		}
		if (currentSocialInteraction.CurrentActivity.HasToUseTheSameItem)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Action {actionUnit.DisplayName} requires using the same item and can't find a free slot for the target item {currentSocialInteraction.CurrentActivity.TargetItemInstanceID}", "FindItemToTarget", 921, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return -1;
		}
		Result<ItemIDAndSlot> result2 = ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlotOfFirstItemFinderAction(actionUnit, characterAsset, 0uL);
		if (result2.IsSuccess(out var value3))
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Social Activity, Action {actionUnit.DisplayName} has found a free item {value3} with item finder rule {actionUnit.ItemFinderRule}", "FindItemToTarget", 929, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return value3.ItemInstanceID;
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Social Activity, Action " + actionUnit.DisplayName + " can't find a free item with error : " + result2.Error, "FindItemToTarget", 934, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		return -1;
	}

	private static bool IsItemFreeAndUsable(int itemInstanceID, ulong itemFinderRule, ulong slotType, LogStringBuilder logStringBuilder = null)
	{
		logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsg($"Checking if item {itemInstanceID} is free and usable for slot type {slotType} and item finder rule {itemFinderRule}. ", 941, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
		if (itemInstanceID == -1)
		{
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError("ItemInstanceID is -1", 944, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
			return false;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		if (itemByInstanceID.CharacterHoldingGUID != 0L)
		{
			logStringBuilder?.AppendLine(Logger<UpdateCharacterActions>.GetUrledMsgError($"Item {itemInstanceID} is currently held by character {itemByInstanceID.CharacterHoldingGUID}", 950, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs"));
			return false;
		}
		if (ItemSlotManager.Instance.HasAnyFreeSlotOfType(itemInstanceID, slotType, checkPendingInteractions: true, null, logStringBuilder?.ForSubFunction()))
		{
			return ItemFinderRuleManager.Instance.ItemMatchAnyItemFinderSubrules(itemInstanceID, itemFinderRule, logStringBuilder?.ForSubFunction());
		}
		return false;
	}

	private OnActionCancelResult CancelCharacterInteraction(Actions actionsSetting, AssetCharacter characterAsset, AssetCharacterDataInteraction interaction)
	{
		OnActionCancelResult onActionCancelResult = OnActionCancelResult.MarkInteractionToBeDeleted;
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, "Cancelling interaction actions", "CancelCharacterInteraction", 960, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		foreach (ulong audioToStopIfActionStop in interaction.AudioToStopIfActionStops)
		{
			audioToStopIfActionStop.Stop(characterAsset.GUID);
		}
		interaction.AudioToStopIfActionStops.Clear();
		bool flag = false;
		for (int i = interaction.CurrentActionListIndex; i < interaction.CurrentActionList.Count; i++)
		{
			CurrentAction currentAction = interaction.CurrentActionList[i];
			if (currentAction.State == AssetCharacterDataCurrentActionState.Running)
			{
				onActionCancelResult = CancelCurrentAction(actionsSetting, characterAsset, interaction, currentAction);
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Cancelling CurrentActionUnit with result of : {onActionCancelResult}", "CancelCharacterInteraction", 975, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				ActionUnit actionByGUID = actionsSetting.GetActionByGUID(currentAction.ActionSettingGUID);
				switch (onActionCancelResult)
				{
				case OnActionCancelResult.ContinueCurrentAction:
					currentAction.State = AssetCharacterDataCurrentActionState.Running;
					return OnActionCancelResult.ContinueCurrentAction;
				case OnActionCancelResult.RunNextAction:
					SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
					interaction.CurrentActionListIndex++;
					return OnActionCancelResult.ContinueCurrentAction;
				case OnActionCancelResult.MarkInteractionPending:
					currentAction.State = AssetCharacterDataCurrentActionState.Pending;
					return OnActionCancelResult.MarkInteractionPending;
				default:
					SetCurrentActionToDone(characterAsset, interaction, currentAction, actionByGUID);
					break;
				}
			}
			else
			{
				if (currentAction.State != AssetCharacterDataCurrentActionState.Pending)
				{
					continue;
				}
				ActionUnit actionByGUID2 = actionsSetting.GetActionByGUID(currentAction.ActionSettingGUID);
				if (currentAction.HasDoneOnPreStart)
				{
					ActionUnit actionByGUID3 = actionsSetting.GetActionByGUID(currentAction.ActionSettingGUID);
					if (actionByGUID3.ActionOnCancelIfHasDoneOnPreStart != 0L)
					{
						AddAction(interaction, i, actionByGUID3.ActionOnCancelIfHasDoneOnPreStart);
						flag = true;
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Added action " + Settings.Get<Actions>().GetActionByGUID(actionByGUID3.ActionOnCancelIfHasDoneOnPreStart).DisplayName + " on cancel of pending action that has done on pre start.", "CancelCharacterInteraction", 1011, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					}
				}
				if (actionByGUID2 != null && !actionByGUID2.IsCancellable)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, "Running action uncancellable action " + actionByGUID2.DisplayName + ".", "CancelCharacterInteraction", 1020, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					interaction.CurrentActionListIndex = i;
					return OnActionCancelResult.ContinueCurrentAction;
				}
				currentAction.State = AssetCharacterDataCurrentActionState.Canceled;
			}
		}
		if (flag)
		{
			return OnActionCancelResult.ContinueCurrentAction;
		}
		if (onActionCancelResult == OnActionCancelResult.MarkInteractionToBeDeleted && characterAsset.Data.CurrentPosture != 0L && !actionsSetting.IsDefaultStandingPosture(characterAsset.Data.CurrentPosture))
		{
			CurrentAction currentAction2 = interaction.CurrentActionList.Last();
			switch (TryInsertActionsTransitioningToStanding(characterAsset, interaction, currentAction2))
			{
			case TryTransitionResult.KeepRunning:
				return OnActionCancelResult.ContinueCurrentAction;
			case TryTransitionResult.RunNextAction:
			{
				ActionUnit actionByGUID4 = actionsSetting.GetActionByGUID(currentAction2.ActionSettingGUID);
				SetCurrentActionToDone(characterAsset, interaction, currentAction2, actionByGUID4);
				interaction.CurrentActionListIndex++;
				return OnActionCancelResult.ContinueCurrentAction;
			}
			}
		}
		return onActionCancelResult;
	}

	private void SetCurrentActionToDone(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit)
	{
		currentAction.State = AssetCharacterDataCurrentActionState.Done;
		CharacterManager.Instance.ProcessOutcomes(characterAsset, interaction, currentAction, actionUnit, ActionTiming.OnFinalDone, delegate(string msg)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, msg, "SetCurrentActionToDone", 1057, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		});
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action " + actionUnit.DisplayName + " is done.", "SetCurrentActionToDone", 1058, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
	}

	private OnActionCancelResult UpdateCancelCharacterInteraction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction)
	{
		if (interaction.IsWaitingToBeSetRunning)
		{
			if (interaction.State == AssetCharacterDataInteractionState.Running)
			{
				interaction.IsWaitingToBeSetRunning = false;
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, "Action has been set to waiting to be set running, marking interaction to be deleted.", "UpdateCancelCharacterInteraction", 1068, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return OnActionCancelResult.MarkInteractionToBeDeleted;
			}
		}
		else if (interaction.IsWaitingOnPathfindingToBeCancelled)
		{
			CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
			if (pathfindingData == null || pathfindingData.CanBeCancelled || pathfindingData.PathNodesSegments == null)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, "Pathfinding has passed uncancellable section, action can now resume cancelling.", "UpdateCancelCharacterInteraction", 1077, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				interaction.IsWaitingOnPathfindingToBeCancelled = false;
				PathfindingManager.Instance.SetCharacterPathfindingDataToNull(characterAsset);
				return OnActionCancelResult.MarkInteractionToBeDeleted;
			}
			return OnActionCancelResult.ContinueCurrentAction;
		}
		return OnActionCancelResult.ContinueCurrentAction;
	}

	private void SolvePickFromSuccessRateContainer(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit actionUnit)
	{
		if (interaction.HasSuccessBeenDetermined)
		{
			AddAction(interaction, -1, interaction.IsSuccess ? actionUnit.ActionSuccess : actionUnit.ActionFailure);
			return;
		}
		ulong targetCharacterGUID = interaction.TargetCharacterGUID;
		if (SuccessRateManager.Instance.IsSuccess(actionUnit.SuccessRateBaseLevel, actionUnit.SuccessRateModifiers.ToUlongArray(), new SuccessRateData
		{
			CharacterGUID = characterAsset.GUID,
			OtherCharacterGUID = targetCharacterGUID
		}))
		{
			UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGainMoney, TranslationManager.Get("UIProfile_Success"));
			AddAction(interaction, -1, actionUnit.ActionSuccess);
			interaction.IsSuccess = true;
		}
		else
		{
			UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get("UIProfile_Failure"));
			AddAction(interaction, -1, actionUnit.ActionFailure);
			interaction.IsSuccess = false;
		}
		interaction.HasSuccessBeenDetermined = true;
	}

	private UpdateCharacterInteractionResult OnActionPreStart(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, int interactionIndex, Actions actionsSetting, ActionUnit actionUnit, CurrentAction currentAction)
	{
		bool flag = false;
		currentAction.OnPreStart?.Invoke();
		if (interaction.TargetItem.IsSome(out var _))
		{
			if (actionUnit.ItemFinderRule != 0 && !ItemFinderRuleManager.Instance.ItemMatchAnyItemFinderSubrules(interaction.ItemInstanceID, actionUnit.ItemFinderRule))
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Item {interaction.ItemInstanceID} doesn't match the rule {actionUnit.ItemFinderRule}, changing target.", "OnActionPreStart", 1131, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				interaction.TargetItem = ItemIDAndSlotOption.None;
				interaction.UsedItem = ItemIDAndSlotOption.None;
				interaction.ItemInstanceID = -1;
			}
			if (actionUnit.SittingItemFinderRule != 0 && !ItemFinderRuleManager.Instance.ItemMatchAnyItemFinderSubrules(interaction.ItemInstanceID, actionUnit.SittingItemFinderRule))
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Item {interaction.ItemInstanceID} doesn't match the sitting rule {actionUnit.SittingItemFinderRule}, changing target.", "OnActionPreStart", 1140, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				interaction.TargetItem = ItemIDAndSlotOption.None;
				interaction.UsedItem = ItemIDAndSlotOption.None;
				interaction.ItemInstanceID = -1;
			}
		}
		else
		{
			interaction.UsedItem = ItemIDAndSlotOption.None;
		}
		if (interaction.SocialGroupGUID != 0 && actionUnit.SocialClusterRules != 0 && !currentAction.Data.SkipSocialClusters)
		{
			FormSocialGroupCluster(characterAsset, interaction, actionUnit);
		}
		if (interaction.IsActionPerformedVisually && characterAsset.Data.CurrentPosture != actionUnit.EnforcedPosture && !currentAction.Data.SkipStartingPostureChange)
		{
			InsertPostureTransition(actionsSetting, characterAsset, interaction, currentAction, characterAsset.Data.CurrentPosture, actionUnit.EnforcedPosture, interaction.CurrentActionListIndex);
			flag = true;
		}
		if (actionUnit.CarryingCharacterItemType == CarryingCharacterItemType.RequiresHeldCharacter)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(interaction.TargetCharacterGUID);
			if (characterByGUID == null)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "<color=#aa0000>Other character not found, deleting interaction</color>", "OnActionPreStart", 1168, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return UpdateCharacterInteractionResult.DeleteInteraction;
			}
			if (characterAsset.Data.CarryingCharacterGUID != 0 && characterAsset.Data.CarryingCharacterGUID != characterByGUID.GUID)
			{
				Logging<UpdateCharacterActions>.Log($"Character {characterAsset.GUID} is already carrying another character, Uncarrie first please!", "OnActionPreStart", 1174, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			}
			if (characterAsset.Data.CarriedState != CharacterCarriedStates.Carrying)
			{
				AssetCharacter assetCharacter = null;
				AssetCharacter assetCharacter2 = null;
				if (characterAsset.Data.CarryingCharacterGUID == 0L && characterAsset.GUID != interaction.Target.CharacterGUID)
				{
					assetCharacter = characterAsset;
					assetCharacter2 = characterByGUID;
				}
				else if (characterAsset.Data.CarriedByCharacterGUID == 0L && characterAsset.GUID == interaction.Target.CharacterGUID)
				{
					assetCharacter = characterByGUID;
					assetCharacter2 = characterAsset;
				}
				if (assetCharacter2 != null && assetCharacter != null)
				{
					CharacterCarrying characterCarrying = Settings.Get<CharacterCarrying>();
					if (assetCharacter2.Data.RestrictedOnItem.IsSome(out var value2))
					{
						CharacterCarrying.ItemCarryCharacter itemCarryCharacterForItem = characterCarrying.GetItemCarryCharacterForItem(value2.ItemInstanceID);
						if (itemCarryCharacterForItem == null)
						{
							Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"<color=#aa0000>target {assetCharacter2.Data.FullName} is restricted on item that is not found ({characterByGUID.Data.RestrictedOnItem}), deleting interaction</color>", "OnActionPreStart", 1202, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
							return UpdateCharacterInteractionResult.DeleteInteraction;
						}
						AddAction(interaction, interaction.CurrentActionListIndex, itemCarryCharacterForItem.PickUpCharacterAction, skipSocialClusters: false, skipPostureTransitionToStanding: true);
						string displayName = actionsSetting.GetActionByGUID(itemCarryCharacterForItem.PickUpCharacterAction).DisplayName;
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Character is not carried Adding action " + displayName + " because " + characterByGUID.Data.FullName + " is being restricted on item", "OnActionPreStart", 1208, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						flag = true;
					}
					else
					{
						AddAction(interaction, interaction.CurrentActionListIndex, characterCarrying.PickupCharacter, skipSocialClusters: false, skipPostureTransitionToStanding: true);
						string displayName2 = actionsSetting.GetActionByGUID(characterCarrying.PickupCharacter).DisplayName;
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Character is not carried, adding pickup action " + displayName2 + " ", "OnActionPreStart", 1215, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						flag = true;
					}
				}
			}
		}
		if (interaction.IsActionPerformedVisually && !currentAction.Data.SkipSocialClusters && currentAction.ActionSettingGUID != Settings.Get<SocialClusters>().WaitUntilSocialClusterIsFormedAction)
		{
			if (actionUnit.SocialClusterInPositionCondition != SocialClusterInPositionCondition.StartWhenInPosition && actionUnit.SocialClusterInPositionCondition != SocialClusterInPositionCondition.None)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Inserting WaitUntilSocialClusterIsFormedAction for social cluster because SocialClusterInPositionCondition is {actionUnit.SocialClusterInPositionCondition}.", "OnActionPreStart", 1226, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				ulong waitUntilSocialClusterIsFormedAction = Settings.Get<SocialClusters>().WaitUntilSocialClusterIsFormedAction;
				actionsSetting.GetActionByGUID(waitUntilSocialClusterIsFormedAction);
				CurrentAction currentAction2 = AddAction(interaction, interaction.CurrentActionListIndex, waitUntilSocialClusterIsFormedAction);
				currentAction2.Data.SkipSocialClusters = true;
				currentAction2.OnStart = (Action)Delegate.Combine(currentAction2.OnStart, (Action)delegate
				{
					SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart);
				});
				currentAction.OnStart = (Action)Delegate.Combine(currentAction.OnStart, (Action)delegate
				{
					SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction);
				});
			}
			if (actionUnit.WaitForEveryoneToBeDone)
			{
				currentAction.OnStart = (Action)Delegate.Combine(currentAction.OnStart, (Action)delegate
				{
					SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction);
				});
			}
		}
		if (interaction.IsActionPerformedVisually && actionUnit.SocialClusterRules != 0 && interaction.SocialGroupGUID != 0 && !currentAction.Data.SkipSocialClusters)
		{
			bool flag2 = true;
			if (actionUnit.IgnoreSocialClusterRuleForGroupOf1)
			{
				SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(interaction.SocialGroupGUID);
				flag2 = socialGroupByGUID == null || socialGroupByGUID.CharactersInGroup.Count > 1;
			}
			if (flag2)
			{
				if (actionUnit.SocialClusterType == SocialClusterType.JoinExistingSocialCluster)
				{
					SocialGroup.SocialGroupCluster item = SocialGroupManager.Instance.GetSocialGroupCluster(interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID).Item2;
					if (Application.isEditor && item == null)
					{
						UnityEngine.Debug.LogError($"No social cluster found for social group {interaction.SocialGroupGUID} and cluster index {interaction.SocialClusterIndex} when trying to join existing social cluster, this should not happen.");
					}
				}
				SocialPlacementUnit characterPosition = SocialGroupManager.Instance.GetCharacterPosition(characterAsset.GUID, interaction, actionUnit);
				if (characterPosition == null || characterPosition.PositionType == SocialPlacementUnit.PositionTypes.Invalid)
				{
					if (Application.isEditor && !characterAsset.IsInHousehold)
					{
						UnityEngine.Debug.LogError("ERROR NPC " + characterAsset.Data.FullName + " couldn't find a valid position for action " + actionUnit.DisplayName + ". I don't think it should ever happen...");
					}
					UI.Get<UIFloatingText>().ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIProfileError_NoValidPositionFound"), characterAsset.Data.Position);
					UpdateCharacterInteractionResult resultForLocomotionPathFailure = GetResultForLocomotionPathFailure(actionUnit);
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"<color=#aa0000>No valid position found for social cluster, {resultForLocomotionPathFailure}</color>", "OnActionPreStart", 1269, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					return resultForLocomotionPathFailure;
				}
				SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.GettingIntoPosition);
				InsertLocomotionToSocialClusterPosition(characterAsset, interaction, actionsSetting, actionUnit, characterPosition, currentAction);
				flag = true;
			}
			currentAction.Data.SkipUseChair = true;
		}
		if (actionUnit.SocialClusterInPositionCondition != SocialClusterInPositionCondition.None)
		{
			if (actionUnit.SocialClusterInPositionCondition == SocialClusterInPositionCondition.StartWhenInPosition)
			{
				currentAction.OnStart = (Action)Delegate.Combine(currentAction.OnStart, (Action)delegate
				{
					SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction);
				});
			}
			else
			{
				currentAction.OnStart = (Action)Delegate.Combine(currentAction.OnStart, (Action)delegate
				{
					SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart);
				});
			}
		}
		if (actionUnit.OnCharacterBeingRestrictedToItem)
		{
			if (characterAsset.Data.RestrictedOnItem.IsSomeValue)
			{
				FormSocialGroupCluster(characterAsset, interaction, actionUnit);
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Is restricted on item {characterAsset.Data.RestrictedOnItem}, waiting for other character locomotion to be done.", "OnActionPreStart", 1298, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				ulong waitUntilSocialClusterIsFormedAction2 = Settings.Get<SocialClusters>().WaitUntilSocialClusterIsFormedAction;
				CurrentAction currentAction3 = AddAction(interaction, interaction.CurrentActionListIndex, waitUntilSocialClusterIsFormedAction2, skipSocialClusters: true);
				SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart);
				currentAction3.Data.LocomotionRequiresFindingLocator = false;
				return UpdateCharacterInteractionResult.RerunCurrentInteraction;
			}
			FormSocialGroupCluster(characterAsset, interaction, actionUnit);
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(interaction.TargetCharacterGUID);
			if (characterByGUID2 == null)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "<color=#aa0000>Other character not found, deleting interaction</color>", "OnActionPreStart", 1312, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return UpdateCharacterInteractionResult.DeleteInteraction;
			}
			ulong interactionOnCharacterRestrictedOnItemSlotGUID = Settings.Get<ItemSlots>().InteractionOnCharacterRestrictedOnItemSlotGUID;
			if (!characterByGUID2.Data.RestrictedOnItem.IsSome(out var value3))
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "<color=#aa0000>Other character is not restricted on item, deleting interaction</color>", "OnActionPreStart", 1318, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return UpdateCharacterInteractionResult.DeleteInteraction;
			}
			float generatedLocatorDistanceAroundItem = (actionUnit.OverrideDistanceForPathFindingToItem ? actionUnit.DistanceForPathfindingToItem : Settings.Get<CharacterLocomotion>().DistanceForPathFindingToItem);
			ItemFinderRuleManager.ItemFinderParams itemFinderParams = new ItemFinderRuleManager.ItemFinderParams(actionUnit.ItemFinderRule, characterAsset, interactionOnCharacterRestrictedOnItemSlotGUID, actionUnit.ItemLocatorToLocomotionTo, null, ignoreSlotAndLocatorRules: false, placementSlotTag: actionUnit.PlacementSlotTag, checkItemOnPlacementSlot: actionUnit.PlacementSlotTag != 0, generatedLocatorDistanceAroundItem: generatedLocatorDistanceAroundItem, circleAngle: actionUnit.CircleAngle, tagsToIgnoreLocatorRaycast: actionUnit.TagsToIgnoreLocatorRaycast, raycastIgnoreAllItems: actionUnit.RaycastIgnoreAllItems, mininumAvailableSlots: actionUnit.MinimumAvailableSlotsRequired, allSlotsMustBeAvailable: actionUnit.AllSlotsMustBeAvailable, itemFinderFunctionParam: ItemFinderRuleManager.ItemFinderFunctionParam.None);
			Result<List<ItemIDAndSlot>> freeItemSlotsAndLocators = ItemSlotManager.Instance.GetFreeItemSlotsAndLocators(itemFinderParams, value3.ItemInstanceID);
			if (!freeItemSlotsAndLocators.IsSuccess(out var value4))
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"<color=#aa0000>ItemFinderRuleManager failed to find a locator for item {value3.ItemInstanceID} with rule {interactionOnCharacterRestrictedOnItemSlotGUID}, error: {freeItemSlotsAndLocators.Error}</color>", "OnActionPreStart", 1345, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return UpdateCharacterInteractionResult.DeleteInteraction;
			}
			ItemIDAndSlot itemIDAndSlot = value4.First();
			ulong defaultLocomotionAction = actionsSetting.DefaultLocomotionAction;
			CurrentAction currentAction4 = AddAction(interaction, interaction.CurrentActionListIndex, defaultLocomotionAction, skipSocialClusters: true);
			currentAction4.Data.LocomotionTargetPosition = Option<Vector3>.Some(itemIDAndSlot.LocatorPosition);
			currentAction4.Data.LocomotionTargetRotation = Option<float>.Some(itemIDAndSlot.LocatorRotation);
			CheckForDroppingHeldCharacter(characterAsset, interaction, actionUnit, currentAction);
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (interaction.TargetItem.IsNone && actionUnit.RequiredSlotType != 0 && currentAction.Data.LocomotionRequiresFindingLocator)
		{
			if (characterAsset.Data.CarriedByCharacterGUID != 0 && interaction.TargetItem.IsNone)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Character is being carried by another character, injecting wait for locomotion by carrier .", "OnActionPreStart", 1366, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				ulong waitForHoldingCharacterHasFinishedLocomotionAction = Settings.Get<CharacterCarrying>().WaitForHoldingCharacterHasFinishedLocomotionAction;
				AddAction(interaction, interaction.CurrentActionListIndex, waitForHoldingCharacterHasFinishedLocomotionAction, skipSocialClusters: true).Data.LocomotionRequiresFindingLocator = false;
				return UpdateCharacterInteractionResult.RerunCurrentInteraction;
			}
			bool flag3 = false;
			string text = null;
			if (actionUnit.SitOnConnectedSitting)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Using sitting item finder rule {actionUnit.SittingItemFinderRule} for action {actionUnit.DisplayName} with SitOnConnectedSitting enabled.", "OnActionPreStart", 1378, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				SittingItemFinderRule sittingRuleByGUID = Settings.Get<ItemFinderRules>().GetSittingRuleByGUID(actionUnit.SittingItemFinderRule);
				ItemFinderRuleManager.FindSittingItemFinderParams parameters = new ItemFinderRuleManager.FindSittingItemFinderParams(characterAsset, actionUnit.RequiredSlotType, actionUnit.ItemLocatorToLocomotionTo, actionUnit.ExtraItemLocatorToLocomotionTo, actionUnit.PlacementSlotTag, actionUnit.PlacementSlotTag != 0, sittingRuleByGUID.ItemSlotTypeForSitting, sittingRuleByGUID.PlacementSlotRule, sittingRuleByGUID.TargetItemIsOnPlacementSlot);
				Result<ItemSlotManager.SittingItemSlotResult> result = null;
				if (sittingRuleByGUID.TargetItemIsOnPlacementSlot)
				{
					result = ItemFinderRuleManager.Instance.GetUsableConnectedSittingForItem(interaction.ItemInstanceID, parameters);
				}
				else
				{
					Result<List<ItemSlotManager.SittingItemSlotResult>> freeSittingAndItemSlotsAndLocators = ItemSlotManager.Instance.GetFreeSittingAndItemSlotsAndLocators(parameters, interaction.ItemInstanceID, 0uL);
					if (freeSittingAndItemSlotsAndLocators.IsSuccess(out var value5))
					{
						float num = float.MaxValue;
						foreach (ItemSlotManager.SittingItemSlotResult item2 in value5)
						{
							float sqrMagnitude = (characterAsset.Data.Position - item2.ChairIDAndSlot.LocatorPosition).sqrMagnitude;
							if (sqrMagnitude < num)
							{
								num = sqrMagnitude;
								result = item2;
							}
						}
					}
					else
					{
						result = Result<ItemSlotManager.SittingItemSlotResult>.Fail($"ItemFinderRuleManager failed to find a connected sitting locator for item {interaction.ItemInstanceID} with sitting rule {actionUnit.SittingItemFinderRule}, error: {freeSittingAndItemSlotsAndLocators.Error}");
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, result.Error, "OnActionPreStart", 1418, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					}
				}
				if (!result.IsSuccess(out var value6))
				{
					flag3 = false;
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"ItemFinderRuleManager failed to find a connected sitting locator for item {interaction.ItemInstanceID} with sitting rule {actionUnit.SittingItemFinderRule}, error: {result.Error}", "OnActionPreStart", 1427, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
				else
				{
					flag3 = true;
					Interactions interactions = Settings.Get<Interactions>();
					InteractionManager.NewInteractionValues newInteractionValues = new InteractionManager.NewInteractionValues
					{
						CurrentInteractionGUID = AssetManager.GetNewGUID(),
						InteractionSettingGUID = interactions.SitHereInteraction,
						Characters = new List<ulong> { characterAsset.GUID },
						Target = new InteractionTarget
						{
							WorldPosition = value6.ChairIDAndSlot.LocatorPosition,
							ItemInstanceID = value6.ChairIDAndSlot.ItemInstanceID
						},
						LotGUID = interaction.LotGUID
					};
					AssetCharacterDataInteraction assetCharacterDataInteraction = InteractionManager.Instance.AddToInteractionQueueOfCharacter(characterAsset, newInteractionValues, 0uL, 0uL, interactionIndex);
					assetCharacterDataInteraction.ParentInteractionGUID = interaction.GUID;
					interaction.ChildInteractionGUID = assetCharacterDataInteraction.GUID;
					currentAction.Data.SkipPostureTransitionToStanding = true;
					interaction.State = AssetCharacterDataInteractionState.Pending;
					interaction.ItemInstanceID = value6.TargetItemInstanceID;
					interaction.TargetItem = ItemIDAndSlotOption.Some(value6.TargetItemIDAndSlot);
					flag = true;
				}
			}
			else if (actionUnit.SittingItemFinderRule != 0)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Using sitting item finder rule {actionUnit.SittingItemFinderRule} for action {actionUnit.DisplayName}.", "OnActionPreStart", 1468, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				SittingItemFinderRule sittingRuleByGUID2 = Settings.Get<ItemFinderRules>().GetSittingRuleByGUID(actionUnit.SittingItemFinderRule);
				ItemFinderRuleManager.FindSittingItemFinderParams findSittingItemFinderParams = new ItemFinderRuleManager.FindSittingItemFinderParams(characterAsset, actionUnit.RequiredSlotType, actionUnit.ItemLocatorToLocomotionTo, actionUnit.ExtraItemLocatorToLocomotionTo, actionUnit.PlacementSlotTag, actionUnit.PlacementSlotTag != 0L || sittingRuleByGUID2.PlacementSlotRule == SittingItemFinderRulePlacementSlotRule.RequireEmptyPlacementSlot, sittingRuleByGUID2.ItemSlotTypeForSitting, sittingRuleByGUID2.PlacementSlotRule, sittingRuleByGUID2.TargetItemIsOnPlacementSlot);
				Result<ItemSlotManager.SittingItemSlotResult> result2 = ItemFinderRuleManager.Instance.GetNearestUsableSittingItemSlot(new List<int> { interaction.ItemInstanceID }, findSittingItemFinderParams);
				if (result2.Failure && actionUnit.CanUseOtherItemThenTheOneTargetted)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Targeted item {interaction.ItemInstanceID} has no usable sitting slot, looking for another item.", "OnActionPreStart", 1486, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					result2 = ItemFinderRuleManager.Instance.FindNearestPathableAndFreeSittingItemSlot(findSittingItemFinderParams, sittingRuleByGUID2.TargetItemFinderRule);
				}
				if (result2.IsSuccess(out var value7))
				{
					flag3 = true;
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"ItemFinder found item and locator on ItemInstanceID {value7.TargetItemInstanceID} for sitting.", "OnActionPreStart", 1497, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					Interactions interactions2 = Settings.Get<Interactions>();
					InteractionManager.NewInteractionValues newInteractionValues2 = new InteractionManager.NewInteractionValues
					{
						CurrentInteractionGUID = AssetManager.GetNewGUID(),
						InteractionSettingGUID = interactions2.SitHereInteraction,
						Characters = new List<ulong> { characterAsset.GUID },
						Target = new InteractionTarget
						{
							WorldPosition = value7.ChairIDAndSlot.LocatorPosition,
							ItemInstanceID = value7.ChairIDAndSlot.ItemInstanceID
						},
						LotGUID = interaction.LotGUID
					};
					AssetCharacterDataInteraction assetCharacterDataInteraction2 = InteractionManager.Instance.AddToInteractionQueueOfCharacter(characterAsset, newInteractionValues2, 0uL, 0uL, interactionIndex, -1, skipInteractionRequirementsCheck: true);
					assetCharacterDataInteraction2.ParentInteractionGUID = interaction.GUID;
					interaction.ChildInteractionGUID = assetCharacterDataInteraction2.GUID;
					currentAction.Data.SkipPostureTransitionToStanding = true;
					interaction.State = AssetCharacterDataInteractionState.Pending;
					interaction.ItemInstanceID = value7.TargetItemInstanceID;
					interaction.TargetItem = ItemIDAndSlotOption.Some(value7.TargetItemIDAndSlot);
					flag = true;
				}
				else
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"ItemFinderRuleManager failed to find a sitting locator for item {interaction.ItemInstanceID} with sitting rule {actionUnit.SittingItemFinderRule}, error: {result2.Error}", "OnActionPreStart", 1533, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
			}
			else
			{
				float num2 = (actionUnit.OverrideDistanceForPathFindingToItem ? actionUnit.DistanceForPathfindingToItem : Settings.Get<CharacterLocomotion>().DistanceForPathFindingToItem);
				ulong itemFinderRule = actionUnit.ItemFinderRule;
				AssetCharacter assetCharacter3 = characterAsset;
				ulong requiredSlotType = actionUnit.RequiredSlotType;
				ulong itemLocatorToLocomotionTo = actionUnit.ItemLocatorToLocomotionTo;
				UlongAndGuid[] extraItemLocatorToLocomotionTo = actionUnit.ExtraItemLocatorToLocomotionTo;
				ulong placementSlotTag = actionUnit.PlacementSlotTag;
				bool flag4 = actionUnit.PlacementSlotTag != 0;
				float num3 = num2;
				float circleAngle = actionUnit.CircleAngle;
				ItemFinderRuleManager.ItemFinderParams itemFinderParams2 = new ItemFinderRuleManager.ItemFinderParams(ignoreSlotAndLocatorRules: actionUnit.IgnoreLocatorAndSlotRules, generatedLocatorDistanceAroundItem: num3, circleAngle: circleAngle, placementSlotTag: placementSlotTag, checkItemOnPlacementSlot: flag4, raycastIgnoreAllItems: actionUnit.RaycastIgnoreAllItems, itemFinderRule: itemFinderRule, assetCharacter: assetCharacter3, slotTypeGUID: requiredSlotType, locatorTag: itemLocatorToLocomotionTo, extraLocatorTags: extraItemLocatorToLocomotionTo, tagsToIgnoreLocatorRaycast: actionUnit.TagsToIgnoreLocatorRaycast, mininumAvailableSlots: actionUnit.MinimumAvailableSlotsRequired, allSlotsMustBeAvailable: actionUnit.AllSlotsMustBeAvailable, itemFinderFunctionParam: ItemFinderRuleManager.ItemFinderFunctionParam.UseLongPath);
				Result<ItemIDAndSlot> result3 = Result<ItemIDAndSlot>.Fail("Not tried yet");
				if (interaction.ItemInstanceID != -1)
				{
					result3 = ItemSlotManager.Instance.GetNearestUsableItemSlot(new List<int> { interaction.ItemInstanceID }, itemFinderParams2);
				}
				if (result3.Success)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Found locator for interaction on interaction's ItemInstanceID {interaction.ItemInstanceID}", "OnActionPreStart", 1564, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				}
				else if (actionUnit.CanUseOtherItemThenTheOneTargetted)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"<color=#aa0000>Targeted item {interaction.ItemInstanceID} has no usable slot, looking for another item.</color>", "OnActionPreStart", 1568, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					result3 = ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlot(actionUnit.ItemFinderRule, itemFinderParams2);
					if (result3.Success)
					{
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"ItemFinder found item and locator on ItemInstanceID {interaction.ItemInstanceID}", "OnActionPreStart", 1571, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					}
				}
				if (result3.IsSuccess(out var value8))
				{
					flag3 = true;
					interaction.TargetItem = ItemIDAndSlotOption.Some(value8);
					interaction.TargetedLocatorTagGUID = value8.LocatorTagGUID;
					interaction.ItemInstanceID = value8.ItemInstanceID;
					string arg = Settings.Get<ItemLocators>().GetLocatorDisplayName(actionUnit.ItemLocatorToLocomotionTo) ?? "None";
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Adding Locomotion to itemLocator {arg}({actionUnit.ItemLocatorToLocomotionTo}), Targeting slots : {value8}", "OnActionPreStart", 1582, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					if (!characterAsset.Data.RestrictedOnItem.IsSome(out var value9) || value8.ItemInstanceID != value9.ItemInstanceID)
					{
						ulong defaultLocomotionAction2 = actionsSetting.DefaultLocomotionAction;
						CurrentAction currentAction5 = AddAction(interaction, interaction.CurrentActionListIndex, defaultLocomotionAction2, skipSocialClusters: true);
						currentAction5.Data.LocomotionTargetPosition = Option<Vector3>.Some(value8.LocatorPosition);
						currentAction5.Data.LocomotionTargetRotation = Option<float>.Some(value8.LocatorRotation);
					}
					flag = true;
				}
				else
				{
					text = result3.Error;
				}
			}
			if (!flag3)
			{
				interaction.TargetItem = ItemIDAndSlotOption.None;
				switch (actionUnit.OnItemFinderNotFound)
				{
				case OnItemFinderNotFound.CancelInteraction:
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "<color=#aa0000>Missing or Unavailable required Item for the action, cancelling interaction.</color>", "OnActionPreStart", 1611, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					if (!interaction.IsFromAnyAutonomy)
					{
						if (actionUnit.SitOnConnectedSitting)
						{
							UI.Get<UIFloatingText>().ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIProfileError_ActionCannotBeCompleteBecauseMissingChair"), interaction.ClickedWorldPosition);
						}
						else if (Application.isEditor)
						{
							UI.Get<UIFloatingText>().ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIProfileError_ActionCannotBeCompleteForReason", actionUnit.DisplayName, text), interaction.ClickedWorldPosition);
						}
					}
					return UpdateCharacterInteractionResult.CancelInteraction;
				case OnItemFinderNotFound.EndActionAndInsertFallbackAction:
					if (actionUnit.OverrideActionWhenItemNotFound != 0)
					{
						interaction.ItemInstanceID = -1;
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Missing or Unavailable required Item for the action, inserting override action.", "OnActionPreStart", 1629, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
						AddAction(interaction, interaction.CurrentActionListIndex + 1, actionUnit.OverrideActionWhenItemNotFound);
						return UpdateCharacterInteractionResult.IgnoreCurrentAction;
					}
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Missing or Unavailable required Item for the action, but no override action specified, ending action.", "OnActionPreStart", 1635, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					return UpdateCharacterInteractionResult.Continue;
				case OnItemFinderNotFound.EndAction:
					interaction.ItemInstanceID = -1;
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, TranslationManager.Get("UIProfileError_MissingItemToCompleteAction"), "OnActionPreStart", 1640, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					return UpdateCharacterInteractionResult.IgnoreCurrentAction;
				}
			}
		}
		CheckForDroppingHeldCharacter(characterAsset, interaction, actionUnit, currentAction);
		if (actionUnit.HasLocomotion && !currentAction.Data.SkipLocomotion)
		{
			if (!currentAction.Data.LocomotionTargetPosition.IsSomeValue)
			{
				currentAction.Data.LocomotionTargetPosition = Option<Vector3>.Some(interaction.ClickedWorldPosition);
			}
			bool flag5 = CreatePathfindingLocomotionPath(characterAsset, interaction, currentAction);
			currentAction.Data.UpdatesLocomotion = flag5;
			string arg2 = $"{characterAsset.Data.Position}({characterAsset.Data.Rotation.eulerAngles.y})";
			string arg3 = $"{currentAction.Data.LocomotionTargetPosition}({currentAction.Data.LocomotionTargetRotation})";
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Creating Pathfinding Locomotion Path with pathCreationSucess: {flag5}, from: {arg2}, to: {arg3}", "OnActionPreStart", 1659, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			if (!flag5)
			{
				return GetResultForLocomotionPathFailure(actionUnit);
			}
		}
		if (actionUnit.EnforcedPosture >= 0)
		{
			currentAction.Data.PostureAtEndGUID = ActionManager.FindPostureTransitionFromAction(actionsSetting, actionUnit.GUID);
			if (currentAction.Data.PostureAtEndGUID == 0L)
			{
				currentAction.Data.PostureAtEndGUID = actionUnit.EnforcedPosture;
			}
		}
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interaction.InteractionSettingGUID);
		if (interactionByGUID.OutfitType != 0L && interaction.OutfitTypeGUID == 0L)
		{
			SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(characterAsset);
			if (currentOutfit != null && currentOutfit.OutfitType != interactionByGUID.OutfitType)
			{
				AddAction(interaction, interaction.CurrentActionListIndex + 1, Settings.Get<Actions>().ChangeOutfitTransitionAction);
				interaction.OutfitTypeGUID = interactionByGUID.OutfitType;
			}
		}
		if (flag)
		{
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		return UpdateCharacterInteractionResult.Continue;
	}

	private void CheckForDroppingHeldCharacter(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit actionUnit, CurrentAction currentAction)
	{
		if (actionUnit.CarryingCharacterItemType != CarryingCharacterItemType.RequiresNoCharacter || characterAsset.Data.CarryingCharacterGUID == 0)
		{
			return;
		}
		AddAction(interaction, interaction.CurrentActionListIndex, Settings.Get<CharacterCarrying>().DropCharacter, skipSocialClusters: true, skipPostureTransitionToStanding: true);
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Adding DropCharacter action to because can't carry character while doing " + actionUnit.DisplayName + " action", "CheckForDroppingHeldCharacter", 1696, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(interaction.SocialGroupGUID);
		if (socialGroupByGUID == null || socialGroupByGUID.GetInteractionByGUID(interaction.GUID) == null)
		{
			return;
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Doing a social Activity, so i need to force my held character to also drop with me.", "CheckForDroppingHeldCharacter", 1704, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterAsset.Data.CarryingCharacterGUID);
		if (characterByGUID != null)
		{
			foreach (AssetCharacterDataInteraction item in characterByGUID.Data.CurrentInteractionsInQueue)
			{
				if (item.InteractionSettingGUID == interaction.InteractionSettingGUID)
				{
					item.ForceInjectActionGUID = Settings.Get<CharacterCarrying>().DropCharacter;
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Forcing held character " + characterByGUID.Data.FullName + " to also do DropCharacter action because of social activity.", "CheckForDroppingHeldCharacter", 1713, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					break;
				}
			}
			return;
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Couldn't find held character with GUID {characterAsset.Data.CarryingCharacterGUID}, can't add DropCharacter action to them.", "CheckForDroppingHeldCharacter", 1720, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
	}

	private void OnActionStart(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit actionUnit, CurrentAction currentAction)
	{
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action " + actionUnit.DisplayName + " doing Start", "OnActionStart", 1729, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		currentAction.StartParaTimeMinutes = ParaTime.TotalMinutes;
		if (actionUnit.EndCondition == ActionEndCondition.RealtimeDurationInSeconds)
		{
			currentAction.StartParaTimeMinutes = Time.fixedTime;
		}
		currentAction.HasDoneOnStart = true;
		currentAction.OnStart?.Invoke();
		if (actionUnit.EnforcedPosture != 0 && characterAsset.Data.CurrentPosture != actionUnit.EnforcedPosture)
		{
			characterAsset.Data.CurrentPosture = actionUnit.EnforcedPosture;
		}
		CharacterManager.Instance.ProcessOutcomes(characterAsset, interaction, currentAction, actionUnit, ActionTiming.Start, delegate(string msg)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, msg, "OnActionStart", 1742, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		});
		UpdateSocialActivityActionStarted(characterAsset, interaction, actionUnit);
		if (actionUnit.ItemLocatorToMoveTo != 0)
		{
			if (actionUnit.ItemLocatorToMoveToMoveSpeed <= 0f)
			{
				SetCurrentActionToDone(characterAsset, interaction, currentAction, actionUnit);
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "ItemLocatorToMoveToMoveSpeed is 0 or less, skipping locomotion.", "OnActionStart", 1750, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return;
			}
			List<LocatorData> list;
			if (actionUnit.ItemLocatorToMoveToUseUsedItem)
			{
				if (!interaction.UsedItem.IsSome(out var value))
				{
					SetCurrentActionToDone(characterAsset, interaction, currentAction, actionUnit);
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Can't find TargetItem to move to ItemLocator {actionUnit.ItemLocatorToMoveTo}", "OnActionStart", 1760, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					return;
				}
				list = ((value.ItemSlotGUID.Count != 0) ? ItemLocatorManager.Instance.GetItemLocatorsByGUID(value.ItemInstanceID, actionUnit.ItemLocatorToMoveTo, slotGUID: value.ItemSlotGUID[0], characterModel: characterAsset.Data.CurrentCharacterModelGUID, characterHeight: characterAsset.Visual.Data.CharacterHeight) : ItemLocatorManager.Instance.GetItemLocatorsByGUID(value.ItemInstanceID, actionUnit.ItemLocatorToMoveTo, characterModel: characterAsset.Data.CurrentCharacterModelGUID, characterHeight: characterAsset.Visual.Data.CharacterHeight, slotGUID: 0uL));
			}
			else
			{
				list = ItemLocatorManager.Instance.GetItemLocatorsByTag(interaction.ItemInstanceID, actionUnit.ItemLocatorToMoveTo, slotTypeGUID: interaction.TargetedLocatorTagGUID, characterModel: characterAsset.Data.CurrentCharacterModelGUID, characterHeight: characterAsset.Visual.Data.CharacterHeight);
			}
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Moving to ItemLocator {actionUnit.ItemLocatorToMoveTo} {list.Count} found", "OnActionStart", 1772, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			if (list.Count > 0)
			{
				Vector3 position = list[0].Position;
				Vector3 normalized = (position - characterAsset.Data.Position).normalized;
				position += normalized * actionUnit.ItemLocatorToMoveToOffset;
				float duration = Vector3.Distance(characterAsset.Data.Position, position) / actionUnit.ItemLocatorToMoveToMoveSpeed;
				interaction.MoveToItemLocatorData = new MoveToItemLocatorData
				{
					StartPosition = characterAsset.Data.Position,
					TargetPosition = position,
					Duration = duration
				};
				currentAction.Data.UpdatesMoveTo = true;
			}
			else
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Can't find ItemLocator {actionUnit.ItemLocatorToMoveTo}", "OnActionStart", 1792, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			}
		}
		if (actionUnit.LeaveGroupOnStart)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Leaving Group {interaction.SocialGroupGUID} because LeaveGroupOnStart is true", "OnActionStart", 1798, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(interaction.SocialGroupGUID, characterAsset.GUID, stayInCurrentInteraction: true);
		}
		if (actionUnit.HasLocomotion && currentAction.Data.UpdatesLocomotion)
		{
			interaction.IsLocomotionRunning = true;
		}
		currentAction.State = AssetCharacterDataCurrentActionState.Running;
	}

	private static void UpdateSocialActivityActionStarted(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit actionUnit)
	{
		var (socialGroup, socialGroupInteraction) = SocialGroupActivityManager.Instance.GetSocialGroupAndInteractionByGUID(interaction.SocialGroupGUID, interaction.GUID);
		if (socialGroup != null && socialGroupInteraction != null && socialGroupInteraction.CurrentActivity.GetCharacterState(characterAsset.GUID) == SocialGroupActivity.CharacterState.MovingToActivity)
		{
			ulong characterAction = socialGroupInteraction.CurrentActivity.GetCharacterAction(characterAsset.GUID);
			if (characterAction == actionUnit.GUID)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"Has started activity {characterAction}", "UpdateSocialActivityActionStarted", 1820, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				SocialGroupActivityManager.Instance.SetCharacterActivityStatus(interaction.SocialGroupGUID, interaction.GUID, characterAsset.GUID, SocialGroupActivity.CharacterState.DoingActivity);
				SocialGroupActivityManager.Instance.MarkCharacterAsDoingActivity(interaction.SocialGroupGUID, interaction.GUID, characterAsset.GUID);
			}
			else
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterInteraction(characterAsset, interaction, $"Moving to activity {characterAction} but is doing {actionUnit.GUID}", "UpdateSocialActivityActionStarted", 1826, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			}
		}
	}

	private UpdateCharacterInteractionResult OnActionUpdate(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit actionUnit, CurrentAction currentAction)
	{
		List<MemoryDataItemStates> list = new List<MemoryDataItemStates>();
		ItemStates itemStates = Settings.Get<ItemStates>();
		ulong itemSkinGUID = interaction.SkinGUID;
		ulong itemCreatorGUID = 0uL;
		if (interaction.ItemInstanceID != -1 && interaction.ItemInstanceIDLoaded != interaction.ItemInstanceID)
		{
			interaction.Item = ItemManager.Instance.GetItemByInstanceID(interaction.ItemInstanceID);
			interaction.ItemInstanceIDLoaded = interaction.ItemInstanceID;
		}
		if (interaction.Item != null)
		{
			itemCreatorGUID = interaction.Item.CreatorGUID;
			if (interaction.Item.CurrentSkinGUID != 0L)
			{
				itemSkinGUID = interaction.Item.CurrentSkinGUID;
			}
			foreach (KeyValuePair<ulong, float> stateValue in interaction.Item.StateValues)
			{
				if (itemStates.GetStateByGUID(stateValue.Key).InjectToMemories)
				{
					list.Add(new MemoryDataItemStates
					{
						StateGUID = stateValue.Key,
						Value = stateValue.Value
					});
				}
			}
		}
		ulong lotTypeGUID = 0uL;
		if (characterAsset.Data.OnLotPerimeterZone != null)
		{
			lotTypeGUID = characterAsset.Data.OnLotPerimeterZone.GetLotTypeGUID();
		}
		ulong lotGUID = 0uL;
		if (characterAsset.Data.OnLotPerimeterZone != null)
		{
			lotGUID = characterAsset.Data.OnLotPerimeterZone.RealLotGUID;
		}
		MemoryManager.Instance.WriteMemory(characterAsset, MemoryLogType.Action, new MemoryData
		{
			LotGUID = lotGUID,
			LotTypeGUID = lotTypeGUID,
			ActionGUID = actionUnit.GUID,
			ItemInstanceID = interaction.ItemInstanceID,
			OtherCharacterGUID = interaction.TargetCharacterGUID,
			ItemStates = list.ToArray(),
			ItemSkinGUID = itemSkinGUID,
			ItemCreatorGUID = itemCreatorGUID
		});
		ItemObjectRoot item = interaction.Item;
		MemoryManager.Instance.WriteMemory(characterAsset, MemoryLogType.Interaction, new MemoryData
		{
			LotGUID = lotGUID,
			LotTypeGUID = lotTypeGUID,
			InteractionGUID = interaction.InteractionSettingGUID,
			ItemInstanceID = interaction.ItemInstanceID,
			ItemGUID = ((item == null) ? 0 : item.CatalogueGUID),
			ItemSkinGUID = itemSkinGUID,
			OtherCharacterGUID = interaction.TargetCharacterGUID
		});
		CharacterManager.Instance.ProcessOutcomes(characterAsset, interaction, currentAction, actionUnit, ActionTiming.During, delegate(string msg)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, msg, "OnActionUpdate", 1892, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		});
		var (socialGroup, socialGroupInteraction) = SocialGroupActivityManager.Instance.GetSocialGroupAndInteractionByGUID(interaction.SocialGroupGUID, interaction.GUID);
		if (socialGroup != null && socialGroupInteraction != null)
		{
			SocialGroupActivity.CharacterState characterState = socialGroupInteraction.CurrentActivity.GetCharacterState(characterAsset.GUID);
			if (characterState == SocialGroupActivity.CharacterState.WaitingBeforeActivity)
			{
				return TryAddSocialGroupActivityAction(characterAsset, interaction, currentAction, socialGroup, actionUnit, socialGroupInteraction, characterState);
			}
			if (socialGroupInteraction.CurrentActivity != null && socialGroupInteraction.CurrentActivity.SocialActivityType == SocialActivityType.RepeatAndEachTurn)
			{
				SocialGroupActivity currentActivity = socialGroupInteraction.CurrentActivity;
				if (currentActivity.LeaderCharacterGUID == characterAsset.GUID && currentActivity.Actions.Skip(1).Contains(actionUnit.GUID))
				{
					string displayName = Settings.Get<Actions>().GetActionByGUID(currentActivity.Actions[0]).DisplayName;
					Logger<UpdateCharacterActions>.GetLogger()?.LogMsg("Character " + characterAsset.Data.FullName + " is leader of activity and is doing the action " + actionUnit.DisplayName + ", and should be doing " + displayName + ",.", "OnActionUpdate", 1909, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					return TryAddSocialGroupActivityAction(characterAsset, interaction, currentAction, socialGroup, actionUnit, socialGroupInteraction, characterState);
				}
			}
		}
		return UpdateCharacterInteractionResult.Continue;
	}

	private OnActionCancelResult CancelCurrentAction(Actions actionsSetting, AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction)
	{
		OnActionCancelResult result = OnActionCancelResult.MarkInteractionToBeDeleted;
		ActionUnit actionByGUID = actionsSetting.GetActionByGUID(currentAction.ActionSettingGUID);
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		if (pathfindingData != null && pathfindingData.PathNodesSegments != null)
		{
			if (!pathfindingData.CanBeCancelled)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Pathfinding is not cancellable, waiting for it to be cancelled.", "CancelCurrentAction", 1928, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				interaction.IsWaitingOnPathfindingToBeCancelled = true;
				return OnActionCancelResult.ContinueCurrentAction;
			}
			PathfindingManager.Instance.SetCharacterPathfindingDataToNull(characterAsset);
		}
		if (!actionByGUID.IsCancellable)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action " + actionByGUID.DisplayName + " is not cancellable, waiting for it to finish.", "CancelCurrentAction", 1937, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return OnActionCancelResult.ContinueCurrentAction;
		}
		currentAction.State = AssetCharacterDataCurrentActionState.Canceled;
		if (currentAction.HasDoneOnStart)
		{
			CharacterManager.Instance.ProcessOutcomes(characterAsset, interaction, currentAction, actionByGUID, ActionTiming.Cancel, delegate(string msg)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, msg, "CancelCurrentAction", 1944, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			});
		}
		MemoryManager.Instance.SetMemoryAsCancelled(characterAsset, MemoryLogType.Action, new MemoryData
		{
			ActionGUID = actionByGUID.GUID,
			ItemInstanceID = interaction.ItemInstanceID,
			OtherCharacterGUID = interaction.TargetCharacterGUID
		});
		MemoryManager.Instance.SetMemoryAsCancelled(characterAsset, MemoryLogType.Interaction, new MemoryData
		{
			InteractionGUID = interaction.InteractionSettingGUID,
			ItemInstanceID = interaction.ItemInstanceID,
			OtherCharacterGUID = interaction.TargetCharacterGUID
		});
		if (interaction.ChildInteractionGUID != 0)
		{
			for (int num = 0; num < characterAsset.Data.CurrentInteractionsInQueue.Count; num++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = characterAsset.Data.CurrentInteractionsInQueue[num];
				if (assetCharacterDataInteraction.GUID == interaction.ChildInteractionGUID)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Cancelling child interaction {assetCharacterDataInteraction.GUID} because parent action is being cancelled.", "CancelCurrentAction", 1956, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeCanceled;
					interaction.IsWaitingToBeSetRunning = true;
					return OnActionCancelResult.MarkInteractionPending;
				}
			}
		}
		if (currentAction.Data.SkipPostureTransitionToStanding)
		{
			if (ActionManager.IsPostureTransitionAction(actionsSetting, currentAction.ActionSettingGUID))
			{
				return OnActionCancelResult.ContinueCurrentAction;
			}
		}
		else
		{
			switch (TryInsertActionsTransitioningToStanding(characterAsset, interaction, currentAction))
			{
			case TryTransitionResult.KeepRunning:
				return OnActionCancelResult.ContinueCurrentAction;
			case TryTransitionResult.RunNextAction:
				return OnActionCancelResult.RunNextAction;
			}
		}
		return result;
	}

	private bool ShouldActionComplete(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit actionUnit, CurrentAction currentAction)
	{
		bool flag = false;
		float num = ParaTime.TotalMinutes - currentAction.StartParaTimeMinutes;
		float num2 = Time.fixedTime - currentAction.StartParaTimeMinutes;
		switch (actionUnit.EndCondition)
		{
		case ActionEndCondition.FixedDurationInMinutes:
			flag = num >= actionUnit.EndConditionFixedDurationInMinutes;
			break;
		case ActionEndCondition.RealtimeDurationInSeconds:
			flag = num2 >= actionUnit.EndConditionRealtimeSeconds;
			break;
		case ActionEndCondition.FlexibleDurationInMinutes:
		{
			float num4 = actionUnit.EndConditionFixedDurationInMinutes;
			(bool, float) statusEffectValueForEffectType = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.FlexibleActionSpeedMultiplier, 0uL, characterAsset);
			if (statusEffectValueForEffectType.Item1)
			{
				num4 /= statusEffectValueForEffectType.Item2;
			}
			flag = num >= num4;
			break;
		}
		case ActionEndCondition.AnimationsEnded:
			flag = (!interaction.IsActionPerformedVisually && num >= 3.5f) || (interaction.IsActionPerformedVisually && interaction.AnimationContainerPlayingData != null && interaction.AnimationContainerPlayingData.CompletedTheAnimationContainer);
			break;
		case ActionEndCondition.MoveToLocatorEnded:
			flag = interaction.MoveToItemLocatorData == null;
			break;
		case ActionEndCondition.LocomotionEnded:
			flag = !interaction.IsLocomotionRunning;
			break;
		case ActionEndCondition.RequirementsAreFulfilled:
		{
			flag = num >= actionUnit.MinimumDurationInMinutes;
			if (!flag)
			{
				break;
			}
			ContextRequirement[] requirements = actionUnit.Requirements;
			foreach (ContextRequirement requirement in requirements)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
				{
					CharacterGUID = characterAsset.GUID,
					OtherCharacterGUID = interaction.TargetCharacterGUID,
					ItemInstanceID = interaction.ItemInstanceID,
					SocialGroupGUID = interaction.SocialGroupGUID
				}))
				{
					flag = false;
					break;
				}
			}
			break;
		}
		case ActionEndCondition.InstantNoQueue:
			flag = true;
			break;
		case ActionEndCondition.EveryoneInSocialClusterIsDone:
			flag = SocialGroupManager.Instance.GetSocialGroupCluster(interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID).Item2.CharactersInCluster.All((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.Status == SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToLeave);
			break;
		case ActionEndCondition.AudioContainerReferencedBySkinIsDone:
		{
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(interaction.SkinGUID);
			if (skinByGUID == null)
			{
				flag = num >= 1f;
				break;
			}
			SkinProperty property = skinByGUID.GetProperty(actionUnit.AudioContainerSkinTag);
			AudioUnit audioUnitByGUID = AudioManager.Instance.GetAudioUnitByGUID(property.AudioToPlay);
			if (audioUnitByGUID == null)
			{
				flag = true;
				break;
			}
			AssetAudio assetOfType = AssetManager.Instance.GetAssetOfType<AssetAudio>(audioUnitByGUID.AudioAsset);
			if (assetOfType == null)
			{
				flag = true;
			}
			else if (!assetOfType.IsLoading && assetOfType.IsLoaded)
			{
				float num3 = Mathf.Max(0.01666f, StorytellerManager.Instance.CurrentStoryteller.MinutesPerRealLifeSeconds);
				flag = num >= assetOfType.AudioClip.length * num3;
			}
			break;
		}
		case ActionEndCondition.AfterStart:
			flag = true;
			break;
		case ActionEndCondition.None:
			flag = false;
			break;
		default:
			Logging<UpdateCharacterActions>.LogError($"EndCondition {actionUnit.EndCondition} not implemented yet.", "ShouldActionComplete", 2079, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			break;
		}
		if (actionUnit.SocialClusterRules != 0 && interaction.SocialGroupClusterGUID != 0)
		{
			SocialGroup.SocialGroupCluster item = SocialGroupManager.Instance.GetSocialGroupCluster(interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID).Item2;
			if ((item == null || item.CurrentStatus == SocialGroup.ClusterStatus.Canceling) && !interaction.IsCancelling)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "SocialClusterRules for action " + actionUnit.DisplayName + " are met, but the cluster is already null or canceling, not marking the interaction to be cancelled again.", "ShouldActionComplete", 2088, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				interaction.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
		}
		if (flag)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Action {actionUnit.DisplayName} is completed because {actionUnit.EndCondition} is met.", "ShouldActionComplete", 2094, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		return flag;
	}

	private void OnActionEnd(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit)
	{
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action " + actionUnit.DisplayName + " doing OnActionEnd", "OnActionEnd", 2101, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		CharacterManager.Instance.ProcessOutcomes(characterAsset, interaction, currentAction, actionUnit, ActionTiming.End, delegate(string msg)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, msg, "OnActionEnd", 2102, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		});
		foreach (ulong audioToStopIfActionStop in interaction.AudioToStopIfActionStops)
		{
			audioToStopIfActionStop.Stop(characterAsset.GUID);
		}
		interaction.AudioToStopIfActionStops.Clear();
		List<ulong> actionsToIgnore = (from x in interaction.CurrentActionList.Skip(interaction.CurrentActionListIndex + 1)
			select x.ActionSettingGUID).ToList();
		ActionChainingAutonomy triggeredActionChaining = AutonomyManager.Instance.FindTriggeringActionChainingAutonomy(actionUnit.GUID, characterAsset.GUID, actionsToIgnore);
		if (triggeredActionChaining != null)
		{
			if (triggeredActionChaining.ActionToInject == 0L)
			{
				UnityEngine.Debug.LogError("ActionChaining " + triggeredActionChaining.DisplayName + " but ActionToInject is 0, skipping it.");
				return;
			}
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action " + actionUnit.DisplayName + " triggered ActionChaining " + triggeredActionChaining.DisplayName, "OnActionEnd", 2117, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			CurrentAction currentAction2 = AddAction(interaction, interaction.CurrentActionListIndex + 1, triggeredActionChaining.ActionToInject, triggeredActionChaining.SkipSocialClusters);
			currentAction.Data.SkipPostureTransitionToStanding |= triggeredActionChaining.SkipTriggeringActionPostureChange;
			if (actionUnit.SitOnConnectedSitting || actionUnit.SittingItemFinderRule != 0)
			{
				currentAction2.Data.SkipPostureTransitionToStanding = true;
			}
			currentAction2.OnPreStart = (Action)Delegate.Combine(currentAction2.OnPreStart, (Action)delegate
			{
				switch (triggeredActionChaining.InteractionTargetItem)
				{
				case ActionChainingAutonomyTargetItem.SetToNone:
					interaction.ItemInstanceID = -1;
					interaction.TargetItem = ItemIDAndSlotOption.None;
					interaction.UsedItem = ItemIDAndSlotOption.None;
					break;
				case ActionChainingAutonomyTargetItem.UseLastCreatedItem:
					interaction.ItemInstanceID = characterAsset.Data.LastItemCreatedInstanceID;
					interaction.TargetItem = ItemIDAndSlotOption.None;
					interaction.UsedItem = ItemIDAndSlotOption.None;
					break;
				}
			});
		}
		switch (actionUnit.LoopType)
		{
		case AnimationLoopType.LoopForever:
			AddAction(interaction, interaction.CurrentActionListIndex + 1, actionUnit.GUID, skipSocialClusters: true);
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Is LoopForever, adding it a copy at index {interaction.CurrentActionListIndex + 1}.", "OnActionEnd", 2153, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			break;
		default:
			Logging<UpdateCharacterActions>.LogError($"LoopType {actionUnit.LoopType} not implemented yet.", "OnActionEnd", 2156, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			break;
		case AnimationLoopType.PlayOnce:
			break;
		}
		if (currentAction.Data.PostureAtEndGUID != 0)
		{
			characterAsset.Data.CurrentPosture = currentAction.Data.PostureAtEndGUID;
			string displayName = Settings.Get<Actions>().GetPostureByGUID(currentAction.Data.PostureAtEndGUID).DisplayName;
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Posture changed to " + displayName + " at the end of the action", "OnActionEnd", 2164, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		if (!actionUnit.HasLocomotion)
		{
			return;
		}
		if (interaction.TargetItem.IsSomeValue)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Finished a locomotion to item {interaction.ItemInstanceID}, setting it being used.", "OnActionEnd", 2171, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			interaction.UsedItem = interaction.TargetItem;
		}
		else
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Finished a locomotion.", "OnActionEnd", 2176, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		AssetCharacter assetCharacter = null;
		if (characterAsset.Data.CarryingCharacterGUID != 0)
		{
			assetCharacter = CharacterManager.Instance.GetCharacterByGUID(characterAsset.Data.CarryingCharacterGUID);
		}
		if (actionUnit.OnCharacterBeingRestrictedToItem)
		{
			assetCharacter = CharacterManager.Instance.GetCharacterByGUID(interaction.TargetCharacterGUID);
			UnityEngine.Debug.Log($"Character {characterAsset.GUID} is restricted on item {assetCharacter.Data.RestrictedOnItem}, waiting for locomotion to be done.");
		}
		if (assetCharacter == null)
		{
			return;
		}
		ulong waitForHoldingCharacterHasFinishedLocomotionAction = Settings.Get<CharacterCarrying>().WaitForHoldingCharacterHasFinishedLocomotionAction;
		foreach (AssetCharacterDataInteraction item in assetCharacter.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.Running)
			{
				continue;
			}
			foreach (CurrentAction currentAction3 in item.CurrentActionList)
			{
				if (currentAction3.ActionSettingGUID == waitForHoldingCharacterHasFinishedLocomotionAction)
				{
					SetCurrentActionToDone(assetCharacter, item, currentAction3, actionUnit);
					item.CurrentActionListIndex++;
					break;
				}
			}
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Finished a locomotion with carryied character " + assetCharacter.Data.FullName + ". ", "OnActionEnd", 2210, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
	}

	private UpdateCharacterInteractionResult CompleteTheAction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit actionUnit)
	{
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Action is completed", "CompleteTheAction", 2217, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		SetCurrentActionToDone(characterAsset, interaction, currentAction, actionUnit);
		interaction.AnimationContainerPlayingData = null;
		UpdateCharacterInteractionResult updateCharacterInteractionResult = UpdateCharacterInteractionResult.DeleteInteraction;
		if (interaction.ChildInteractionGUID != 0 && actionUnit.SittingItemFinderRule != 0)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Skipping posture transition to standing because there is a child interaction and a sitting item finder rule.", "CompleteTheAction", 2228, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		else if (!currentAction.Data.SkipPostureTransitionToStanding)
		{
			if (TryInsertActionsTransitioningToStanding(characterAsset, interaction, currentAction) != TryTransitionResult.None)
			{
				updateCharacterInteractionResult = UpdateCharacterInteractionResult.Continue;
			}
		}
		else
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, "Skipping posture transition to standing.", "CompleteTheAction", 2237, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		if (!currentAction.Data.SkipSocialClusters && interaction.SocialGroupGUID != 0L && interaction.SocialGroupClusterGUID != 0L && !interaction.SocialGroupIsSolo)
		{
			if (actionUnit.WaitForEveryoneToBeDone)
			{
				ulong waitForOthersHangoutAction = Settings.Get<SocialClusters>().WaitForOthersHangoutAction;
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Adding idle action {waitForOthersHangoutAction} to wait for others to finish.", "CompleteTheAction", 2245, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				CurrentAction currentAction2 = AddAction(interaction, -1, waitForOthersHangoutAction);
				currentAction2.OnStart = (Action)Delegate.Combine(currentAction2.OnStart, (Action)delegate
				{
					SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToLeave);
				});
				updateCharacterInteractionResult = UpdateCharacterInteractionResult.Continue;
			}
			else
			{
				SocialGroupManager.Instance.SetCharacterClusterStatus(characterAsset.GUID, interaction.GUID, interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.Leaving);
			}
		}
		var (socialGroup, socialGroupInteraction) = SocialGroupActivityManager.Instance.GetSocialGroupAndInteractionByGUID(interaction.SocialGroupGUID, interaction.GUID);
		if (socialGroup != null && socialGroupInteraction != null && socialGroupInteraction.CurrentActivity.GetCharacterAction(characterAsset.GUID) == actionUnit.GUID)
		{
			socialGroupInteraction.CurrentActivity.RemoveCharacterAction(characterAsset.GUID);
		}
		interaction.CurrentActionListIndex++;
		if (interaction.CurrentActionListIndex < interaction.CurrentActionList.Count)
		{
			updateCharacterInteractionResult = UpdateCharacterInteractionResult.Continue;
		}
		if (interaction.IsCancelling)
		{
			interaction.State = AssetCharacterDataInteractionState.Cancelling;
			return UpdateCharacterInteractionResult.RerunCurrentInteraction;
		}
		if (interaction.ChildInteractionGUID != 0 && actionUnit.SittingItemFinderRule != 0)
		{
			for (int num = 0; num < characterAsset.Data.CurrentInteractionsInQueue.Count; num++)
			{
				if (characterAsset.Data.CurrentInteractionsInQueue[num].GUID == interaction.ChildInteractionGUID)
				{
					Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Cancelling sitting child interaction {interaction.ChildInteractionGUID} and setting current interaction to pending.", "CompleteTheAction", 2283, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
					characterAsset.Data.CurrentInteractionsInQueue[num].State = AssetCharacterDataInteractionState.ToBeCanceled;
					interaction.IsWaitingToBeSetRunning = true;
					interaction.State = AssetCharacterDataInteractionState.Pending;
					return UpdateCharacterInteractionResult.Continue;
				}
			}
		}
		if (updateCharacterInteractionResult == UpdateCharacterInteractionResult.DeleteInteraction)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Action was marked as {AssetCharacterDataInteractionState.ToBeDeleted}.", "CompleteTheAction", 2294, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			interaction.State = AssetCharacterDataInteractionState.ToBeDeleted;
		}
		return updateCharacterInteractionResult;
	}

	private static UpdateCharacterInteractionResult GetResultForLocomotionPathFailure(ActionUnit actionUnit)
	{
		return actionUnit.OnLocomotionPathFailure switch
		{
			OnLocomotionPathFailure.CancelInteraction => UpdateCharacterInteractionResult.CancelInteraction, 
			OnLocomotionPathFailure.EndAction => UpdateCharacterInteractionResult.EndCurrentAction, 
			OnLocomotionPathFailure.Continue => UpdateCharacterInteractionResult.Continue, 
			_ => UpdateCharacterInteractionResult.Continue, 
		};
	}

	private TryTransitionResult TryInsertActionsTransitioningToStanding(AssetCharacter assetCharacter, AssetCharacterDataInteraction interaction, CurrentAction currentAction)
	{
		Actions actions = Settings.Get<Actions>();
		ActionUnit actionByGUID = actions.GetActionByGUID(currentAction.ActionSettingGUID);
		ulong num = ActionManager.FindPostureTransitionFromAction(actions, actionByGUID.GUID);
		bool flag = actions.IsDefaultStandingPosture(assetCharacter.Data.CurrentPosture);
		bool flag2 = actions.IsDefaultStandingPosture(num);
		if (flag && flag2)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(assetCharacter, interaction, currentAction, "Current action is standing and moving to standing => let the action finish.", "TryInsertActionsTransitioningToStanding", 2322, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return TryTransitionResult.None;
		}
		if (num != 0)
		{
			if (flag2)
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(assetCharacter, interaction, currentAction, "Current action is moving to standing => let the action finish.", "TryInsertActionsTransitioningToStanding", 2329, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
				return TryTransitionResult.KeepRunning;
			}
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(assetCharacter, interaction, currentAction, "Current action is moving to non-standing posture => let the action finish and insert posture transition to standing.", "TryInsertActionsTransitioningToStanding", 2334, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			ulong defaultPostureForCharacter = actions.GetDefaultPostureForCharacter(assetCharacter.GUID);
			InsertPostureTransition(actions, assetCharacter, interaction, currentAction, num, defaultPostureForCharacter, interaction.CurrentActionListIndex);
			return TryTransitionResult.KeepRunning;
		}
		if (flag)
		{
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(assetCharacter, interaction, currentAction, "Current action is standing => let the action finish.", "TryInsertActionsTransitioningToStanding", 2342, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			return TryTransitionResult.None;
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(assetCharacter, interaction, currentAction, "Current action is not moving to standing posture => insert posture transition to standing.", "TryInsertActionsTransitioningToStanding", 2347, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		ulong defaultPostureForCharacter2 = actions.GetDefaultPostureForCharacter(assetCharacter.GUID);
		InsertPostureTransition(actions, assetCharacter, interaction, currentAction, assetCharacter.Data.CurrentPosture, defaultPostureForCharacter2, interaction.CurrentActionListIndex + 1);
		return TryTransitionResult.RunNextAction;
	}

	private void PrintActionsAndPostures(AssetCharacterDataInteraction interaction, Actions actionsSetting, string v)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(v + "\nCurrent action list:");
		for (int i = 0; i < interaction.CurrentActionList.Count; i++)
		{
			if (i == interaction.CurrentActionListIndex)
			{
				stringBuilder.Append("->");
			}
			stringBuilder.AppendLine(actionsSetting.GetActionByGUID(interaction.CurrentActionList[i].ActionSettingGUID).DisplayName);
		}
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}

	private void InsertPostureTransition(Actions actionsSetting, AssetCharacter assetCharacter, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ulong fromPosture, ulong toPosture, int insertAtIndex = -1)
	{
		if (fromPosture == 0L)
		{
			fromPosture = actionsSetting.GetDefaultPostureForCharacter(assetCharacter.GUID);
		}
		if (toPosture == 0L)
		{
			toPosture = actionsSetting.GetDefaultPostureForCharacter(assetCharacter.GUID);
		}
		List<ulong> transitionActionsToSwitchBetweenTwoPostures = ActionManager.Instance.GetTransitionActionsToSwitchBetweenTwoPostures(actionsSetting, fromPosture, toPosture);
		if (transitionActionsToSwitchBetweenTwoPostures.Count == 0)
		{
			return;
		}
		int num = 0;
		string text = ((fromPosture == 0L) ? "Default standing" : actionsSetting.GetPostureByGUID(fromPosture).DisplayName);
		string text2 = ((toPosture == 0L) ? "Default standing" : actionsSetting.GetPostureByGUID(toPosture).DisplayName);
		string text3 = $"Inserting transition actions from {text} to {text2} at starting index {insertAtIndex}. Actions to inject ({transitionActionsToSwitchBetweenTwoPostures.Count}): ";
		foreach (ulong item in transitionActionsToSwitchBetweenTwoPostures)
		{
			int index = ((insertAtIndex == -1) ? (-1) : (insertAtIndex + num++));
			AddAction(interaction, index, item, skipSocialClusters: true, skipPostureTransitionToStanding: true).Data.SkipStartingPostureChange = true;
			ActionUnit actionByGUID = actionsSetting.GetActionByGUID(item);
			text3 = text3 + actionByGUID.DisplayName + ", ";
		}
		Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(assetCharacter, interaction, currentAction, text3, "InsertPostureTransition", 2393, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
	}

	private void InsertLocomotionToSocialClusterPosition(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, Actions actionsSetting, ActionUnit actionUnit, SocialPlacementUnit myPosition, CurrentAction currentAction)
	{
		currentAction.Data.LocomotionRequiresFindingLocator = false;
		if (myPosition.PositionType == SocialPlacementUnit.PositionTypes.PostureOnItem)
		{
			if (!ItemSlotManager.Instance.GetCharacterCurrentUsedItemSlots(characterAsset).Any((ItemIDAndSlot x) => x.ItemInstanceID == myPosition.ItemInstanceID && x.ItemInstanceID == myPosition.ItemInstanceID))
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = new AssetCharacterDataInteraction
				{
					GUID = AssetManager.GetNewGUID(),
					InteractionSettingGUID = myPosition.InteractionGUIDToPerformOnItemSlot,
					State = AssetCharacterDataInteractionState.Pending,
					ClickedWorldPosition = myPosition.Position,
					CreatedFrameCount = Time.frameCount,
					ItemInstanceID = myPosition.ItemInstanceID,
					TargetCharacterGUID = 0uL,
					Target = new InteractionTarget
					{
						WorldPosition = myPosition.Position,
						ItemInstanceID = myPosition.ItemInstanceID
					},
					ParentInteractionGUID = interaction.GUID,
					InteractionRequirementsCheckData = new InteractionRequirementsCheckData
					{
						CharacterGUID = characterAsset.GUID,
						ItemInstanceID = myPosition.ItemInstanceID
					}
				};
				_interactionsToInsertAtUpdateEnd.Add((characterAsset, assetCharacterDataInteraction, interaction.CurrentActionListIndex));
				interaction.State = AssetCharacterDataInteractionState.Pending;
				currentAction.Data.SkipLocomotion = true;
				interaction.ChildInteractionGUID = assetCharacterDataInteraction.GUID;
				InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(myPosition.InteractionGUIDToPerformOnItemSlot);
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacter(characterAsset, $"Character is not in position {myPosition.PositionType} {myPosition.Position} on item {myPosition.ItemInstanceID} => inserting interaction {interactionByGUID.DisplayName} at index {interaction.CurrentActionListIndex}.", "InsertLocomotionToSocialClusterPosition", 2437, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			}
			else
			{
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacter(characterAsset, $"Character is already in position {myPosition.PositionType} {myPosition.Position} on item {myPosition.ItemInstanceID}.", "InsertLocomotionToSocialClusterPosition", 2441, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
			}
		}
		else if (myPosition.PositionType == SocialPlacementUnit.PositionTypes.Floor)
		{
			currentAction.Data.SkipLocomotion = true;
			ulong num = 0uL;
			CurrentAction currentAction2 = AddAction(actionGUID: (!actionUnit.HasLocomotion) ? actionsSetting.DefaultLocomotionAction : actionUnit.GUID, interaction: interaction, index: interaction.CurrentActionListIndex, skipSocialClusters: true);
			currentAction2.Data.SkipUseChair = true;
			currentAction2.Data.LocomotionTargetPosition = Option<Vector3>.Some(myPosition.Position);
			currentAction2.Data.LocomotionTargetRotation = Option<float>.Some(myPosition.TargetRotationY);
			currentAction2.Data.LocomotionRequiresFindingLocator = false;
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Inserting locomotion action from {myPosition.PositionType} to {myPosition.Position}, with rotation {currentAction2.Data.LocomotionTargetRotation} from social cluster", "InsertLocomotionToSocialClusterPosition", 2459, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
		else if (myPosition.PositionType == SocialPlacementUnit.PositionTypes.TargetItemSlot)
		{
			currentAction.Data.SkipLocomotion = true;
			ulong num2 = 0uL;
			CurrentAction currentAction3 = AddAction(actionGUID: (!actionUnit.HasLocomotion) ? actionsSetting.DefaultLocomotionAction : actionUnit.GUID, interaction: interaction, index: interaction.CurrentActionListIndex, skipSocialClusters: true);
			currentAction3.Data.SkipUseChair = true;
			currentAction3.Data.LocomotionTargetPosition = Option<Vector3>.Some(myPosition.Position);
			currentAction3.Data.LocomotionTargetRotation = Option<float>.Some(myPosition.TargetRotationY);
			currentAction3.Data.LocomotionRequiresFindingLocator = false;
			interaction.ItemInstanceID = myPosition.ItemInstanceID;
			interaction.TargetItem = ItemIDAndSlotOption.Some(new ItemIDAndSlot(myPosition.ItemInstanceID, new List<ulong> { myPosition.ItemSlotGUID }, myPosition.Position, myPosition.TargetRotationY, 0uL));
			Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"Inserting locomotion action from {myPosition.PositionType} to {myPosition.Position}, with rotation {currentAction3.Data.LocomotionTargetRotation} from social cluster", "InsertLocomotionToSocialClusterPosition", 2479, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActions.cs");
		}
	}

	private void FormSocialGroupCluster(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, ActionUnit action)
	{
		SocialGroup.SocialGroupCluster item = SocialGroupManager.Instance.GetSocialGroupCluster(interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID).Item2;
		if (item.CurrentStatus == SocialGroup.ClusterStatus.BeforeForming)
		{
			SocialGroupManager.FormSocialGroupCluster(action, item);
		}
	}

	private CurrentAction AddAction(AssetCharacterDataInteraction interaction, int index, ulong actionGUID, bool skipSocialClusters = false, bool skipPostureTransitionToStanding = false)
	{
		CurrentAction currentAction = new CurrentAction(actionGUID);
		currentAction.Data.SkipSocialClusters = skipSocialClusters;
		currentAction.Data.SkipPostureTransitionToStanding = skipPostureTransitionToStanding;
		if (index == -1)
		{
			interaction.CurrentActionList.Add(currentAction);
		}
		else
		{
			interaction.CurrentActionList.Insert(index, currentAction);
		}
		return currentAction;
	}

	private bool CreatePathfindingLocomotionPath(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction)
	{
		if (characterAsset.Data.PathfindingData != null && characterAsset.Data.PathfindingData.InteractionGUID == interaction.GUID)
		{
			if (characterAsset.Data.PathfindingData.PreGenerated)
			{
				return true;
			}
			UnityEngine.Debug.LogError("TELL RICHARD : WHAT !?");
			characterAsset.Data.PathfindingData = null;
			return false;
		}
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		(Vector3, Option<float>) destinationEndPosition = GetDestinationEndPosition(interaction, currentAction);
		characterAsset.Data.PathfindingData = new CharacterPathfindingData
		{
			InteractionGUID = interaction.GUID
		};
		bool flag = true;
		string arg = "";
		if (characterLocomotion.AlwaysUseWaypointNpcWalk)
		{
			(TownWaypointManager.GeneratePathfindingDataFromCachedPathResult, string) tuple = GenerateCharacterPathFromWaypoints(characterAsset, destinationEndPosition, interaction.GUID);
			flag = tuple.Item1 == TownWaypointManager.GeneratePathfindingDataFromCachedPathResult.Success;
			if (!flag)
			{
				arg = $"AlwaysUseWaypointNpcWalk is enabled, but failed to generate waypoint path because: {tuple.Item1} - {tuple.Item2}";
			}
		}
		else
		{
			flag = GenerateCharacterPath(characterAsset, destinationEndPosition, interaction.GUID);
			if (!flag)
			{
				if (characterLocomotion.NeverUseWaypointNpcWalk)
				{
					arg = "NavMesh pathfinding failed and falling back to waypoint pathfinding is disabled.";
				}
				else
				{
					(TownWaypointManager.GeneratePathfindingDataFromCachedPathResult, string) tuple2 = GenerateCharacterPathFromWaypoints(characterAsset, destinationEndPosition, interaction.GUID);
					flag = tuple2.Item1 == TownWaypointManager.GeneratePathfindingDataFromCachedPathResult.Success;
					if (!flag)
					{
						arg = $"NavMesh pathfinding failed, and fallback to waypoint pathfinding also failed because: {tuple2.Item1} - {tuple2.Item2}";
					}
				}
			}
		}
		bool flag2 = !interaction.IsFromIdleAutonomy && !interaction.IsFromForcedAutonomy;
		if (!flag)
		{
			characterAsset.Data.PathfindingData = null;
			if (flag2)
			{
				UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIProfileError_CannotGetToLocation"), destinationEndPosition.Item1);
				GizmosManager.Instance.DrawLineFromPointToVectorUp(destinationEndPosition.Item1, 5f, Color.red);
				Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"<color=#aa0000>Failed to generate path to destination {destinationEndPosition.Item1} because {arg}.</color>", "CreatePathfindingLocomotionPath", 75, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActionsLocomotion.cs");
			}
			if (Settings.Get<CharacterLocomotion>().DebugBreakGameOnPathfindingFailure)
			{
				if (Settings.Get<CharacterLocomotion>().ZoomOnCharacterWhenPathfindingFails)
				{
					PlayerManager.Instance.HybridPlayer1.Player.CameraCurrentCharacterFollowTarget = characterAsset.GUID;
					if (!flag2)
					{
						Logger<UpdateCharacterActions>.GetLogger()?.LogCharacterAction(characterAsset, interaction, currentAction, $"<color=#aa0000>Failed to generate path to destination {destinationEndPosition.Item1} because {arg}.</color>", "CreatePathfindingLocomotionPath", 85, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterActionsLocomotion.cs");
					}
				}
				ParaTime.IsPausedByPlayer = true;
			}
		}
		return flag;
	}

	private (TownWaypointManager.GeneratePathfindingDataFromCachedPathResult result, string message) GenerateCharacterPathFromWaypoints(AssetCharacter characterAsset, (Vector3 EndPosition, Option<float> targetRotation) endPositionRotation, ulong interactionGUID)
	{
		List<TownWaypoint> waypoints = TownWaypointManager.Instance.FindPath(characterAsset.Data.Position, endPositionRotation.EndPosition);
		characterAsset.Data.CurrentTownAutonomyWalkPath = AutonomyManager.Instance.GetPath(waypoints, characterAsset.Data.Position, endPositionRotation.EndPosition);
		return TownWaypointManager.Instance.GeneratePathfindingDataFromCachedPathForCharacter(characterAsset, interactionGUID, characterAsset.Data.CurrentTownAutonomyWalkPath, endPositionRotation.targetRotation);
	}

	private bool GenerateCharacterPath(AssetCharacter characterAsset, (Vector3 EndPosition, Option<float> targetRotation) endPositionRotation, ulong interactionGUID)
	{
		Vector3 position = characterAsset.Data.Position;
		CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
		float characterHeight = characterAsset.Visual.Data.CharacterHeight;
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		bool characterGoingDownStairsBackward = ContextEvaluationManager.Instance.Evaluate(characterLocomotion.StairsGoingDownBackwardContextRequirement, new ContextData
		{
			CharacterGUID = characterAsset.GUID
		});
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		NavMeshPath characterPath = PathfindingManager.Instance.GetCharacterPath(characterAsset, position, endPositionRotation.EndPosition);
		if (characterPath.status != NavMeshPathStatus.PathComplete || characterLocomotion.AlwaysUseWaypointNpcWalk)
		{
			pathfindingData.CurrentPoint = 1;
			return false;
		}
		stopwatch.Stop();
		Stopwatch stopwatch2 = new Stopwatch();
		stopwatch2.Start();
		pathfindingData.PathStartingPosition = position;
		pathfindingData.PathNodesSegments = new List<PathNodesSegment>();
		PathNodesSegment currentPathNodesSegment = new PathNodesSegment
		{
			StartPosition = position,
			Nodes = new List<PathNode>()
		};
		float num = 0f;
		Vector3 vector = position;
		for (int i = 1; i < characterPath.corners.Length; i++)
		{
			Vector3 vector2 = characterPath.corners[i];
			num += Vector3.Distance(vector, vector2);
			PathfindingManager.AddCornerToPath(pathfindingData, ref currentPathNodesSegment, vector, vector2, characterHeight, characterGoingDownStairsBackward);
			vector = vector2;
		}
		if (currentPathNodesSegment.Nodes.Count > 0)
		{
			pathfindingData.PathNodesSegments.Add(currentPathNodesSegment);
		}
		if (pathfindingData.PathNodesSegments.Count == 0 && characterPath.corners.Length == 1)
		{
			pathfindingData.PathNodesSegments.Add(new PathNodesSegment
			{
				StartPosition = position,
				Nodes = new List<PathNode>
				{
					new PathNode
					{
						Position = endPositionRotation.EndPosition,
						Link = PathLink.CreateWalkLink()
					}
				}
			});
		}
		if (endPositionRotation.targetRotation.IsSomeValue && pathfindingData.PathNodesSegments.Count > 0)
		{
			PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[pathfindingData.PathNodesSegments.Count - 1];
			pathNodesSegment.Nodes[pathNodesSegment.Nodes.Count - 1].TargetRotation = endPositionRotation.targetRotation;
		}
		pathfindingData.TotalPathDistance = num;
		stopwatch2.Stop();
		_ = (float)(stopwatch.ElapsedTicks + stopwatch2.ElapsedTicks) / 10000f;
		stopwatch.Restart();
		return true;
	}

	private void PrintSegments(List<PathNodesSegment> pathNodesSegments)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PathNodesSegment pathNodesSegment in pathNodesSegments)
		{
			stringBuilder.AppendLine("Segment:");
			foreach (PathNode node in pathNodesSegment.Nodes)
			{
				stringBuilder.AppendLine($"\t{node.Position} - {node.Link.NavMeshLinkType}");
			}
		}
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}

	private void CreateNavmeshLinkAction(CharacterPathfindingData pathfindingData, AssetCharacterDataInteraction interaction, ulong baseLocomotionActionGUID, PathLinkResult pathLinkResult, int nodeIndex, Vector3 targetPosition, ref int actionIndex)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		Vector3 vector = pathLinkResult.PathLink.ItemObjectNavMeshLink.StartPoint.transform.position;
		Vector3 vector2 = pathLinkResult.PathLink.ItemObjectNavMeshLink.EndPoint.transform.position;
		bool flag = !pathLinkResult.NavMeshLinkReversed;
		if (pathLinkResult.NavMeshLinkReversed)
		{
			Vector3 vector3 = vector;
			Vector3 vector4 = vector2;
			vector2 = vector3;
			vector = vector4;
		}
		if (pathLinkResult.PathLink.NavMeshLinkType == NavMeshLinkType.Ladder)
		{
			Quaternion lookingRotation = GetLookingRotation(pathLinkResult.PathLink.ItemObjectNavMeshLink.transform.position, targetPosition);
			ulong actionGUID = (flag ? characterLocomotion.GrabLadderFromBottomAction : characterLocomotion.GrabLadderFromTopAction);
			CreateDirectMovementAction(pathfindingData, interaction, pathLinkResult, ref nodeIndex, ref actionIndex, actionGUID, vector, lookingRotation);
			ulong actionGUID2 = (flag ? characterLocomotion.ClimbLadderAction : characterLocomotion.ClimbLadderAction);
			CreateDirectMovementAction(pathfindingData, interaction, pathLinkResult, ref nodeIndex, ref actionIndex, actionGUID2, vector2, lookingRotation);
			ulong actionGUID3 = (flag ? characterLocomotion.DismountLadderFromTopAction : characterLocomotion.DismountLadderFromBottomAction);
			CreateDirectMovementAction(pathfindingData, interaction, pathLinkResult, ref nodeIndex, ref actionIndex, actionGUID3, targetPosition, lookingRotation);
		}
	}

	private static Quaternion GetLookingRotation(Vector3 from, Vector3 to)
	{
		Vector3 forward = to - from;
		forward.y = 0f;
		forward.Normalize();
		return Quaternion.LookRotation(forward, Vector3.up);
	}

	private void CreateDirectMovementAction(CharacterPathfindingData pathfindingData, AssetCharacterDataInteraction interaction, PathLinkResult pathLinkResult, ref int nodeIndex, ref int actionIndex, ulong actionGUID, Vector3 destination, Quaternion endRotation)
	{
		AddAction(interaction, ++actionIndex, actionGUID, skipSocialClusters: true);
	}

	private (Vector3 EndPosition, Option<float> targetRotation) GetDestinationEndPosition(AssetCharacterDataInteraction interaction, CurrentAction currentAction)
	{
		if (!currentAction.Data.LocomotionTargetPosition.IsSome(out var value))
		{
			return (EndPosition: Vector3.zero, targetRotation: Option<float>.None);
		}
		float3 obj = value;
		Option<float> item = Option<float>.None;
		if (interaction.LocomotionEndRotation.IsSomeValue)
		{
			item = interaction.LocomotionEndRotation;
		}
		if (currentAction.Data.LocomotionTargetRotation.IsSomeValue)
		{
			item = currentAction.Data.LocomotionTargetRotation;
		}
		return (EndPosition: obj, targetRotation: item);
	}
}
