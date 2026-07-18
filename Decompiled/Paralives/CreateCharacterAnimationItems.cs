using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CreateCharacterAnimationItems : ParaSystemBase
{
	public override void Update()
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter characterAsset = CharacterManager.Instance.Characters[i];
			if (!characterAsset.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterAsset.GUID);
			if (loadedCharacterVisual == null)
			{
				continue;
			}
			CharacterAnimator characterAnimator = loadedCharacterVisual.CharacterAnimator;
			if (characterAnimator == null)
			{
				continue;
			}
			Dictionary<(ulong itemCatalogueGUID, ulong bodyLocatorGUID), GameObject> animationItems = ItemManager.Instance.GetAnimationItemsDictionnary(characterAsset.GUID);
			if (characterAsset.Data.AnimationContainerNotTiedToAnAction != null)
			{
				CheckToCreateAnimationItems(characterAsset.Data.AnimationContainerNotTiedToAnAction, null, 0uL);
			}
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = characterAsset.Data.CurrentInteractionsInQueue;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually && assetCharacterDataInteraction.CurrentActionList != null && assetCharacterDataInteraction.CurrentActionListIndex < assetCharacterDataInteraction.CurrentActionList.Count && assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex].Data.AnimationWasInited && assetCharacterDataInteraction.AnimationContainerPlayingData != null && !assetCharacterDataInteraction.AnimationContainerPlayingData.CompletedTheAnimationContainer)
				{
					CheckToCreateAnimationItems(assetCharacterDataInteraction.AnimationContainerPlayingData, assetCharacterDataInteraction, assetCharacterDataInteraction.SkinGUID);
				}
			}
			void CheckToCreateAnimationItems(AnimationContainerPlayingData animationContainer, AssetCharacterDataInteraction interaction, ulong itemSkinGUID)
			{
				bool flag = characterAnimator.IsCurrentContainerAnimationPlaying(animationContainer.UniqueContainerGUID);
				AnimationUnit currentlyPlayingAnimation = animationContainer.CurrentlyPlayingAnimation;
				if (currentlyPlayingAnimation != null && flag && currentlyPlayingAnimation.ItemsRequired != null && currentlyPlayingAnimation.ItemsRequired.Length != 0)
				{
					float num = Mathf.Clamp(animationContainer.CurrentlyPlayingAnimationTimer / AssetManager.Instance.GetAnimation(currentlyPlayingAnimation.AnimationAsset).length * 100f, 0f, 100f);
					AnimationItemRequired[] itemsRequired = currentlyPlayingAnimation.ItemsRequired;
					foreach (AnimationItemRequired animationItemRequired in itemsRequired)
					{
						ulong num2 = animationItemRequired.ItemCatalogueGUID;
						Color[] colorsToUse = null;
						if (interaction != null && interaction.UsedItem.IsSome(out var value))
						{
							ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
							if (animationItemRequired.CatalogueSource == AnimationItemCatalogueSource.UseItemCatalogueFromUsedItem)
							{
								num2 = itemByInstanceID.CatalogueGUID;
								CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemByInstanceID.CatalogueGUID);
								if (itemByGUID != null && itemByGUID.OverrideItemForAnimation != 0L)
								{
									num2 = itemByGUID.OverrideItemForAnimation;
								}
							}
							if (animationItemRequired.TakeSwatchFromUsedItem)
							{
								colorsToUse = itemByInstanceID.Colors;
							}
						}
						if (itemSkinGUID == 0L && animationItemRequired.SkinToInjectItem != 0L)
						{
							itemSkinGUID = animationItemRequired.SkinToInjectItem;
						}
						if (num2 != 0L && num >= animationItemRequired.TimeRequiredStart && num <= animationItemRequired.TimeRequiredEnd && !animationItems.ContainsKey((num2, animationItemRequired.BodyLocatorGUID)))
						{
							animationContainer.SpawnedItemInstanceIDs.Add(ItemManager.Instance.SpawnAnimationItem(num2, characterAsset.GUID, animationItemRequired.BodyLocatorGUID, itemSkinGUID, animationItemRequired.ScaleItemToFitCharacterHeight, colorsToUse, animationItemRequired.OffsetTowardCharacterRotation, animationItemRequired.AngleOffset));
						}
					}
				}
			}
		}
	}
}
