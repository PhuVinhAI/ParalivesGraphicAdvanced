using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterCarrying : ParaSystemBase
{
	public override void Update()
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter.IsVisualLoaded)
			{
				CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
				if (!(loadedCharacterVisual == null))
				{
					UpdateCarryingCharacterAnimation(assetCharacter);
					UpdateCarryingItemAnimation(assetCharacter);
					UpdateCarriedLocator(assetCharacter, loadedCharacterVisual);
					UpdateRestrictedToItem(assetCharacter);
				}
			}
		}
		if (!Settings.Get<CharacterCarrying>().InvalidWatchdogEnabled)
		{
			return;
		}
		for (int j = 0; j < CharacterManager.Instance.Characters.Count; j++)
		{
			AssetCharacter assetCharacter2 = CharacterManager.Instance.Characters[j];
			if (assetCharacter2.Data.CarryingCharacterGUID != 0L)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(assetCharacter2.Data.CarryingCharacterGUID);
				if (characterByGUID == null)
				{
					Debug.LogError($"Character {assetCharacter2.Data.FullName} is carrying a character with GUID {assetCharacter2.Data.CarryingCharacterGUID} but it doesn't exist.");
				}
				else if (characterByGUID.Data.CarriedByCharacterGUID != assetCharacter2.GUID)
				{
					Debug.LogError("Character " + assetCharacter2.Data.FullName + " is carrying character " + characterByGUID.Data.FullName + " but the carried character is not referencing back the carrier.");
				}
			}
			if (assetCharacter2.Data.CarriedByCharacterGUID != 0L)
			{
				AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(assetCharacter2.Data.CarriedByCharacterGUID);
				if (characterByGUID2 == null)
				{
					Debug.LogError($"Character {assetCharacter2.Data.FullName} is carried by a character with GUID {assetCharacter2.Data.CarriedByCharacterGUID} but it doesn't exist.");
				}
				else if (characterByGUID2.Data.CarryingCharacterGUID != assetCharacter2.GUID)
				{
					Debug.LogError("Character " + assetCharacter2.Data.FullName + " is carried by character " + characterByGUID2.Data.FullName + " but the carrying character is not referencing back the carried.");
				}
				if (assetCharacter2.Data.RestrictedOnItem.IsSome(out var value))
				{
					ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
					Debug.LogError($"Character {assetCharacter2.Data.FullName} is carried by character with GUID {assetCharacter2.Data.CarriedByCharacterGUID} but is also restricted on item {itemByInstanceID.name}.");
				}
			}
		}
	}

	private void UpdateCarryingCharacterAnimation(AssetCharacter characterAsset)
	{
		CharacterCarrying characterCarrying = Settings.Get<CharacterCarrying>();
		if (characterAsset.Data.CarryingCharacterGUID == 0L && characterAsset.Data.CarriedByCharacterGUID == 0L)
		{
			if (characterAsset.Data.AnimationContainerCarryingCharacter != null)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "Character is not carrying or carried by a character but has an animation container set, clearing it.", "UpdateCarryingCharacterAnimation", 77, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
		}
		else if (characterAsset.Data.CarryingCharacterGUID != 0)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterAsset.Data.CarryingCharacterGUID);
			if (characterByGUID == null)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carrying a character but the character is null, clearing animation container.", "UpdateCarryingCharacterAnimation", 87, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
			else if (!characterByGUID.IsVisualLoaded)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carrying a character but the character is not loaded, clearing animation container.", "UpdateCarryingCharacterAnimation", 94, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.CarryingCharacterGUID = 0uL;
				characterByGUID.Data.CarriedByCharacterGUID = 0uL;
				characterByGUID.Data.AnimationContainerCarryingCharacter = null;
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
			else if (characterAsset.Data.AnimationContainerCarryingCharacter == null && characterByGUID.Data.CarriedState == CharacterCarriedStates.Carrying)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carrying a character but has no animation container set lets go!.", "UpdateCarryingCharacterAnimation", 104, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				CharacterCarrying.CharacterCarryingAnimation characterCarryingAnimationForCarriedCharacter = characterCarrying.GetCharacterCarryingAnimationForCarriedCharacter(characterAsset.GUID, characterByGUID.GUID);
				if (characterCarryingAnimationForCarriedCharacter == null)
				{
					Debug.LogError($"No animation found for character {characterAsset.GUID} carrying character {characterByGUID.GUID}. ");
					return;
				}
				characterAsset.Data.AnimationContainerCarryingCharacter = new AnimationContainerPlayingData
				{
					RootAnimationUnitGUID = characterCarryingAnimationForCarriedCharacter.CarryCharacterAnimation
				};
			}
			else if (characterAsset.Data.AnimationContainerCarryingCharacter != null && characterByGUID.Data.CarriedState >= CharacterCarriedStates.Droping)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carrying a character but the carried character is dropping, clearing animation container.", "UpdateCarryingCharacterAnimation", 115, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
		}
		else if (characterAsset.Data.CarriedByCharacterGUID != 0)
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(characterAsset.Data.CarriedByCharacterGUID);
			if (characterByGUID2 == null)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carried by a character but the character is null, clearing animation container.", "UpdateCarryingCharacterAnimation", 125, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
			else if (!characterByGUID2.IsVisualLoaded)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carried by a character but the character is not loaded, clearing animation container.", "UpdateCarryingCharacterAnimation", 132, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.CarriedByCharacterGUID = 0uL;
				characterByGUID2.Data.CarryingCharacterGUID = 0uL;
				characterByGUID2.Data.AnimationContainerCarryingCharacter = null;
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
			else if (characterAsset.Data.AnimationContainerCarryingCharacter == null && characterAsset.Data.CarriedState == CharacterCarriedStates.Carrying)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carried by a character but has no animation container set lets go!.", "UpdateCarryingCharacterAnimation", 142, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.AnimationContainerCarryingCharacter = new AnimationContainerPlayingData
				{
					RootAnimationUnitGUID = characterCarrying.CarriedCharacterAnimation
				};
			}
			else if (characterAsset.Data.AnimationContainerCarryingCharacter != null && characterAsset.Data.CarriedState >= CharacterCarriedStates.Droping)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "is carried by a character but the carried character is dropping, clearing animation container.", "UpdateCarryingCharacterAnimation", 147, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				characterAsset.Data.AnimationContainerCarryingCharacter = null;
			}
		}
	}

	private void UpdateCarryingItemAnimation(AssetCharacter characterAsset)
	{
		CharacterCarrying characterCarrying = Settings.Get<CharacterCarrying>();
		if (characterAsset.Data.CarriedItemInstanceID >= 0 && characterAsset.Data.ItemCarryingState == ItemCarryingStates.None)
		{
			ItemManager.Instance.GetItemByInstanceID(characterAsset.Data.CarriedItemInstanceID);
			characterAsset.Data.AnimationContainerCarryingItem = new AnimationContainerPlayingData
			{
				RootAnimationUnitGUID = characterCarrying.CarryingItemAnimation
			};
			characterAsset.Data.ItemCarryingState = ItemCarryingStates.CarryingItem;
		}
		else if (characterAsset.Data.CarriedItemInstanceID < 0 && characterAsset.Data.ItemCarryingState == ItemCarryingStates.CarryingItem)
		{
			CharacterManager.Instance.GetLoadedCharacterVisual(characterAsset.GUID).CharacterAnimator.StopAnimationContainer(characterAsset.Data.AnimationContainerCarryingItem.UniqueContainerGUID);
			characterAsset.Data.AnimationContainerCarryingItem = null;
			characterAsset.Data.ItemCarryingState = ItemCarryingStates.None;
		}
	}

	private void UpdateCarriedLocator(AssetCharacter characterAsset, CharacterVisual characterVisual)
	{
		if (characterAsset.Data.CarriedState == CharacterCarriedStates.None)
		{
			return;
		}
		CharacterCarrying characterCarrying = Settings.Get<CharacterCarrying>();
		(Vector3 targetLocatorPosition, Quaternion targetLocatorRotation, Vector3 carriedLocatorPosition) positionsAndRotation = GetPositionsAndRotation(characterAsset.Data.CarriedByCharacterGUID, characterVisual);
		Vector3 item = positionsAndRotation.targetLocatorPosition;
		Quaternion item2 = positionsAndRotation.targetLocatorRotation;
		Vector3 item3 = positionsAndRotation.carriedLocatorPosition;
		Vector3 vector = Quaternion.Euler(-90f, 0f, 0f) * item3;
		vector *= characterVisual.RigRootScale;
		Vector3 vector2 = item - item2 * vector;
		switch (characterAsset.Data.CarriedState)
		{
		case CharacterCarriedStates.Picking_DelayBeforeEasingToLocator:
			if (Time.time - characterAsset.Data.CarriedLocatorStateStartTime >= characterCarrying.CarriedLocatorDelayBeforeEasingDuration)
			{
				characterAsset.Data.CarriedState = CharacterCarriedStates.Picking_EasingToLocator;
				characterAsset.Data.CarriedLocatorStateStartTime = Time.time;
			}
			break;
		case CharacterCarriedStates.Picking_EasingToLocator:
		{
			float num = Mathf.Clamp01((Time.time - characterAsset.Data.CarriedLocatorStateStartTime) / characterCarrying.CarriedLocatorEasingDuration);
			if (num >= 1f)
			{
				characterAsset.Data.CarriedState = CharacterCarriedStates.Picking_WaitingForEndOfAnimation;
				characterAsset.Data.CarriedLocatorStateStartTime = Time.time;
				characterVisual.transform.rotation = item2;
				characterVisual.transform.position = vector2;
			}
			else
			{
				characterVisual.transform.position = Vector3.Lerp(characterVisual.transform.position, vector2, num);
				characterVisual.transform.rotation = Quaternion.Slerp(characterVisual.transform.rotation, item2, num);
			}
			break;
		}
		case CharacterCarriedStates.Picking_WaitingForEndOfAnimation:
			characterVisual.transform.rotation = item2;
			characterVisual.transform.position = vector2;
			break;
		case CharacterCarriedStates.Carrying:
			characterVisual.transform.rotation = item2;
			characterVisual.transform.position = vector2;
			break;
		case CharacterCarriedStates.Droping:
			characterVisual.transform.rotation = item2;
			characterVisual.transform.position = vector2;
			break;
		}
	}

	private void UpdateRestrictedToItem(AssetCharacter characterAsset)
	{
		if (characterAsset.Data.RestrictedOnItem.IsSome(out var value))
		{
			CharacterCarrying characterCarrying = Settings.Get<CharacterCarrying>();
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
			CharacterCarrying.ItemCarryCharacter itemCarryCharacterForItem = characterCarrying.GetItemCarryCharacterForItem(value.ItemInstanceID);
			if (itemCarryCharacterForItem == null)
			{
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, $"Item carry setting not found for item {itemByInstanceID.name} with id {characterAsset.Data.RestrictedOnItem}", "UpdateRestrictedToItem", 248, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
			}
			else if (characterAsset.Data.CurrentInteractionsInQueue.Count == 0)
			{
				InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(itemCarryCharacterForItem.DefaultInteractionWhileUsing);
				Logger<UpdateCharacterCarrying>.GetLogger()?.LogCharacter(characterAsset, "Is restricted on item and doing nothing, inserting interaction " + interactionByGUID.DisplayName + " on item " + itemByInstanceID.name, "UpdateRestrictedToItem", 255, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterCarrying.cs");
				InteractionManager.NewInteractionValues newInteractionValues = new InteractionManager.NewInteractionValues
				{
					CurrentInteractionGUID = AssetManager.GetNewGUID(),
					InteractionSettingGUID = interactionByGUID.GUID,
					Target = new InteractionTarget
					{
						ItemInstanceID = value.ItemInstanceID,
						ItemSlotsGUID = value.ItemSlotGUID,
						WorldPosition = itemByInstanceID.transform.position
					},
					Characters = new List<ulong> { characterAsset.GUID }
				};
				InteractionManager.Instance.AddToInteractionQueueOfCharacters(new List<ulong> { characterAsset.GUID }, newInteractionValues);
			}
		}
	}

	private static (Vector3 targetLocatorPosition, Quaternion targetLocatorRotation, Vector3 carriedLocatorPosition) GetPositionsAndRotation(ulong carrierCharacterGUID, CharacterVisual carriedCharacterVisual)
	{
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		CharacterBodyLocator locatorByGUID = characterBodyLocators.GetLocatorByGUID(characterBodyLocators.LocatorToHoldCharacters);
		CharacterBodyLocator locatorByGUID2 = characterBodyLocators.GetLocatorByGUID(characterBodyLocators.LocatorToBeHeldBy);
		(Vector3, Quaternion) locatorPositionAndRotation = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(CharacterManager.Instance.GetLoadedCharacterVisual(carrierCharacterGUID), locatorByGUID);
		Vector3 item = locatorPositionAndRotation.Item1;
		Quaternion item2 = locatorPositionAndRotation.Item2;
		Vector3 item3 = CharacterBodyLocatorManager.Instance.GetLocatorLocalPositionAndRotation(carriedCharacterVisual, locatorByGUID2).Item1;
		return (targetLocatorPosition: item, targetLocatorRotation: item2, carriedLocatorPosition: item3);
	}
}
