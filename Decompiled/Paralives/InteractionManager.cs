using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public sealed class InteractionManager
{
	[Serializable]
	public struct NewInteractionValues
	{
		public ulong CurrentInteractionGUID;

		public ulong InteractionSettingGUID;

		public InteractionTarget Target;

		public List<ulong> Characters;

		public Option<float> EndRotation;

		public ulong ItemSkinGUID;

		public bool IsIdleAutonomous;

		public bool IsForcedAutonomous;

		public ulong LotGUID;

		public override string ToString()
		{
			float value;
			return $"CurrentInteractionGUID: {CurrentInteractionGUID}\n" + $"InteractionSettingGUID: {InteractionSettingGUID}\n" + $"Target: {Target}\n" + "Characters: " + string.Join(", ", Characters) + "\nEndRotation: " + (EndRotation.IsSome(out value) ? value.ToString() : "None") + "\n" + $"ItemSkinGUID: {ItemSkinGUID}\n" + $"IsIdleAutonomous: {IsIdleAutonomous}\n" + $"IsForcedAutonomous: {IsForcedAutonomous}\n" + $"LotGUID: {LotGUID}\n";
		}
	}

	private static readonly Lazy<InteractionManager> lazy = new Lazy<InteractionManager>(() => new InteractionManager());

	private bool _cachedShowMultitaskingDebugToolTipInInteractionQueue;

	private bool _cachedShowMultitaskingDebugToolTipInInteractionQueueIsSet;

	private const string _cachedShowMultitaskingDebugToolTipInInteractionQueuePlayerPrefsKey = "ShowMultitaskingDebugToolTipInInteractionQueue";

	public static InteractionManager Instance => lazy.Value;

	public bool ShowMultitaskingDebugToolTipInInteractionQueue
	{
		get
		{
			if (!_cachedShowMultitaskingDebugToolTipInInteractionQueueIsSet)
			{
				_cachedShowMultitaskingDebugToolTipInInteractionQueueIsSet = true;
				_cachedShowMultitaskingDebugToolTipInInteractionQueue = PlayerPrefs.GetInt("ShowMultitaskingDebugToolTipInInteractionQueue") == 1;
			}
			return _cachedShowMultitaskingDebugToolTipInInteractionQueue;
		}
		set
		{
			_cachedShowMultitaskingDebugToolTipInInteractionQueue = value;
			PlayerPrefs.SetInt("ShowMultitaskingDebugToolTipInInteractionQueue", _cachedShowMultitaskingDebugToolTipInInteractionQueue ? 1 : 0);
		}
	}

	private InteractionManager()
	{
	}

	public ulong GetPinnedInteraction(ulong rootInteractionGroupGUID)
	{
		string key = rootInteractionGroupGUID.ToString();
		if (PlayerPrefs.HasKey(key))
		{
			return ulong.Parse(PlayerPrefs.GetString(key));
		}
		return 0uL;
	}

	public void SetPinnedInteraction(ulong rootInteractionGroupGUID, ulong targetInteractionGUID, bool isPinned)
	{
		string key = rootInteractionGroupGUID.ToString();
		if (isPinned)
		{
			PlayerPrefs.SetString(key, targetInteractionGUID.ToString());
		}
		else
		{
			PlayerPrefs.DeleteKey(key);
		}
	}

	public void InjectInteraction(AssetCharacter character, InteractionToInject interactionToInject, AssetCharacter targetOtherCharacter = null, bool isIdleAutonomous = false, bool isForcedAutonomous = false, ulong skinGUID = 0uL, ulong lotGUID = 0uL)
	{
		_ = ZoneManager.Instance;
		Interactions interactions = Settings.Get<Interactions>();
		InteractionUnit interactionInSettings = interactions.GetInteractionByGUID(interactionToInject.InjectedInteraction);
		if (interactionInSettings == null)
		{
			Debug.LogError($"Interaction {interactionToInject} not found in settings");
			return;
		}
		Logger<InteractionManager>.GetLogger()?.LogCharacter(character, $"Injecting interaction {interactionInSettings.DisplayName} with skinGUID {skinGUID} to character", "InjectInteraction", 72, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(interactionInSettings.ActionGUID);
		if (interactionToInject.TargetOtherCharacter != TargetOtherCharacterOfInjectedInteraction.None && targetOtherCharacter == null)
		{
			Debug.Log("trying to check closest character in interaction manager?");
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get possible characters for interaction to inject", "InjectInteraction", 79, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			AutonomyManager.Instance.GetPossibleCharactersForInteractionToInject(character, interactionToInject, CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false));
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		}
		Vector3 vector = Vector3.zero;
		if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.None)
		{
			vector = character.Data.Position;
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.OwnedLot)
		{
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get position for OwnedLot target position of injected interaction", "InjectInteraction", 92, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(character);
			if (ownedLotsOfCharacterHousehold != null && ownedLotsOfCharacterHousehold.Count > 0)
			{
				ulong lotGUID2 = ownedLotsOfCharacterHousehold[0];
				vector = AutonomyManager.Instance.GetPointToPathfindToForLot(character, lotGUID2, targetLotFrontSegment: false);
			}
			else
			{
				vector = character.Data.Position;
			}
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.OtherCharacter && targetOtherCharacter != null)
		{
			vector = targetOtherCharacter.Data.Position;
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.CurrentLot)
		{
			ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false);
			ZoneSegment lotNearestSegmentAt = HouseholdManager.Instance.GetLotNearestSegmentAt(lotForCharacter, character.Data.Position);
			if (lotNearestSegmentAt != null)
			{
				vector = lotNearestSegmentAt.Segment.GetCenter();
			}
			else
			{
				vector = character.Data.Position;
				Logger<InteractionManager>.GetLogger()?.LogCharacter(character, $"Asked to go to current lot {lotForCharacter}, but no segment was found", "InjectInteraction", 120, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			}
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.AwayFromFire)
		{
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get position for AwayFromFire target position of injected interaction", "InjectInteraction", 125, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			ulong lotForCharacter2 = CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false);
			vector = AutonomyManager.Instance.GetPointToPathfindToForLot(character, lotForCharacter2, targetLotFrontSegment: true);
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.OccupationToGoTo)
		{
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get position for OccupationToGoTo target position of injected interaction", "InjectInteraction", 133, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, character.Data.OccupationIndexToGoTo);
			if (occupationByIndex != null)
			{
				AssetLot lotOfOccupation = OccupationsManager.Instance.GetLotOfOccupation(occupationByIndex);
				if (lotOfOccupation != null)
				{
					vector = AutonomyManager.Instance.GetPointToPathfindToForLot(character, lotOfOccupation.GUID, targetLotFrontSegment: false);
					Logger<InteractionManager>.GetLogger()?.LogCharacter(character, $"Going to occupation {occupationByIndex.DisplayName}, at position: {vector}", "InjectInteraction", 142, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				}
				else
				{
					vector = character.Data.Position;
					Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Going to occupation " + occupationByIndex.DisplayName + ", but no company lot found, staying at current position.", "InjectInteraction", 148, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				}
			}
			else
			{
				vector = character.Data.Position;
				Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "No occupation found for character", "InjectInteraction", 154, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			}
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.LotOfInteraction && lotGUID != 0L)
		{
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get position for LotOfInteraction target position of injected interaction", "InjectInteraction", 160, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotGUID);
			vector = AutonomyManager.Instance.GetPointToPathfindToForLot(character, lotByGUID.GUID, targetLotFrontSegment: false);
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			Logger<InteractionManager>.GetLogger()?.LogCharacter(character, $"Going to lot of interaction, at position: {vector}", "InjectInteraction", 164, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		}
		else if (interactionToInject.TargetPosition == TargetPositionOfInjectedInteraction.RandomPositionInLot)
		{
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get position for RandomPositionInLot target position of injected interaction", "InjectInteraction", 168, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			ulong lotForCharacter3 = CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false);
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotForCharacter3);
			if (lotPerimeterZoneObjectByGUID != null)
			{
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("FindRandomPositionInLot", "InjectInteraction", 173, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				(PathfindingManager.FindRandomPositionInLotResult, Vector3) tuple = PathfindingManager.Instance.FindRandomPositionInLot(character, LotManager.Instance.GetLotByGUID(lotForCharacter3), PathfindingManager.FindRandomPositionValidPositions.All);
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
				if (tuple.Item1 == PathfindingManager.FindRandomPositionInLotResult.Success)
				{
					vector = tuple.Item2;
				}
				else
				{
					Vector3 position = lotPerimeterZoneObjectByGUID.RandomPositionInZone();
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("GetClosestPositionOnNavMesh for random position in lot", "InjectInteraction", 184, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
					(Vector3, bool) closestPositionOnNavMesh = PathfindingManager.Instance.GetClosestPositionOnNavMesh(position);
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					if (closestPositionOnNavMesh.Item2)
					{
						(vector, _) = closestPositionOnNavMesh;
					}
					else
					{
						Logger<InteractionManager>.GetLogger()?.LogCharacter(character, $"Asked to go to a random position in their lot {lotForCharacter3}, but closest position is not found", "InjectInteraction", 193, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
						vector = character.Data.Position;
					}
				}
			}
			else
			{
				Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Asked to go to a random position in their lot, but not in any lot", "InjectInteraction", 200, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				vector = character.Data.Position;
			}
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		}
		if (Vector3.Distance(vector, Vector3.zero) < 0.01f)
		{
			Debug.LogError($"Clicked position for injected interaction {interactionInSettings.DisplayName} is Vector3.zero for character {character.Data.FullName}. target was {interactionToInject.TargetPosition}.");
		}
		List<ulong> characters = ((targetOtherCharacter == null) ? new List<ulong> { character.GUID } : new List<ulong> { character.GUID, targetOtherCharacter.GUID });
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Check item finder rules for interaction to inject", "InjectInteraction", 212, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		ItemFinderRuleManager.ItemFinderFunctionParam itemFinderFunctionParam = ItemFinderRuleManager.ItemFinderFunctionParam.None;
		if (isForcedAutonomous || isIdleAutonomous)
		{
			itemFinderFunctionParam = ItemFinderRuleManager.ItemFinderFunctionParam.ReturnOnFirstItemSlotFound | ItemFinderRuleManager.ItemFinderFunctionParam.ShuffleItems;
		}
		var (navigateToFirstActionWithItemFinderResult, itemIDAndSlot) = ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionPlease(actionByGUID, character, skinGUID, itemFinderFunctionParam);
		if (navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found && navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.ActionRequiresNoItemFinder)
		{
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			return;
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		NewInteractionValues newInteractionValues = new NewInteractionValues
		{
			Characters = characters,
			CurrentInteractionGUID = AssetManager.GetNewGUID(),
			InteractionSettingGUID = interactionToInject.InjectedInteraction,
			Target = new InteractionTarget
			{
				WorldPosition = vector,
				CharacterGUID = ((interactionToInject.InjectOtherCharacterAsTargetCharacter && targetOtherCharacter != null) ? targetOtherCharacter.GUID : 0),
				ItemInstanceID = itemIDAndSlot.ItemInstanceID,
				ItemSlotsGUID = (interactionToInject.InjectItemSlotAsTargetItem ? itemIDAndSlot.ItemSlotGUID : null)
			},
			IsIdleAutonomous = isIdleAutonomous,
			IsForcedAutonomous = isForcedAutonomous,
			ItemSkinGUID = skinGUID,
			LotGUID = lotGUID
		};
		bool flag = true;
		Action action = null;
		if (character.Data.CarryingCharacterGUID != 0 && flag)
		{
			AssetCharacter carryingCharacter = AssetManager.Instance.GetCharacter(character.Data.CarryingCharacterGUID);
			CharacterCarrying characterCarrying = Settings.Get<CharacterCarrying>();
			List<ulong> charactersToInjectDrop = new List<ulong> { character.GUID, carryingCharacter.GUID };
			NewInteractionValues dropInteractionValues = new NewInteractionValues
			{
				CurrentInteractionGUID = AssetManager.GetNewGUID(),
				InteractionSettingGUID = characterCarrying.DropCharacterInteraction,
				Characters = charactersToInjectDrop,
				Target = new InteractionTarget
				{
					WorldPosition = character.Data.Position
				},
				IsIdleAutonomous = isIdleAutonomous,
				IsForcedAutonomous = isForcedAutonomous
			};
			action = delegate
			{
				Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Dropping carried character " + carryingCharacter.Data.FullName + " before injecting interaction " + interactionInSettings.DisplayName, "InjectInteraction", 268, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				AddToInteractionQueueOfCharacters(charactersToInjectDrop, dropInteractionValues);
			};
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Inject interaction to character", "InjectInteraction", 274, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		switch (interactionToInject.Priority)
		{
		case InjectionPriority.CancelAllActions:
			foreach (AssetCharacterDataInteraction item2 in character.Data.CurrentInteractionsInQueue)
			{
				string text = Settings.Get<Interactions>().GetInteractionByGUID(item2.InteractionSettingGUID)?.DisplayName ?? "Unknown Interaction";
				Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Canceling interaction " + text + " to inject interaction " + interactionInSettings.DisplayName, "InjectInteraction", 281, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				item2.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
			action?.Invoke();
			AddToInteractionQueueOfCharacters(characters, newInteractionValues);
			break;
		case InjectionPriority.CancelCurrentAction:
			if (character.Data.CurrentInteractionsInQueue.Count > 0)
			{
				foreach (AssetCharacterDataInteraction item3 in GetRunningInteractionsToCancel(character).interactionsToCancel)
				{
					Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Canceling interaction " + (Settings.Get<Interactions>().GetInteractionByGUID(item3.InteractionSettingGUID)?.DisplayName ?? item3.InteractionSettingGUID.ToString()) + " to inject interaction " + interactionInSettings.DisplayName + " because the injection priority is CancelCurrentAction", "InjectInteraction", 295, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
					item3.State = AssetCharacterDataInteractionState.ToBeCanceled;
				}
			}
			action?.Invoke();
			AddToInteractionQueueOfCharacters(characters, newInteractionValues);
			break;
		case InjectionPriority.AtTheEndOfInteractionQueue:
			action?.Invoke();
			AddToInteractionQueueOfCharacters(characters, newInteractionValues);
			break;
		case InjectionPriority.AfterCurrentAction:
			if (character.Data.CurrentInteractionsInQueue.Count > 0)
			{
				List<AssetCharacterDataInteraction> item = GetRunningInteractionsToCancel(character).interactionsToCancel;
				action?.Invoke();
				AddToInteractionQueueOfCharacters(characters, newInteractionValues, item.Count);
			}
			else
			{
				action?.Invoke();
				AddToInteractionQueueOfCharacters(characters, newInteractionValues);
			}
			break;
		case InjectionPriority.AfterCurrentActionOrCancelCurrentActionIfCancellable:
			if (character.Data.CurrentInteractionsInQueue.Count > 0)
			{
				var (flag2, list) = GetRunningInteractionsToCancel(character);
				if (flag2)
				{
					foreach (AssetCharacterDataInteraction item4 in list)
					{
						Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Canceling interaction " + (Settings.Get<Interactions>().GetInteractionByGUID(item4.InteractionSettingGUID)?.DisplayName ?? item4.InteractionSettingGUID.ToString()) + " to inject interaction " + interactionInSettings.DisplayName + " because it is cancellable and the injection priority is AfterCurrentActionOrCancelCurrentActionIfCancellable", "InjectInteraction", 334, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
						item4.State = AssetCharacterDataInteractionState.ToBeCanceled;
					}
				}
				action?.Invoke();
				AddToInteractionQueueOfCharacters(characters, newInteractionValues);
			}
			else
			{
				action?.Invoke();
				AddToInteractionQueueOfCharacters(characters, newInteractionValues);
			}
			break;
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
	}

	private (bool isAtLeastOneCancellable, List<AssetCharacterDataInteraction> interactionsToCancel) GetRunningInteractionsToCancel(AssetCharacter character)
	{
		Interactions interactions = Settings.Get<Interactions>();
		bool item = false;
		List<AssetCharacterDataInteraction> list = new List<AssetCharacterDataInteraction>();
		for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
		{
			if (character.Data.CurrentInteractionsInQueue[i].State == AssetCharacterDataInteractionState.Running)
			{
				if (interactions.GetInteractionByGUID(character.Data.CurrentInteractionsInQueue[i].InteractionSettingGUID).IsCancellableByForcedAutonomy)
				{
					item = true;
				}
				list.Add(character.Data.CurrentInteractionsInQueue[i]);
			}
		}
		return (isAtLeastOneCancellable: item, interactionsToCancel: list);
	}

	public (bool isRuleValid, int instanceID) CheckItemFinderRule(AssetCharacter character, ActionUnit action, ulong skinGUID = 0uL)
	{
		if (action.Type == ActionUnitType.Single)
		{
			return CheckSubActionForItemFinderRules(action.GUID, character);
		}
		if (action.Type == ActionUnitType.Skinned)
		{
			SkinProperty property = Settings.Get<Skins>().GetSkinByGUID(skinGUID).GetProperty(action.SkinTag);
			if (property == null)
			{
				return (isRuleValid: false, instanceID: -1);
			}
			(bool, int) result = (false, -1);
			for (int i = 0; i < property.SkinnedSteps.Length; i++)
			{
				(bool, int) tuple = CheckSubActionForItemFinderRules(property.SkinnedSteps[i].ActionUnit, character);
				if (i == 0)
				{
					result = tuple;
				}
				if (!tuple.Item1)
				{
					return tuple;
				}
			}
			return result;
		}
		if (action.Type != ActionUnitType.SocialGroupActivity && action.Items != null)
		{
			int num = 0;
			(bool, int) result2 = (false, -1);
			ActionUnitBackpack[] items = action.Items;
			foreach (ActionUnitBackpack actionUnitBackpack in items)
			{
				(bool, int) tuple2 = CheckSubActionForItemFinderRules(actionUnitBackpack.ActionUnit, character);
				if (num == 0)
				{
					result2 = tuple2;
				}
				if (!tuple2.Item1)
				{
					return tuple2;
				}
				num++;
			}
			return result2;
		}
		if (action.Type == ActionUnitType.SocialGroupActivity && action.Items != null)
		{
			(bool, int) result3 = (false, -1);
			ActionUnitBackpack[] items = action.Items;
			foreach (ActionUnitBackpack actionUnitBackpack2 in items)
			{
				(bool, int) result4 = CheckSubActionForItemFinderRules(actionUnitBackpack2.ActionUnit, character);
				if (result4.Item1)
				{
					return result4;
				}
			}
			return result3;
		}
		return (isRuleValid: false, instanceID: -1);
	}

	private (bool isRuleValid, int instanceID) CheckSubActionForItemFinderRules(ulong actionGUID, AssetCharacter character)
	{
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(actionGUID);
		if (actionByGUID.ItemFinderRule == 0)
		{
			return (isRuleValid: true, instanceID: -1);
		}
		int num = ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemInstanceID(actionByGUID, character);
		if (num > -1)
		{
			return (isRuleValid: true, instanceID: num);
		}
		return (isRuleValid: false, instanceID: -1);
	}

	public InteractionRequirementsCheckData CreateInteractionRequirementsCheckData(ulong characterGUID, ulong clickedCharacterGUID, int clickedItemInstanceID, ulong clickedLotGUID)
	{
		Player player = PlayerManager.Instance.Players[0];
		ulong otherCharactersGUID = clickedCharacterGUID;
		if (characterGUID == clickedCharacterGUID || clickedCharacterGUID == 0L)
		{
			for (int i = 0; i < player.SelectedCharactersGUID.Count; i++)
			{
				if (player.SelectedCharactersGUID[i] != characterGUID)
				{
					otherCharactersGUID = player.SelectedCharactersGUID[i];
					break;
				}
			}
		}
		return new InteractionRequirementsCheckData
		{
			ItemInstanceID = clickedItemInstanceID,
			CharacterGUID = characterGUID,
			OtherCharactersGUID = otherCharactersGUID,
			LotGUID = clickedLotGUID
		};
	}

	public ulong AddToInteractionQueueOfSelectedCharactersFromPlayerInput(int playerIndex, ulong interactionGUID, InteractionTarget target, ulong lotGUID, ulong skinGUID = 0uL)
	{
		Player player = PlayerManager.Instance.Players[playerIndex];
		NewInteractionValues newInteractionValues = new NewInteractionValues
		{
			CurrentInteractionGUID = AssetManager.GetNewGUID(),
			InteractionSettingGUID = interactionGUID,
			Characters = player.SelectedCharactersGUID.ToList(),
			Target = target,
			ItemSkinGUID = skinGUID,
			LotGUID = lotGUID
		};
		AddToInteractionQueueOfCharactersAndCascadeToSocialGroup(newInteractionValues.Characters, newInteractionValues);
		return newInteractionValues.CurrentInteractionGUID;
	}

	public void AddToInteractionQueueOfCharactersAndCascadeToSocialGroup(List<ulong> characters, NewInteractionValues newInteractionValues, int index = -1, bool forceSolo = false)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(newInteractionValues.InteractionSettingGUID);
		if (interactionByGUID == null)
		{
			Debug.LogError($"Interaction {newInteractionValues.InteractionSettingGUID} not found");
			return;
		}
		if (interactionByGUID.IsInstant && interactionByGUID.InstantIsDoneByOnlyOneCharacter)
		{
			Logger<InteractionManager>.GetLogger()?.LogMsg("Adding Instant interaction " + interactionByGUID.DisplayName + " to 1 character characters", "AddToInteractionQueueOfCharactersAndCascadeToSocialGroup", 521, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			AssetCharacter character = AssetManager.Instance.GetCharacter(characters[0]);
			AddToInteractionQueueOfCharacter(character, newInteractionValues, 0uL, 0uL);
			return;
		}
		if (characters.Count == 0)
		{
			Debug.LogError("No character to add interaction " + interactionByGUID.DisplayName + " to");
			return;
		}
		if (interactionByGUID.ForceInteractionDoneSolo || forceSolo)
		{
			foreach (ulong character6 in characters)
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(character6);
				AddToInteractionQueueOfCharacter(character2, newInteractionValues, 0uL, 0uL);
			}
			return;
		}
		if (newInteractionValues.Target.CharacterGUID != 0L && !characters.Contains(newInteractionValues.Target.CharacterGUID))
		{
			characters.Add(newInteractionValues.Target.CharacterGUID);
		}
		for (int i = 0; i < characters.Count; i++)
		{
			AssetCharacter character3 = AssetManager.Instance.GetCharacter(characters[i]);
			if (character3 != null)
			{
				if (character3.Data.CarriedByCharacterGUID != 0 && !characters.Contains(character3.Data.CarriedByCharacterGUID))
				{
					Logger<InteractionManager>.GetLogger()?.LogMsg($"Character {character3.Data.FullName} is carried by another character, adding to interaction queue of carrying character {character3.Data.CarryingCharacterGUID}", "AddToInteractionQueueOfCharactersAndCascadeToSocialGroup", 556, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
					characters.AddUnique(character3.Data.CarriedByCharacterGUID);
				}
				else if (character3.Data.CarryingCharacterGUID != 0 && !characters.Contains(character3.Data.CarryingCharacterGUID))
				{
					Logger<InteractionManager>.GetLogger()?.LogMsg($"Character {character3.Data.FullName} is carrying another character, adding to interaction queue of carried character {character3.Data.CarryingCharacterGUID}", "AddToInteractionQueueOfCharactersAndCascadeToSocialGroup", 562, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
					characters.AddUnique(character3.Data.CarryingCharacterGUID);
				}
			}
		}
		bool insertInteractionToAllMemberOfGroup = Settings.Get<SocialGroups>().InsertInteractionToAllMemberOfGroup;
		(SocialGroup, SocialGroup.SocialGroupCluster) tuple = SocialGroupManager.Instance.CreateNewGroupInteraction(newInteractionValues);
		SocialGroup item = tuple.Item1;
		SocialGroup.SocialGroupCluster item2 = tuple.Item2;
		List<AssetCharacter> list = new List<AssetCharacter>();
		List<AssetCharacter> list2 = new List<AssetCharacter>();
		foreach (ulong item3 in item.CharactersInGroup)
		{
			if (!characters.Contains(item3))
			{
				if ((newInteractionValues.Target.CharacterGUID == 0L || interactionByGUID.InjectToAllEvenIfTargetted) && insertInteractionToAllMemberOfGroup)
				{
					characters.Add(item3);
				}
				else
				{
					list2.Add(AssetManager.Instance.GetCharacter(item3));
				}
			}
		}
		List<(AssetCharacter, string)> list3 = new List<(AssetCharacter, string)>();
		foreach (ulong character7 in characters)
		{
			AssetCharacter character4 = AssetManager.Instance.GetCharacter(character7);
			if (character4 == null)
			{
				continue;
			}
			InteractionRequirementsCheckData checkData = CreateInteractionRequirementsCheckData(character4.GUID, newInteractionValues.Target.CharacterGUID, newInteractionValues.Target.ItemInstanceID, newInteractionValues.LotGUID);
			LogStringBuilder logStringBuilder = new LogStringBuilder();
			if (!Settings.Get<Interactions>().EnableFeatureCheckRequirementsOnStartInteraction)
			{
				list.Add(character4);
			}
			else
			{
				if (character4.Data.CarriedByCharacterGUID != 0L)
				{
					continue;
				}
				if (CanCharacterDoInteraction(interactionByGUID, checkData, CanCharacterDoInteractionState.QueuingInteraction, logStringBuilder))
				{
					list.Add(character4);
					if (character4.Data.CarryingCharacterGUID != 0L)
					{
						list.Add(AssetManager.Instance.GetCharacter(character4.Data.CarryingCharacterGUID));
					}
					continue;
				}
				list3.Add((character4, logStringBuilder.ToString()));
				list2.Add(character4);
				if (character4.Data.CarryingCharacterGUID != 0L)
				{
					list2.Add(AssetManager.Instance.GetCharacter(character4.Data.CarryingCharacterGUID));
				}
			}
		}
		if (list2.Count == 0)
		{
			Logger<InteractionManager>.GetLogger()?.LogCharacters(characters, "Adding interaction " + interactionByGUID.DisplayName + " to all characters in group", "AddToInteractionQueueOfCharactersAndCascadeToSocialGroup", 638, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			newInteractionValues.Characters = characters;
			ulong socialGroupGUID = item?.GUID ?? 0;
			int num = 0;
			ulong socialGroupClusterGUID = item2?.GUID ?? 0;
			{
				foreach (ulong character8 in characters)
				{
					AssetCharacter character5 = AssetManager.Instance.GetCharacter(character8);
					AddToInteractionQueueOfCharacter(character5, newInteractionValues, socialGroupGUID, socialGroupClusterGUID, index, num++, skipInteractionRequirementsCheck: true);
				}
				return;
			}
		}
		foreach (AssetCharacter item4 in list2)
		{
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(item, item4.GUID);
			PlayerManager.Instance.Players[0].SelectedCharactersGUID.Remove(item4.GUID);
			Logger<InteractionManager>.GetLogger()?.LogCharacter(item4, "Removing character from social group and deselecting it because it cannot do the interaction " + interactionByGUID.DisplayName, "AddToInteractionQueueOfCharactersAndCascadeToSocialGroup", 679, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		}
		newInteractionValues.Characters = list.Select((AssetCharacter c) => c.GUID).ToList();
		Logger<InteractionManager>.GetLogger()?.LogCharacters(newInteractionValues.Characters, "Adding interaction " + interactionByGUID.DisplayName + " to characters that can do it, and not to characters that cannot do it.", "AddToInteractionQueueOfCharactersAndCascadeToSocialGroup", 684, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		ulong socialGroupGUID2 = item?.GUID ?? 0;
		int num2 = 0;
		ulong socialGroupClusterGUID2 = item2?.GUID ?? 0;
		foreach (AssetCharacter item5 in list)
		{
			AddToInteractionQueueOfCharacter(item5, newInteractionValues, socialGroupGUID2, socialGroupClusterGUID2, index, num2++);
		}
	}

	public void AddToInteractionQueueOfCharacters(List<ulong> characters, NewInteractionValues newInteractionValues, int index = -1)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(newInteractionValues.InteractionSettingGUID);
		if (interactionByGUID == null)
		{
			Debug.LogError($"Interaction {newInteractionValues.InteractionSettingGUID} not found");
			return;
		}
		if (interactionByGUID.IsInstant && interactionByGUID.InstantIsDoneByOnlyOneCharacter)
		{
			Logger<InteractionManager>.GetLogger()?.LogCharacter(characters[0], "Adding Instant interaction " + interactionByGUID.DisplayName + ".", "AddToInteractionQueueOfCharacters", 707, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			AssetCharacter character = AssetManager.Instance.GetCharacter(characters[0]);
			AddToInteractionQueueOfCharacter(character, newInteractionValues, 0uL, 0uL);
			return;
		}
		if (characters.Count == 0)
		{
			Debug.LogError("No character to add interaction " + interactionByGUID.DisplayName + " to");
			return;
		}
		if (interactionByGUID.ForceInteractionDoneSolo)
		{
			foreach (ulong character4 in characters)
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(character4);
				AddToInteractionQueueOfCharacter(character2, newInteractionValues, 0uL, 0uL);
			}
			return;
		}
		var (socialGroup, socialGroupCluster) = SocialGroupManager.Instance.CreateNewGroupInteraction(newInteractionValues);
		Logger<InteractionManager>.GetLogger()?.LogCharacters(characters, $"Adding interaction {interactionByGUID.DisplayName} with values : \n{newInteractionValues}", "AddToInteractionQueueOfCharacters", 732, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
		newInteractionValues.Characters = characters;
		ulong socialGroupGUID = socialGroup?.GUID ?? 0;
		int num = 0;
		ulong socialGroupClusterGUID = socialGroupCluster?.GUID ?? 0;
		foreach (ulong character5 in characters)
		{
			AssetCharacter character3 = AssetManager.Instance.GetCharacter(character5);
			AddToInteractionQueueOfCharacter(character3, newInteractionValues, socialGroupGUID, socialGroupClusterGUID, index, num++);
		}
	}

	public AssetCharacterDataInteraction AddToInteractionQueueOfCharacter(AssetCharacter character, NewInteractionValues newInteractionValues, ulong socialGroupGUID, ulong socialGroupClusterGUID, int index = -1, int overrideCharacterAnimationIndex = -1, bool skipInteractionRequirementsCheck = false)
	{
		List<AssetCharacterDataInteraction> list = new List<AssetCharacterDataInteraction>();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[i];
			if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running)
			{
				if (assetCharacterDataInteraction.IsFromIdleAutonomy)
				{
					flag2 = true;
				}
				list.Add(assetCharacterDataInteraction);
				continue;
			}
			flag = true;
			break;
		}
		if (!flag && flag2)
		{
			foreach (AssetCharacterDataInteraction item in list)
			{
				if (item.ParentInteractionGUID == 0L)
				{
					item.State = AssetCharacterDataInteractionState.ToBeCanceled;
					Logger<InteractionManager>.GetLogger()?.LogCharacter(character, "Canceling interaction " + (Settings.Get<Interactions>().GetInteractionByGUID(item.InteractionSettingGUID)?.DisplayName ?? item.InteractionSettingGUID.ToString()) + " because a new interaction is added and the only running interactions are from idle autonomy", "AddToInteractionQueueOfCharacter", 774, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
				}
			}
		}
		ulong num = newInteractionValues.Target.CharacterGUID;
		ulong num2 = 0uL;
		if (num == 0L && newInteractionValues.Characters.Count == 2)
		{
			num = newInteractionValues.Characters[1];
		}
		if (num != 0L)
		{
			num2 = ((newInteractionValues.Characters.Count != 2) ? ((character.GUID == num) ? 0 : num) : ((newInteractionValues.Characters[0] != character.GUID) ? newInteractionValues.Characters[0] : newInteractionValues.Characters[1]));
		}
		int characterAnimationIndex = 0;
		if (num2 != 0L && num2 != num && character.GUID == num)
		{
			characterAnimationIndex = 1;
		}
		if (overrideCharacterAnimationIndex != -1)
		{
			characterAnimationIndex = overrideCharacterAnimationIndex;
		}
		Player player = PlayerManager.Instance.Players[0];
		ulong num3 = num2;
		if (num3 == 0L && player.SelectedCharactersGUID.Count > 1)
		{
			num3 = ((player.SelectedCharactersGUID[0] != character.GUID) ? player.SelectedCharactersGUID[0] : player.SelectedCharactersGUID[1]);
		}
		InteractionRequirementsCheckData interactionRequirementsCheckData = new InteractionRequirementsCheckData
		{
			ItemInstanceID = newInteractionValues.Target.ItemInstanceID,
			CharacterGUID = character.GUID,
			OtherCharactersGUID = num3,
			LotGUID = newInteractionValues.LotGUID
		};
		AssetCharacterDataInteraction assetCharacterDataInteraction2 = new AssetCharacterDataInteraction
		{
			GUID = newInteractionValues.CurrentInteractionGUID,
			InteractionSettingGUID = newInteractionValues.InteractionSettingGUID,
			State = AssetCharacterDataInteractionState.Pending,
			CreatedFrameCount = Time.frameCount,
			Target = newInteractionValues.Target,
			InteractionRequirementsCheckData = interactionRequirementsCheckData,
			ClickedWorldPosition = newInteractionValues.Target.WorldPosition,
			LocomotionEndRotation = newInteractionValues.EndRotation,
			ItemInstanceID = newInteractionValues.Target.ItemInstanceID,
			LotGUID = newInteractionValues.LotGUID,
			CharacterAnimationIndex = characterAnimationIndex,
			OwnerCharacterGUID = newInteractionValues.Characters[0],
			TargetCharacterGUID = num2,
			SocialGroupGUID = socialGroupGUID,
			SocialGroupClusterGUID = socialGroupClusterGUID,
			SocialGroupIsSolo = (newInteractionValues.Characters.Count == 1),
			OriginalSkinGUID = newInteractionValues.ItemSkinGUID,
			IsFromIdleAutonomy = newInteractionValues.IsIdleAutonomous,
			IsFromForcedAutonomy = newInteractionValues.IsForcedAutonomous
		};
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(assetCharacterDataInteraction2.InteractionSettingGUID);
		LogStringBuilder logStringBuilder = new LogStringBuilder();
		if (!(!Settings.Get<Interactions>().EnableFeatureCheckRequirementsOnStartInteraction || skipInteractionRequirementsCheck) && !CanCharacterDoInteraction(interactionByGUID, interactionRequirementsCheckData, CanCharacterDoInteractionState.QueuingInteraction, logStringBuilder))
		{
			Logger<InteractionManager>.GetLogger()?.LogCharacter(character, $"Cannot add interaction {interactionByGUID.DisplayName} to character because requirements are not met. Details:...\n{logStringBuilder}", "AddToInteractionQueueOfCharacter", 859, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			return null;
		}
		if (index == -1)
		{
			character.Data.CurrentInteractionsInQueue.Add(assetCharacterDataInteraction2);
			if (PlayerManager.Instance.Players[0].GetSelectedCharacterGUID() == character.GUID && !assetCharacterDataInteraction2.IsFromIdleAutonomy && !assetCharacterDataInteraction2.IsFromForcedAutonomy)
			{
				Settings.Get<Audio>().LiveMode.AudioInteractionQueueAdd.Play();
			}
		}
		else
		{
			character.Data.CurrentInteractionsInQueue.Insert(index, assetCharacterDataInteraction2);
		}
		character.IsSaveDirty = true;
		return assetCharacterDataInteraction2;
	}

	public void CancelInteractionsOfSocialGroup(ulong charactersGUID, ulong socialGroupGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(charactersGUID);
		for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[i];
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(assetCharacterDataInteraction.GUID);
			if (interactionByGUID != null && !interactionByGUID.IsPlayerCancellable)
			{
				if (interactionByGUID.ErrorNotCancellable != 0L)
				{
					UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get(interactionByGUID.ErrorNotCancellable));
				}
			}
			else if (assetCharacterDataInteraction.SocialGroupGUID == socialGroupGUID)
			{
				assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeCanceled;
				Logger<InteractionManager>.GetLogger()?.LogCharacterInteraction(character, assetCharacterDataInteraction, $"<color=#aa0000>Canceling interaction of social group {socialGroupGUID}</color>", "CancelInteractionsOfSocialGroup", 901, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			}
		}
	}

	public void CancelInteractionFromQueue(List<ulong> charactersGUID, ulong currentInteractionGUID, ulong interactionSettingGUID, bool stayInCurrentInteraction, bool fromPlayerInput = true)
	{
		foreach (ulong item in charactersGUID)
		{
			CancelInteractionFromQueue(item, currentInteractionGUID, interactionSettingGUID, stayInCurrentInteraction, fromPlayerInput);
		}
	}

	public void CancelInteractionFromQueue(ulong characterGUID, ulong currentInteractionGUID, ulong interactionSettingGUID, bool stayInCurrentInteraction, bool fromPlayerInput = true)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interactionSettingGUID);
		if (interactionByGUID != null && !interactionByGUID.IsPlayerCancellable)
		{
			if (interactionByGUID.ErrorNotCancellable != 0 && fromPlayerInput)
			{
				UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get(interactionByGUID.ErrorNotCancellable));
			}
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[i];
			if (assetCharacterDataInteraction.GUID == currentInteractionGUID)
			{
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && stayInCurrentInteraction)
				{
					assetCharacterDataInteraction.SocialGroupClusterGUID = 0uL;
					continue;
				}
				assetCharacterDataInteraction.State = AssetCharacterDataInteractionState.ToBeCanceled;
				Logger<InteractionManager>.GetLogger()?.LogCharacterInteraction(character, assetCharacterDataInteraction, "<color=#aa0000>Canceling interaction from queue</color>", "CancelInteractionFromQueue", 937, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			}
		}
	}

	public void CancelInteraction(AssetCharacterDataInteraction interactionData)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interactionData.InteractionSettingGUID);
		if (interactionByGUID == null)
		{
			return;
		}
		if (!interactionByGUID.IsPlayerCancellable)
		{
			if (interactionByGUID.ErrorNotCancellable != 0L)
			{
				UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get(interactionByGUID.ErrorNotCancellable));
			}
			return;
		}
		if (interactionData.SocialGroupGUID == 0L)
		{
			Logger<InteractionManager>.GetLogger()?.LogMsg($"Trying to cancel interaction {interactionByGUID.DisplayName} of social group {interactionData.SocialGroupGUID} but interaction is not in a social group, canceling interaction for the character only", "CancelInteraction", 956, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			interactionData.State = AssetCharacterDataInteractionState.ToBeCanceled;
			return;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(interactionData.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			Logger<InteractionManager>.GetLogger()?.LogMsg($"Trying to cancel interaction {interactionByGUID.DisplayName} of social group {interactionData.SocialGroupGUID} but social group not found, canceling interaction for the character only", "CancelInteraction", 964, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs");
			interactionData.State = AssetCharacterDataInteractionState.ToBeCanceled;
			return;
		}
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[i];
				if (assetCharacterDataInteraction.GUID == interactionData.GUID)
				{
					MarkToBeCancel(assetCharacterDataInteraction);
				}
			}
		}
	}

	public static int GetInteractionIndex(List<AssetCharacterDataInteraction> queue, ulong currentInteractionGUID)
	{
		for (int i = 0; i < queue.Count; i++)
		{
			if (queue[i].GUID == currentInteractionGUID)
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsCurrentInteractionIsRunning(ulong socialGroupGUID, ulong currentInteractionGUID)
	{
		foreach (ulong item in SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID).CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			int interactionIndex = GetInteractionIndex(character.Data.CurrentInteractionsInQueue, currentInteractionGUID);
			if (interactionIndex != -1 && character.Data.CurrentInteractionsInQueue[interactionIndex].State == AssetCharacterDataInteractionState.Running)
			{
				return true;
			}
		}
		return false;
	}

	public InteractionGroup GetItemInteractionGroup(ItemObjectRoot item)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		if (itemByGUID == null)
		{
			return null;
		}
		Interactions interactions = Settings.Get<Interactions>();
		if (item.SpawnedBy != null)
		{
			ItemSpawnerGroup spawnerGroupByGUID = Settings.Get<ItemSpawnerGroups>().GetSpawnerGroupByGUID(item.SpawnedBy.ItemSpawnerGroupGUID);
			if (spawnerGroupByGUID != null && spawnerGroupByGUID.InteractionGroup != 0L)
			{
				return interactions.GetInteractionGroupByGUID(spawnerGroupByGUID.InteractionGroup);
			}
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		if (itemByGUID.OverrideInteractionGroup)
		{
			return interactions.GetInteractionGroupByGUID(itemByGUID.Interaction);
		}
		if (itemByGUID.Tag != null)
		{
			UlongAndGuid[] tag = itemByGUID.Tag;
			foreach (UlongAndGuid ulongAndGuid in tag)
			{
				BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(ulongAndGuid);
				if (tagByGUID == null)
				{
					continue;
				}
				InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(tagByGUID.InteractionGroup);
				if (interactionGroupByGUID != null)
				{
					return interactionGroupByGUID;
				}
				foreach (ulong parentTag in buildModeCatalogTags.GetParentTags(ulongAndGuid))
				{
					BuildModeCatalogTag tagByGUID2 = buildModeCatalogTags.GetTagByGUID(parentTag);
					if (tagByGUID2 != null)
					{
						InteractionGroup interactionGroupByGUID2 = interactions.GetInteractionGroupByGUID(tagByGUID2.InteractionGroup);
						if (interactionGroupByGUID2 != null)
						{
							return interactionGroupByGUID2;
						}
					}
				}
			}
		}
		return null;
	}

	public ItemObjectRoot GetItemOnTargetedItemPlacementSlot(AssetCharacterDataInteraction interaction, ulong itemPlacementSlotsTypeGUID)
	{
		if (!interaction.TargetItem.IsSome(out var value))
		{
			return null;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return null;
		}
		ulong num = 0uL;
		if (interaction != null && value.ItemSlotGUID != null && value.ItemSlotGUID.Count > 0)
		{
			num = value.ItemSlotGUID[0];
		}
		ulong targetSlot = num;
		ItemObjectPlacementSlot validPlacementSlot = itemByInstanceID.GetValidPlacementSlot(itemPlacementSlotsTypeGUID, targetSlot, false, null);
		if (validPlacementSlot == null || validPlacementSlot.ItemOnInstanceID < 0)
		{
			return null;
		}
		return ItemManager.Instance.GetItemByInstanceID(validPlacementSlot.ItemOnInstanceID);
	}

	public void MarkToBeCancel(AssetCharacterDataInteraction interaction)
	{
		AssetCharacterDataInteractionState state = interaction.State;
		if ((uint)state <= 2u)
		{
			interaction.State = AssetCharacterDataInteractionState.ToBeCanceled;
		}
	}

	public AssetCharacterDataInteraction GetFirstRunningInteractionOfCharacter(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null)
		{
			return null;
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State == AssetCharacterDataInteractionState.Running)
			{
				return item;
			}
		}
		return null;
	}

	public bool ItemHasInteractions(ItemObjectRoot item, int playerIndex)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.SelectedCharactersGUID;
		InteractionGroup itemInteractionGroup = GetItemInteractionGroup(item);
		if (itemInteractionGroup != null)
		{
			foreach (ulong item2 in selectedCharactersGUID)
			{
				if (CanShowInteractionGroupInInteractionList(itemInteractionGroup, item, playerIndex, item2, 0uL, 0uL))
				{
					return true;
				}
			}
		}
		foreach (ulong item3 in selectedCharactersGUID)
		{
			InteractionUnit[] globalInteractions = GetGlobalInteractions(item3, item, playerIndex);
			foreach (InteractionUnit interactionUnit in globalInteractions)
			{
				if (CharacterManager.Instance.AnyCharacterHasCharacterRequirement(new ulong[1] { item3 }, interactionUnit.CharacterRequirement) && GetFaillingInteractionUsabilityRule(interactionUnit, item, playerIndex, item3, 0uL, 0uL).Count == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanShowInteractionGroupInInteractionList(InteractionGroup parentGroup, ItemObjectRoot item, int playerIndex, ulong characterGUID, ulong otherCharactersGUID, ulong lotGUID)
	{
		Interactions interactions = Settings.Get<Interactions>();
		InteractionGroupItem[] childrenInteractionAndGroups = parentGroup.ChildrenInteractionAndGroups;
		foreach (InteractionGroupItem interactionGroupItem in childrenInteractionAndGroups)
		{
			if (interactionGroupItem.Type == InteractionItemType.Interaction)
			{
				InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(interactionGroupItem.Interaction);
				if (interactionByGUID == null || !CharacterManager.Instance.AnyCharacterHasCharacterRequirement(new ulong[2] { characterGUID, otherCharactersGUID }, interactionByGUID.CharacterRequirement))
				{
					continue;
				}
				List<InteractionUsabilityRule> faillingInteractionUsabilityRule = GetFaillingInteractionUsabilityRule(interactionByGUID, item, playerIndex, characterGUID, otherCharactersGUID, lotGUID);
				if (faillingInteractionUsabilityRule.Count == 0)
				{
					return true;
				}
				foreach (InteractionUsabilityRule item2 in faillingInteractionUsabilityRule)
				{
					if (item2.DisplayRule != HowToDisplayIfNotMet.Hide)
					{
						return true;
					}
				}
			}
			else
			{
				InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(interactionGroupItem.Group);
				if (interactionGroupByGUID != null && CanShowInteractionGroupInInteractionList(interactionGroupByGUID, item, playerIndex, characterGUID, otherCharactersGUID, lotGUID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public InteractionUnit[] GetGlobalInteractions(ulong characterGUID, ItemObjectRoot item, int playerIndex)
	{
		Interactions interactions = Settings.Get<Interactions>();
		List<InteractionUnit> list = new List<InteractionUnit>();
		UlongAndGuid[] globalInteractions = interactions.GlobalInteractions;
		foreach (UlongAndGuid ulongAndGuid in globalInteractions)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(ulongAndGuid);
			if (interactionByGUID != null && GetFaillingInteractionUsabilityRule(interactionByGUID, item, playerIndex, characterGUID, 0uL, 0uL).Count == 0)
			{
				list.Add(interactionByGUID);
			}
		}
		return list.ToArray();
	}

	public bool CanCharacterDoInteraction(InteractionUnit interactionUnit, InteractionRequirementsCheckData checkData, CanCharacterDoInteractionState state, LogStringBuilder logStringBuilder = null)
	{
		switch ((state == CanCharacterDoInteractionState.RunningInteraction) ? interactionUnit.RunningRequirementChecks : interactionUnit.StartingRequirementChecks)
		{
		case RequirementChecks.None:
			logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgGood($"No requirement check for this interaction unit and at state {state}", 1207, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
			return true;
		case RequirementChecks.OnlyOnInitiator:
			if (checkData.OwnerCharacterGUID != checkData.CharacterGUID)
			{
				logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgGood($"Requirement check is only on initiator and character {checkData.CharacterGUID} is not the initiator", 1213, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
				return true;
			}
			break;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(checkData.ItemInstanceID);
		if (checkData.ItemInstanceID != -1 && (itemByInstanceID == null || !itemByInstanceID.gameObject.activeInHierarchy))
		{
			logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError($"Item with instance ID {checkData.ItemInstanceID} not found", 1220, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
			return false;
		}
		if (checkData.OtherCharactersGUID != 0L)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(checkData.OtherCharactersGUID);
			if (character == null)
			{
				logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError($"Other character with GUID {checkData.OtherCharactersGUID} not found", 1229, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
				return false;
			}
			if (character.Data.IsDead)
			{
				logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError($"Other character with GUID {checkData.OtherCharactersGUID} is dead", 1234, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
				return false;
			}
			if (!character.IsVisualLoaded)
			{
				logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError($"Other character with GUID {checkData.OtherCharactersGUID} is unconscious", 1239, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
				return false;
			}
		}
		List<InteractionUsabilityRule> faillingInteractionUsabilityRule = GetFaillingInteractionUsabilityRule(interactionUnit, itemByInstanceID, 0, checkData.CharacterGUID, checkData.OtherCharactersGUID, checkData.LotGUID, returnOnFirstFailedRule: false, logStringBuilder);
		if (faillingInteractionUsabilityRule.Count > 0)
		{
			if (logStringBuilder != null)
			{
				logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError($"\n There is {faillingInteractionUsabilityRule.Count} usability rules failed:", 1248, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
				foreach (InteractionUsabilityRule item in faillingInteractionUsabilityRule)
				{
					logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError($" - {item.Requirement.Type} - displayRule:{item.DisplayRule} - grayText:{item.GreyedOutTooltip}", 1252, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
				}
			}
			return false;
		}
		if (!CharacterManager.Instance.CharacterHasCharacterRequirement(checkData.CharacterGUID, interactionUnit.CharacterRequirement))
		{
			logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgError("Character requirement not met", 1261, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
			return false;
		}
		logStringBuilder?.AppendLine(Logger<InteractionManager>.GetUrledMsgGood("All requirements met", 1264, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\InteractionManager.cs"));
		return true;
	}

	public List<InteractionUsabilityRule> GetFaillingInteractionUsabilityRule(InteractionUnit interactionUnit, int itemInstanceID, int playerIndex, ulong characterGUID, ulong otherCharactersGUID, ulong lotGUID, bool returnOnFirstFailedRule = false, LogStringBuilder logStringBuilder = null)
	{
		return GetFaillingInteractionUsabilityRule(interactionUnit, ItemManager.Instance.GetItemByInstanceID(itemInstanceID), playerIndex, characterGUID, otherCharactersGUID, lotGUID, returnOnFirstFailedRule, logStringBuilder);
	}

	public List<InteractionUsabilityRule> GetFaillingInteractionUsabilityRule(InteractionUnit interactionUnit, ItemObjectRoot item, int playerIndex, ulong characterGUID, ulong otherCharactersGUID, ulong lotGUID, bool returnOnFirstFailedRule = false, LogStringBuilder logStringBuilder = null)
	{
		List<InteractionUsabilityRule> list = new List<InteractionUsabilityRule>();
		ContextData data = new ContextData
		{
			CharacterGUID = characterGUID,
			OtherCharacterGUID = otherCharactersGUID,
			PlayerIndex = playerIndex,
			ItemReference = item,
			ItemInstanceID = ((item != null) ? item.InstanceID : (-1)),
			LotGUID = lotGUID,
			LogStringBuilder = logStringBuilder
		};
		if (interactionUnit.InteractionUsabilityRules != null)
		{
			InteractionUsabilityRule[] interactionUsabilityRules = interactionUnit.InteractionUsabilityRules;
			foreach (InteractionUsabilityRule interactionUsabilityRule in interactionUsabilityRules)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(interactionUsabilityRule.Requirement, data))
				{
					list.Add(interactionUsabilityRule);
					if (interactionUsabilityRule.DisplayRule == HowToDisplayIfNotMet.Hide || returnOnFirstFailedRule)
					{
						return list;
					}
				}
			}
		}
		Interactions interactions = Settings.Get<Interactions>();
		if (!interactionUnit.CanPerformIfNeedsAreCritical && interactions.EnableNeedsCriticalUsabilityRule && !ContextEvaluationManager.Instance.Evaluate(interactions.NeedsCriticalUsabilityRule.Requirement, data))
		{
			list.Add(interactions.NeedsCriticalUsabilityRule);
			if (interactions.NeedsCriticalUsabilityRule.DisplayRule == HowToDisplayIfNotMet.Hide || returnOnFirstFailedRule)
			{
				return list;
			}
		}
		if (!interactions.EnableGlobalInteractionUsabilityRules || interactions.GlobalUsabilityRules == null)
		{
			return list;
		}
		GlobalUsabilityRule[] globalUsabilityRules = interactions.GlobalUsabilityRules;
		foreach (GlobalUsabilityRule globalUsabilityRule in globalUsabilityRules)
		{
			bool flag = false;
			if (interactionUnit.GlobalUsabilityRulesToIgnore != null)
			{
				UlongAndGuid[] globalUsabilityRulesToIgnore = interactionUnit.GlobalUsabilityRulesToIgnore;
				for (int j = 0; j < globalUsabilityRulesToIgnore.Length; j++)
				{
					if (globalUsabilityRulesToIgnore[j] == globalUsabilityRule.GUID)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				continue;
			}
			InteractionUsabilityRule rule = globalUsabilityRule.Rule;
			if (!ContextEvaluationManager.Instance.Evaluate(rule.Requirement, data))
			{
				list.Add(rule);
				if (rule.DisplayRule == HowToDisplayIfNotMet.Hide || returnOnFirstFailedRule)
				{
					return list;
				}
			}
		}
		return list;
	}

	public string GetCancelInteractionDetailsString(AssetCharacter selectedCharacter)
	{
		string text = "";
		foreach (AssetCharacterDataInteraction item in selectedCharacter.Data.CurrentInteractionsInQueue)
		{
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID != null && (item.IsCancelling || item.State != AssetCharacterDataInteractionState.Cancelling))
			{
				if (text != "")
				{
					text += "\n";
				}
				text = text + interactionByGUID.DisplayName + "\n";
				text += $" - State: {item.State}\n";
				text += $" - IsCancelling: {item.IsCancelling}\n";
				text += $" - IsWaitingOnPathfindingToBeCancelled: {item.IsWaitingOnPathfindingToBeCancelled}\n";
				text += $" - IsWaitingToBeSetRunning: {item.IsWaitingToBeSetRunning}\n";
				text += $" - IsPlayerCancellable: {interactionByGUID.IsPlayerCancellable}\n";
			}
		}
		return text;
	}

	public string GetPathFindingDataString(AssetCharacter selectedCharacter)
	{
		CharacterPathfindingData pathfindingData = selectedCharacter.Data.PathfindingData;
		if (pathfindingData == null)
		{
			return "No PathFindingData";
		}
		AssetCharacterDataInteraction assetCharacterDataInteraction = null;
		foreach (AssetCharacterDataInteraction item in selectedCharacter.Data.CurrentInteractionsInQueue)
		{
			if (item.GUID == pathfindingData.InteractionGUID)
			{
				assetCharacterDataInteraction = item;
				break;
			}
		}
		string text = "";
		text = ((assetCharacterDataInteraction != null) ? (text + "Current Interaction: " + Settings.Get<Interactions>().GetInteractionByGUID(assetCharacterDataInteraction.InteractionSettingGUID).DisplayName + "\n") : (text + "Current Interaction: None\n"));
		text += $"Can Be Cancelled: {pathfindingData.CanBeCancelled}\n";
		text += $"Pre Generated: {pathfindingData.PreGenerated}\n";
		text = ((pathfindingData.PathNodesSegments != null) ? (text + $"Path Segments: {pathfindingData.CurrentNodesSegmentIndex} / {pathfindingData.PathNodesSegments.Count}\n") : (text + "Path Segments: null\n"));
		return text + $"Current Locomotion State: {pathfindingData.CurrentLocomotionState}\n";
	}

	public ulong GetInteractionGroupGUIDFor(Interactions interactionSettings, List<ulong> selectedCharactersGUID, ulong targetCharacterGUID)
	{
		if (selectedCharactersGUID.Count == 1)
		{
			if (selectedCharactersGUID[0] == targetCharacterGUID)
			{
				return interactionSettings.SelfCharacterInteractions;
			}
			return interactionSettings.OtherCharacterInteractions;
		}
		if (selectedCharactersGUID.Count == 2)
		{
			if (selectedCharactersGUID.Contains(targetCharacterGUID))
			{
				return interactionSettings.GroupOf2InsideCharacterInteractions;
			}
			return interactionSettings.GroupOutsideCharacterInteractions;
		}
		if (selectedCharactersGUID.Contains(targetCharacterGUID))
		{
			return interactionSettings.GroupInsideCharacterInteractions;
		}
		return interactionSettings.GroupOutsideCharacterInteractions;
	}

	internal void CancelInteractionFromQueue(ulong characterGUID, ulong currentInteractionGUID, ulong interactionSettingGUID, bool stayInCurrentInteraction, object fromPlayerInput)
	{
		throw new NotImplementedException();
	}
}
