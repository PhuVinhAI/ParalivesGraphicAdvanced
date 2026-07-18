using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterRiggingConstraints : ParaSystemBase
{
	public override void Update()
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (loadedCharacterVisual == null || loadedCharacterVisual.CharacterAnimator == null)
			{
				continue;
			}
			loadedCharacterVisual.ProceduralAnimator.UpdateRig();
			loadedCharacterVisual.ProceduralAnimator.PreviousFrameContraintGroup.Clear();
			foreach (CurrentConstraintGroup currentConstraintGroup in loadedCharacterVisual.ProceduralAnimator.CurrentConstraintGroups)
			{
				loadedCharacterVisual.ProceduralAnimator.PreviousFrameContraintGroup.Add(currentConstraintGroup.ConstraintGroupGUID);
			}
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = assetCharacter.Data.CurrentInteractionsInQueue;
			AnimationContainerPlayingData animationContainerPlayingData = null;
			AssetCharacterDataInteraction currentInteraction = null;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually && assetCharacterDataInteraction.CurrentActionList != null && assetCharacterDataInteraction.CurrentActionListIndex < assetCharacterDataInteraction.CurrentActionList.Count && assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex].Data.AnimationWasInited)
				{
					currentInteraction = assetCharacterDataInteraction;
					if (assetCharacterDataInteraction.AnimationContainerPlayingData != null)
					{
						animationContainerPlayingData = assetCharacterDataInteraction.AnimationContainerPlayingData;
						break;
					}
				}
			}
			if (animationContainerPlayingData == null)
			{
				animationContainerPlayingData = assetCharacter.Data.AnimationContainerNotTiedToAnAction;
			}
			if (animationContainerPlayingData == null || animationContainerPlayingData.CurrentlyPlayingAnimation == null)
			{
				continue;
			}
			if (animationContainerPlayingData.CurrentlyPlayingAnimation.RiggingConstraints != null && animationContainerPlayingData.CurrentlyPlayingAnimation.RiggingConstraints.Length != 0)
			{
				AnimationRiggingConstraints[] riggingConstraints = animationContainerPlayingData.CurrentlyPlayingAnimation.RiggingConstraints;
				foreach (AnimationRiggingConstraints constraint in riggingConstraints)
				{
					ProcessConstraint(constraint, assetCharacter, loadedCharacterVisual, animationContainerPlayingData, currentInteraction);
				}
			}
			if (animationContainerPlayingData.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights == null || animationContainerPlayingData.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights.Length == 0)
			{
				continue;
			}
			UlongAndGuid[] riggingConstraintsWithWeights = animationContainerPlayingData.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights;
			foreach (UlongAndGuid ulongAndGuid in riggingConstraintsWithWeights)
			{
				AnimationConstraintGroupsWithWeights constraintGroupWithWeightsByGUID = Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupWithWeightsByGUID(ulongAndGuid);
				if (constraintGroupWithWeightsByGUID != null)
				{
					AnimationRiggingConstraints constraint2 = new AnimationRiggingConstraints
					{
						ConstraintGroupGUID = constraintGroupWithWeightsByGUID.ConstraintGroupGUID,
						WeightsToApply = constraintGroupWithWeightsByGUID.WeightsToApply,
						OverrideLocators = constraintGroupWithWeightsByGUID.OverrideLocators
					};
					ProcessConstraint(constraint2, assetCharacter, loadedCharacterVisual, animationContainerPlayingData, currentInteraction);
				}
			}
		}
	}

	private void ProcessConstraint(AnimationRiggingConstraints constraint, AssetCharacter characterAsset, CharacterVisual characterVisual, AnimationContainerPlayingData animationContainer, AssetCharacterDataInteraction currentInteraction)
	{
		if (constraint.WeightsToApply != null)
		{
			AnimationRiggingConstraintWeight[] weightsToApply = constraint.WeightsToApply;
			foreach (AnimationRiggingConstraintWeight animationRiggingConstraintWeight in weightsToApply)
			{
				float weight = ((animationRiggingConstraintWeight.WeightFunction == AnimationRiggingConstraintsWeightValueType.Constant) ? animationRiggingConstraintWeight.ConstantWeight : animationRiggingConstraintWeight.WeightAnimationCurve.Evaluate(animationContainer.CurrentlyPlayingAnimationTimer));
				if (animationRiggingConstraintWeight.ApplyOnFields != null)
				{
					AnimationRiggingConstraintWeightField[] applyOnFields = animationRiggingConstraintWeight.ApplyOnFields;
					foreach (AnimationRiggingConstraintWeightField animationRiggingConstraintWeightField in applyOnFields)
					{
						characterVisual.ProceduralAnimator.SetWeight(constraint.ConstraintGroupGUID, animationContainer.UniqueContainerGUID, weight, animationRiggingConstraintWeightField.ConstraintName, animationRiggingConstraintWeightField.Field);
					}
				}
			}
		}
		if (currentInteraction != null && currentInteraction.ItemInstanceID > 0)
		{
			characterAsset.Data.ItemInstanceIDOfPreviousInteraction = currentInteraction.ItemInstanceID;
			characterAsset.Data.TargetedSlotsGUIDForPreviousInteraction = currentInteraction.TargetItem;
			characterAsset.Data.UsedItemSlotGUIDsOfPreviousInteraction = currentInteraction.UsedItem;
			UpdateRiggingConstraintLocatorsForItems(currentInteraction.ItemInstanceID, currentInteraction.UsedItem);
		}
		else if (animationContainer.CurrentlyPlayingAnimation.UseLocatorOfPreviousInteraction && characterAsset.Data.ItemInstanceIDOfPreviousInteraction > 0)
		{
			UpdateRiggingConstraintLocatorsForItems(characterAsset.Data.ItemInstanceIDOfPreviousInteraction, characterAsset.Data.TargetedSlotsGUIDForPreviousInteraction);
		}
		Dictionary<(ulong, ulong), GameObject> animationItemsDictionnary = ItemManager.Instance.GetAnimationItemsDictionnary(characterAsset.GUID);
		if (animationItemsDictionnary != null)
		{
			List<LocatorData> list = new List<LocatorData>();
			foreach (KeyValuePair<(ulong, ulong), GameObject> item in animationItemsDictionnary)
			{
				list.AddRange(ItemLocatorManager.Instance.GetItemLocatorsByTag(item.Value.GetComponent<ItemObjectRoot>(), characterAsset.Visual.Data.CharacterHeight, characterAsset.Data.CurrentCharacterModelGUID, 0uL));
			}
			UpdateRiggingConstraintLocators(list);
		}
		if (currentInteraction != null && currentInteraction.TargetCharacterGUID != 0)
		{
			characterAsset.Data.TargetCharacterGUIDOfPreviousInteraction = currentInteraction.TargetCharacterGUID;
			UpdateRiggingConstraintLocatorsForCharacters(currentInteraction.TargetCharacterGUID);
		}
		else if (animationContainer.CurrentlyPlayingAnimation.UseLocatorOfPreviousInteraction && characterAsset.Data.TargetCharacterGUIDOfPreviousInteraction != 0)
		{
			UpdateRiggingConstraintLocatorsForCharacters(characterAsset.Data.TargetCharacterGUIDOfPreviousInteraction);
		}
		if (currentInteraction != null)
		{
			UpdateRiggingConstraintLocators(CharacterBodyLocatorManager.Instance.GetCharacterLocators(characterAsset.GUID, shouldBeSelfLocators: true));
		}
		void UpdateRiggingConstraintLocators(List<LocatorData> locators)
		{
			characterVisual.ProceduralAnimator.SetLocators(constraint.ConstraintGroupGUID, animationContainer.UniqueContainerGUID, locators, constraint.OverrideLocators);
		}
		void UpdateRiggingConstraintLocatorsForCharacters(ulong characterGUID)
		{
			UpdateRiggingConstraintLocators(CharacterBodyLocatorManager.Instance.GetCharacterLocators(characterGUID));
		}
		void UpdateRiggingConstraintLocatorsForItems(int itemInstanceID, ItemIDAndSlotOption usedItem)
		{
			ulong slotGUID = 0uL;
			if (usedItem.IsSome(out var value))
			{
				slotGUID = ((value.ItemSlotGUID.Count == 0) ? 0 : value.ItemSlotGUID[0]);
			}
			List<LocatorData> itemLocatorsByGUID = ItemLocatorManager.Instance.GetItemLocatorsByGUID(itemInstanceID, 0uL, characterAsset.Visual.Data.CharacterHeight, characterAsset.Data.CurrentCharacterModelGUID, slotGUID);
			if (itemLocatorsByGUID != null && itemLocatorsByGUID.Count != 0)
			{
				UpdateRiggingConstraintLocators(itemLocatorsByGUID);
			}
		}
	}
}
