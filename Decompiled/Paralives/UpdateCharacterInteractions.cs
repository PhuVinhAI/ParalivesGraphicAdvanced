using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class UpdateCharacterInteractions : ParaSystemBase
{
	public static CodeProfiler UpdateCharacterInteractionsProfiler;

	public override void Update()
	{
		UpdateCharacterInteractionsProfiler?.Reset();
		UpdateCharacterInteractionsProfiler?.Start("UpdateCharacterInteractions", "Update", 19, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
		Actions actionSettings = Settings.Get<Actions>();
		Interactions interactionSettings = Settings.Get<Interactions>();
		_ = InteractionManager.Instance;
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter characterAsset = CharacterManager.Instance.Characters[i];
			if (characterAsset.Data.CurrentInteractionsInQueue.Count == 0)
			{
				UpdateCharacterInteractionsProfiler?.Start("Checking if should remove from empty social cluster because there is no interaction in the queue", "Update", 31, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
				foreach (SocialGroup socialGroup in SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups)
				{
					foreach (SocialGroup.SocialGroupCluster cluster in socialGroup.Clusters)
					{
						if (cluster.CharactersInCluster.Any((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.CharacterGUID == characterAsset.GUID))
						{
							SocialGroupManager.Instance.RemoveCharacterFromSocialCluster(socialGroup.GUID, cluster.GUID, characterAsset.GUID);
							Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacter(characterAsset, $"<color=#aa0000>Removed from social cluster {cluster.GUID} because there is no interaction in the queue.</color>", "Update", 40, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						}
					}
				}
				UpdateCharacterInteractionsProfiler?.StopOneLevel();
			}
			if (!characterAsset.Data.WaitForNextToBeDeletedBeforeCancellableByPending)
			{
				UpdateCharacterInteractionsProfiler?.Start("Checking if should cancel interactions because of pending interactions", "Update", 50, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
				bool flag = CancelCancellableByPendingInteractions(characterAsset, characterAsset.Data.CurrentInteractionsInQueue, (ulong guid) => IsInteractionCancelledByPendingInteractions(interactionSettings, guid, characterAsset));
				if (flag)
				{
					Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacter(characterAsset, "Canceled all interactions that are cancellable by pending interactions", "Update", 53, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
				}
				characterAsset.Data.WaitForNextToBeDeletedBeforeCancellableByPending = flag;
				UpdateCharacterInteractionsProfiler?.StopOneLevel();
			}
			bool flag2 = IsDraggingAnInteractionInTheInteractionQueueUI(characterAsset.GUID);
			bool flag3 = false;
			List<AssetCharacterDataInteraction> interactions = characterAsset.Data.CurrentInteractionsInQueue;
			bool lastInterationIsRunning = false;
			bool allRunningInteractionsSupportMultitasking = true;
			bool isMainHandFullyOccupied = false;
			bool isSecondHandFullyOccupied = false;
			bool hasAtLeastOneInteractionRunningThatHasAnEnforcedPosture = false;
			ulong enforcedPostureByOtherRunningInteraction = 0uL;
			bool flag4 = false;
			UpdateCharacterInteractionsProfiler?.Start("Iterating over interactions in queue", "Update", 70, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
			for (int num = 0; num < interactions.Count; num++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = interactions[num];
				string untested;
				string notApplicable;
				string yes;
				string no;
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Pending && !flag2 && Time.timeScale > 0f && !flag4)
				{
					UpdateCharacterInteractionsProfiler?.Start("Checking if pending interaction can be started", "Update", 78, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
					InteractionUnit interactionByGUID = interactionSettings.GetInteractionByGUID(assetCharacterDataInteraction.InteractionSettingGUID);
					if (interactionByGUID == null)
					{
						UpdateCharacterInteractionsProfiler?.StopOneLevel();
						continue;
					}
					if (interactionByGUID.IsInstant)
					{
						Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "Instant interaction, starting it immediately", "Update", 87, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeStarted;
					}
					else if (flag3)
					{
						UpdateCharacterInteractionsProfiler?.Start("Checking if pending interaction is compatible with all running interactions", "Update", 92, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						MultitaskingChecks multitaskingChecks = default(MultitaskingChecks);
						bool flag5 = CheckIfPendingInteractionIsCompatibleWithAllRunningInteractions(num, ref multitaskingChecks);
						if (flag5)
						{
							Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "Pending interaction is compatible with all running interactions", "Update", 98, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
							assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeStarted;
						}
						if (ActionManager.Instance.GetActionReferencedByInteraction(assetCharacterDataInteraction.InteractionSettingGUID).EndCondition == ActionEndCondition.InstantNoQueue)
						{
							Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "Pending interaction is compatible with all running interactions because it is an InstantNoQueue action", "Update", 104, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
							assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeStarted;
						}
						UpdateCharacterInteractionsProfiler?.StopOneLevel();
						if (InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue)
						{
							untested = "<color=grey>untested</color>";
							notApplicable = "<color=grey>Not applicable</color>";
							yes = "<color=green>yes</color>";
							no = "<color=red>no</color>";
							assetCharacterDataInteraction.MultitaskingCompatibilityReport = "[COMPATIBLE FOR MULTITASKING " + (flag5 ? "<color=green>YES</color>" : "<color=red>NO</color>") + "]\r\n\t\t\t\t\t\t\t\tIsFirstPendingInteraction: " + GetStateString(multitaskingChecks.IsFirstPendingInteraction) + "\r\n\t\t\t\t\t\t\t\tAllRunningInteractionsSupportMultitasking: " + GetStateString(multitaskingChecks.AllRunningInteractionsSupportMultitasking) + "\r\n\t\t\t\t\t\t\t\tThisInteractionSupportMultitasking: " + GetStateString(multitaskingChecks.ThisInteractionSupportMultitasking) + "\r\n\t\t\t\t\t\t\t\tMainHandOccupationIsCompatible: " + GetStateString(multitaskingChecks.MainHandOccupationIsCompatible) + "\r\n\t\t\t\t\t\t\t\tSecondHandOccupationIsCompatible: " + GetStateString(multitaskingChecks.SecondHandOccupationIsCompatible) + "\r\n\t\t\t\t\t\t\t\tOnlyOneInteractionHasAnEnforcedPosture: " + GetStateString(multitaskingChecks.OnlyOneInteractionHasAnEnforcedPosture) + "\r\n\t\t\t\t\t\t\t\tThisInteractionIsCompatibleWithTheEnforcedPostureOfAnotherRunningInteraction: " + GetStateString(multitaskingChecks.ThisInteractionIsCompatibleWithTheEnforcedPostureOfAnotherRunningInteraction) + "\r\n\t\t\t\t\t\t\t\tThisInteractionEnforcesAPoseAndAllOtherRunningInteractionsAreCompatibleWithIt: " + GetStateString(multitaskingChecks.ThisInteractionEnforcesAPoseAndAllOtherRunningInteractionsAreCompatibleWithIt);
							if (flag5)
							{
								assetCharacterDataInteraction.MultitaskingCompatibilityReport += "\n\nTested against these running actions: \n";
								for (int num2 = 0; num2 < num; num2++)
								{
									AssetCharacterDataInteraction assetCharacterDataInteraction2 = interactions[num2];
									ActionUnit actionReferencedByInteraction = ActionManager.Instance.GetActionReferencedByInteraction(assetCharacterDataInteraction2.InteractionSettingGUID);
									assetCharacterDataInteraction.MultitaskingCompatibilityReport += string.Format("Action {0}: {1} \n", num2, (actionReferencedByInteraction == null) ? "Null" : actionReferencedByInteraction.DisplayName);
								}
							}
						}
					}
					else
					{
						Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "started because there are no other running interactions before.", "Update", 158, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeStarted;
						if (InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue)
						{
							assetCharacterDataInteraction.MultitaskingCompatibilityReport = "[COMPATIBLE FOR MULTITASKING <color=green>YES</color>]\nThe interaction was marked as running because there were no other running interactions.";
						}
					}
					UpdateCharacterInteractionsProfiler?.StopOneLevel();
				}
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.ToBeCanceled || assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Cancelling)
				{
					flag4 = true;
				}
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running || assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.ToBeStarted)
				{
					flag3 = true;
					ActionUnit actionReferencedByInteraction2 = ActionManager.Instance.GetActionReferencedByInteraction(assetCharacterDataInteraction.InteractionSettingGUID);
					if (actionReferencedByInteraction2 != null)
					{
						if (actionReferencedByInteraction2.SupportsMultitasking)
						{
							if (actionReferencedByInteraction2.MainHandFullyOccupied)
							{
								isMainHandFullyOccupied = true;
							}
							if (actionReferencedByInteraction2.SecondHandFullyOccupied)
							{
								isSecondHandFullyOccupied = true;
							}
							if (actionReferencedByInteraction2.EnforcedPosture != 0)
							{
								hasAtLeastOneInteractionRunningThatHasAnEnforcedPosture = true;
								enforcedPostureByOtherRunningInteraction = actionReferencedByInteraction2.EnforcedPosture;
							}
						}
						else
						{
							allRunningInteractionsSupportMultitasking = false;
						}
					}
					InteractionUnit interactionByGUID2 = interactionSettings.GetInteractionByGUID(assetCharacterDataInteraction.InteractionSettingGUID);
					LogStringBuilder logStringBuilder = new LogStringBuilder();
					UpdateCharacterInteractionsProfiler?.Start("Checking if running interaction is still valid", "Update", 203, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
					CanCharacterDoInteractionState state = ((assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.ToBeStarted) ? CanCharacterDoInteractionState.StartingInteraction : CanCharacterDoInteractionState.RunningInteraction);
					if ((assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.Running || Settings.Get<Interactions>().EnableFeatureCheckRequirementsOnRunningInteraction) && (assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.ToBeStarted || Settings.Get<Interactions>().EnableFeatureCheckRequirementsOnStartInteraction) && !InteractionManager.Instance.CanCharacterDoInteraction(interactionByGUID2, assetCharacterDataInteraction.InteractionRequirementsCheckData, state, logStringBuilder))
					{
						Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "<color=#aa0000>Interaction is no longer valid, marking it to be canceled.</color> (Reason : " + logStringBuilder.ToString() + ")", "Update", 211, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeCanceled;
						assetCharacterDataInteraction.AddHangoutOnDelete = false;
					}
					UpdateCharacterInteractionsProfiler?.StopOneLevel();
				}
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.ToBeCanceled)
				{
					if (assetCharacterDataInteraction.CurrentActionList == null || assetCharacterDataInteraction.CurrentActionList.Count == 0)
					{
						Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "<color=#aa0000>No actions to cancel, marking interaction to be deleted.</color>", "Update", 222, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeDeleted;
					}
					else
					{
						flag3 = true;
						Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "<color=red>Setting interaction to be canceled for UpdateCharacterActions to cancel it.</color>", "Update", 228, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.Cancelling;
						flag4 = true;
					}
				}
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.ToBeDeleted)
				{
					UpdateCharacterInteractionsProfiler?.Start("Deleting interaction", "Update", 236, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
					characterAsset.Data.WaitForNextToBeDeletedBeforeCancellableByPending = false;
					Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, $"Deleting interaction (at index {num}) because it was marked to be deleted.", "Update", 238, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
					if (!assetCharacterDataInteraction.IsFromAnyAutonomy && assetCharacterDataInteraction.AddHangoutOnDelete)
					{
						AddSocialHangoutIfNeeded(characterAsset, assetCharacterDataInteraction);
					}
					interactions.RemoveAt(num);
					num--;
					characterAsset.IsSaveDirty = true;
					if (characterAsset.Data.CarriedItemInstanceID >= 0)
					{
						ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(characterAsset.Data.CarriedItemInstanceID);
						characterAsset.Data.CarriedItemInstanceID = -1;
						if (itemByInstanceID != null)
						{
							ItemManager.Instance.RemoveAnimationItem(characterAsset.GUID, itemByInstanceID.InstanceID);
							ItemManager.Instance.DestroyItem(itemByInstanceID);
							Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction, "Dropping carried item " + itemByInstanceID.name + " because interaction is being deleted.", "Update", 254, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
						}
					}
					if (assetCharacterDataInteraction.ChildInteractionGUID != 0)
					{
						for (int num3 = 0; num3 < interactions.Count; num3++)
						{
							AssetCharacterDataInteraction assetCharacterDataInteraction3 = interactions[num3];
							if (assetCharacterDataInteraction3.GUID == assetCharacterDataInteraction.ChildInteractionGUID)
							{
								assetCharacterDataInteraction3.State = AssetCharacterDataInteractionState.ToBeDeleted;
								Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, assetCharacterDataInteraction3, "Marking child interaction to be deleted because parent interaction is being deleted.", "Update", 266, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
								break;
							}
						}
					}
					if (assetCharacterDataInteraction.SocialGroupGUID != 0)
					{
						SocialGroupManager.Instance.RemoveCharacterFromSocialCluster(assetCharacterDataInteraction.SocialGroupGUID, assetCharacterDataInteraction.SocialGroupClusterGUID, characterAsset.GUID, fromPlayerInput: false);
					}
					foreach (ulong audioToStopIfInteractionEnd in assetCharacterDataInteraction.AudioToStopIfInteractionEnds)
					{
						audioToStopIfInteractionEnd.Stop(characterAsset.GUID);
					}
					assetCharacterDataInteraction.AudioToStopIfInteractionEnds.Clear();
					UpdateCharacterInteractionsProfiler?.StopOneLevel();
				}
				lastInterationIsRunning = flag3;
				string GetStateString(MultitaskingChecksState multitaskingChecksState)
				{
					return multitaskingChecksState switch
					{
						MultitaskingChecksState.Untested => untested, 
						MultitaskingChecksState.NotApplicable => notApplicable, 
						MultitaskingChecksState.Success => yes, 
						MultitaskingChecksState.Fail => no, 
						_ => "", 
					};
				}
			}
			UpdateCharacterInteractionsProfiler?.StopOneLevel();
			bool CheckIfPendingInteractionIsCompatibleWithAllRunningInteractions(int pendingInteractionIndex, ref MultitaskingChecks reference)
			{
				if (!lastInterationIsRunning)
				{
					reference.IsFirstPendingInteraction = MultitaskingChecksState.Fail;
					return false;
				}
				reference.IsFirstPendingInteraction = MultitaskingChecksState.Success;
				if (!allRunningInteractionsSupportMultitasking)
				{
					reference.AllRunningInteractionsSupportMultitasking = MultitaskingChecksState.Fail;
					return false;
				}
				reference.AllRunningInteractionsSupportMultitasking = MultitaskingChecksState.Success;
				AssetCharacterDataInteraction assetCharacterDataInteraction4 = interactions[pendingInteractionIndex];
				ActionUnit actionReferencedByInteraction3 = ActionManager.Instance.GetActionReferencedByInteraction(assetCharacterDataInteraction4.InteractionSettingGUID);
				if (!actionReferencedByInteraction3.SupportsMultitasking)
				{
					reference.ThisInteractionSupportMultitasking = MultitaskingChecksState.Fail;
					return false;
				}
				reference.ThisInteractionSupportMultitasking = MultitaskingChecksState.Success;
				if (actionReferencedByInteraction3.MainHandFullyOccupied && isMainHandFullyOccupied)
				{
					reference.MainHandOccupationIsCompatible = MultitaskingChecksState.Fail;
					return false;
				}
				reference.MainHandOccupationIsCompatible = MultitaskingChecksState.Success;
				if (actionReferencedByInteraction3.SecondHandFullyOccupied && isSecondHandFullyOccupied)
				{
					reference.SecondHandOccupationIsCompatible = MultitaskingChecksState.Fail;
					return false;
				}
				reference.SecondHandOccupationIsCompatible = MultitaskingChecksState.Success;
				if (actionReferencedByInteraction3.EnforcedPosture != 0 && hasAtLeastOneInteractionRunningThatHasAnEnforcedPosture)
				{
					reference.OnlyOneInteractionHasAnEnforcedPosture = MultitaskingChecksState.Fail;
					return false;
				}
				reference.OnlyOneInteractionHasAnEnforcedPosture = MultitaskingChecksState.Success;
				if (hasAtLeastOneInteractionRunningThatHasAnEnforcedPosture)
				{
					if (!IsPostureInAllowedPostureGroupForMultitasking(actionSettings, actionReferencedByInteraction3, enforcedPostureByOtherRunningInteraction))
					{
						reference.ThisInteractionIsCompatibleWithTheEnforcedPostureOfAnotherRunningInteraction = MultitaskingChecksState.Fail;
						return false;
					}
					reference.ThisInteractionIsCompatibleWithTheEnforcedPostureOfAnotherRunningInteraction = MultitaskingChecksState.Success;
				}
				else
				{
					reference.ThisInteractionIsCompatibleWithTheEnforcedPostureOfAnotherRunningInteraction = MultitaskingChecksState.NotApplicable;
				}
				if (actionReferencedByInteraction3.EnforcedPosture != 0)
				{
					foreach (AssetCharacterDataInteraction item in interactions)
					{
						if (!IsPostureInAllowedPostureGroupForMultitasking(actionSettings, ActionManager.Instance.GetActionReferencedByInteraction(item.InteractionSettingGUID), actionReferencedByInteraction3.EnforcedPosture))
						{
							reference.ThisInteractionEnforcesAPoseAndAllOtherRunningInteractionsAreCompatibleWithIt = MultitaskingChecksState.Fail;
							return false;
						}
					}
					reference.ThisInteractionEnforcesAPoseAndAllOtherRunningInteractionsAreCompatibleWithIt = MultitaskingChecksState.Success;
				}
				else
				{
					reference.ThisInteractionEnforcesAPoseAndAllOtherRunningInteractionsAreCompatibleWithIt = MultitaskingChecksState.NotApplicable;
				}
				return true;
			}
		}
		UpdateCharacterInteractionsProfiler?.StopOneLevel();
		if (UpdateCharacterInteractionsProfiler != null && UpdateCharacterInteractionsProfiler.GetTotalMilliseconds() > 1f)
		{
			UpdateCharacterInteractionsProfiler?.PrintAll();
		}
	}

	private bool IsInteractionCancelledByPendingInteractions(Interactions interactionSettings, ulong interactionGUID, AssetCharacter characterAsset)
	{
		InteractionUnit interactionByGUID = interactionSettings.GetInteractionByGUID(interactionGUID);
		if (interactionByGUID.PendingInteractionsThatCanCancel == null || interactionByGUID.PendingInteractionsThatCanCancel.Length == 0)
		{
			return interactionByGUID.CancelledByPendingInteractions;
		}
		UlongAndGuid[] pendingInteractionsThatCanCancel = interactionByGUID.PendingInteractionsThatCanCancel;
		foreach (UlongAndGuid ulongAndGuid in pendingInteractionsThatCanCancel)
		{
			foreach (AssetCharacterDataInteraction item in characterAsset.Data.CurrentInteractionsInQueue)
			{
				if (item.InteractionSettingGUID == ulongAndGuid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CancelCancellableByPendingInteractions(AssetCharacter characterAsset, List<AssetCharacterDataInteraction> interactionsQueue, Func<ulong, bool> isInteractionCancelledByPendingInteractions)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		UpdateCharacterInteractionsProfiler?.Start("Looking for Indexes", "CancelCancellableByPendingInteractions", 424, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
		for (int i = 0; i < interactionsQueue.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = interactionsQueue[i];
			if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running)
			{
				num = i;
				if (num2 == -1)
				{
					num2 = i;
				}
			}
			else if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Pending && !assetCharacterDataInteraction.HasStarted && num3 == -1)
			{
				num3 = i;
			}
		}
		UpdateCharacterInteractionsProfiler?.StopOneLevel();
		if (num == -1 || num3 == -1)
		{
			UpdateCharacterInteractionsProfiler?.StopOneLevel();
			return false;
		}
		UpdateCharacterInteractionsProfiler?.Start("Checking all Running interactions", "CancelCancellableByPendingInteractions", 450, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
		for (int j = num2; j <= num; j++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction2 = interactionsQueue[j];
			if (!isInteractionCancelledByPendingInteractions(assetCharacterDataInteraction2.InteractionSettingGUID))
			{
				UpdateCharacterInteractionsProfiler?.StopOneLevel();
				return false;
			}
		}
		UpdateCharacterInteractionsProfiler?.StopOneLevel();
		if (num2 > num3)
		{
			return false;
		}
		for (int k = num2; k <= num; k++)
		{
			Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, interactionsQueue[k], "<color=#aa0000>Marking interaction to be canceled by pending interactions.</color>", "CancelCancellableByPendingInteractions", 474, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
			interactionsQueue[k].State = AssetCharacterDataInteractionState.ToBeCanceled;
		}
		return true;
	}

	public static bool IsInterationRunning(AssetCharacterDataInteraction interaction)
	{
		if (interaction.State != AssetCharacterDataInteractionState.Running && interaction.State != AssetCharacterDataInteractionState.ToBeStarted)
		{
			return interaction.State == AssetCharacterDataInteractionState.Cancelling;
		}
		return true;
	}

	private bool IsPostureInAllowedPostureGroupForMultitasking(Actions actionSettings, ActionUnit action, ulong enforcedPosture)
	{
		if (action == null)
		{
			return false;
		}
		if (action.AllowedPostureForMultitasking == 0L)
		{
			return true;
		}
		PostureGroupForMultitaskingValidation postureGroupForMultitaskingValidation = null;
		PostureGroupForMultitaskingValidation[] postureGroupsForMultitaskingValidation = actionSettings.PostureGroupsForMultitaskingValidation;
		foreach (PostureGroupForMultitaskingValidation postureGroupForMultitaskingValidation2 in postureGroupsForMultitaskingValidation)
		{
			if (postureGroupForMultitaskingValidation2.GUID == action.AllowedPostureForMultitasking)
			{
				postureGroupForMultitaskingValidation = postureGroupForMultitaskingValidation2;
			}
		}
		if (postureGroupForMultitaskingValidation != null)
		{
			bool flag = false;
			UlongAndGuid[] postures = postureGroupForMultitaskingValidation.Postures;
			for (int i = 0; i < postures.Length; i++)
			{
				if (postures[i] == enforcedPosture)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsDraggingAnInteractionInTheInteractionQueueUI(ulong characterGUID)
	{
		foreach (Player player in PlayerManager.Instance.Players)
		{
			if (player.GetSelectedCharacterGUID() == characterGUID)
			{
				UIInteractionQueue orNull = UI.GetOrNull<UIInteractionQueue>(player.PlayerIndex);
				if (orNull != null && orNull.InDrag)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void AddSocialHangoutIfNeeded(AssetCharacter characterAsset, AssetCharacterDataInteraction lastInteraction)
	{
		if (characterAsset.Data.CurrentInteractionsInQueue.Any((AssetCharacterDataInteraction x) => x.State != AssetCharacterDataInteractionState.ToBeDeleted) || lastInteraction.IsCancelling)
		{
			return;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(lastInteraction.SocialGroupGUID);
		if (socialGroupByGUID == null || socialGroupByGUID.CharactersInGroup.Count == 1)
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		Vector3 zero = Vector3.zero;
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			list.Add(character.GUID);
			zero += character.Data.Position;
		}
		if (list.Count <= 0)
		{
			return;
		}
		Interactions interactions = Settings.Get<Interactions>();
		InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(lastInteraction.InteractionSettingGUID);
		ulong num = 0uL;
		if (interactionByGUID.OverrideHangoutInteraction && (!interactionByGUID.OnlyOverrideWithTwoCharactersInGroup || list.Count <= 2))
		{
			if (interactionByGUID.HangoutInteraction == 0L)
			{
				return;
			}
			num = interactionByGUID.HangoutInteraction;
		}
		else
		{
			num = interactions.DefaultHangoutInteraction;
		}
		Vector3 worldPosition = zero / list.Count;
		InteractionManager.NewInteractionValues newInteractionValues = new InteractionManager.NewInteractionValues
		{
			CurrentInteractionGUID = AssetManager.GetNewGUID(),
			Characters = list,
			InteractionSettingGUID = num,
			Target = new InteractionTarget
			{
				WorldPosition = worldPosition,
				ItemInstanceID = -1
			}
		};
		Logger<UpdateCharacterInteractions>.GetLogger()?.LogCharacterInteraction(characterAsset, lastInteraction, $"End of last interaction in Social Group, adding HangoutInteraction {num}", "AddSocialHangoutIfNeeded", 583, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterInteractions.cs");
		InteractionManager.Instance.AddToInteractionQueueOfCharactersAndCascadeToSocialGroup(list, newInteractionValues);
	}
}
