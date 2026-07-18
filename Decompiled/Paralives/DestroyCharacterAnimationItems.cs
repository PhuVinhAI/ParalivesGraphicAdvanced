using System.Collections.Generic;
using Setting;
using UnityEngine;

public class DestroyCharacterAnimationItems : ParaSystemBase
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
			if (loadedCharacterVisual == null)
			{
				continue;
			}
			CharacterAnimator characterAnimator = loadedCharacterVisual.CharacterAnimator;
			if (characterAnimator == null)
			{
				continue;
			}
			Dictionary<(ulong, ulong), GameObject> animationItemsDictionnary = ItemManager.Instance.GetAnimationItemsDictionnary(assetCharacter.GUID);
			Dictionary<(ulong itemCatalogueGUID, ulong bodyLocatorGUID), bool> animationItemStatus = new Dictionary<(ulong, ulong), bool>();
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = assetCharacter.Data.CurrentInteractionsInQueue;
			ulong num = 0uL;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually && assetCharacterDataInteraction.ItemCreatedInstanceID != 0)
				{
					ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterDataInteraction.ItemCreatedInstanceID);
					if (!(itemByInstanceID == null))
					{
						num = itemByInstanceID.CatalogueGUID;
					}
				}
			}
			foreach (KeyValuePair<(ulong, ulong), GameObject> item2 in animationItemsDictionnary)
			{
				if (item2.Key.Item1 != num)
				{
					animationItemStatus.Add((item2.Key.Item1, item2.Key.Item2), value: false);
				}
			}
			if (assetCharacter.Data.AnimationContainerNotTiedToAnAction != null)
			{
				CheckToDestroyAnimationItems(assetCharacter.Data.AnimationContainerNotTiedToAnAction, null);
			}
			for (int k = 0; k < currentInteractionsInQueue.Count; k++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction2 = currentInteractionsInQueue[k];
				if (assetCharacterDataInteraction2.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction2.IsActionPerformedVisually && assetCharacterDataInteraction2.CurrentActionList != null && assetCharacterDataInteraction2.CurrentActionListIndex < assetCharacterDataInteraction2.CurrentActionList.Count && assetCharacterDataInteraction2.CurrentActionList[assetCharacterDataInteraction2.CurrentActionListIndex].Data.AnimationWasInited && assetCharacterDataInteraction2.AnimationContainerPlayingData != null && !assetCharacterDataInteraction2.AnimationContainerPlayingData.CompletedTheAnimationContainer)
				{
					CheckToDestroyAnimationItems(assetCharacterDataInteraction2.AnimationContainerPlayingData, assetCharacterDataInteraction2);
				}
			}
			foreach (KeyValuePair<(ulong, ulong), bool> item3 in animationItemStatus)
			{
				if (!item3.Value)
				{
					ItemManager.Instance.DespawnAnimationItem(item3.Key.Item1, assetCharacter.GUID, item3.Key.Item2);
				}
			}
			void CheckToDestroyAnimationItems(AnimationContainerPlayingData animationContainer, AssetCharacterDataInteraction interaction)
			{
				bool flag = characterAnimator.IsCurrentContainerAnimationPlaying(animationContainer.UniqueContainerGUID);
				AnimationUnit currentlyPlayingAnimation = animationContainer.CurrentlyPlayingAnimation;
				if (currentlyPlayingAnimation != null && flag && currentlyPlayingAnimation.ItemsRequired != null && currentlyPlayingAnimation.ItemsRequired.Length != 0)
				{
					float num2 = Mathf.Clamp(animationContainer.CurrentlyPlayingAnimationTimer / AssetManager.Instance.GetAnimation(currentlyPlayingAnimation.AnimationAsset).length * 100f, 0f, 100f);
					AnimationItemRequired[] itemsRequired = currentlyPlayingAnimation.ItemsRequired;
					foreach (AnimationItemRequired animationItemRequired in itemsRequired)
					{
						ulong item = animationItemRequired.ItemCatalogueGUID;
						if (interaction != null && interaction.UsedItem.IsSome(out var value) && animationItemRequired.CatalogueSource == AnimationItemCatalogueSource.UseItemCatalogueFromUsedItem)
						{
							ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
							item = itemByInstanceID2.CatalogueGUID;
							CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemByInstanceID2.CatalogueGUID);
							if (itemByGUID != null && itemByGUID.OverrideItemForAnimation != 0L)
							{
								item = itemByGUID.OverrideItemForAnimation;
							}
						}
						if (num2 >= animationItemRequired.TimeRequiredStart && num2 <= animationItemRequired.TimeRequiredEnd && animationItemStatus.ContainsKey((item, animationItemRequired.BodyLocatorGUID)))
						{
							animationItemStatus[(item, animationItemRequired.BodyLocatorGUID)] = true;
						}
					}
				}
			}
		}
	}
}
