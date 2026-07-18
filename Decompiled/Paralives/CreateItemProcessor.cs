using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CreateItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.PrefabGUID == 0L && outcome.CatalogueItemGUID == 0L && outcome.CatalogueItemSkinnedByTag == 0L)
		{
			return _errorResult;
		}
		AssetCharacterDataInteraction interaction = data.Interaction;
		ulong num = interaction.SkinGUID;
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(num);
		ulong num2 = outcome.CatalogueItemGUID;
		if (skinByGUID != null)
		{
			SkinProperty property = skinByGUID.GetProperty(outcome.CatalogueItemSkinnedByTag);
			if (property != null)
			{
				if (outcome.CatalogueItemSkinnedByTagHasSteps)
				{
					ulong catalogueItemSkinnedByTagStepState = outcome.CatalogueItemSkinnedByTagStepState;
					ulong catalogueItemFurtherSkinnedByTagStepState = outcome.CatalogueItemFurtherSkinnedByTagStepState;
					int num3 = 0;
					int num4 = 0;
					foreach (var copiedItemState in interaction.CopiedItemStates)
					{
						if (copiedItemState.Item1 == catalogueItemSkinnedByTagStepState)
						{
							num3 = Mathf.RoundToInt(copiedItemState.Item2);
						}
						if (copiedItemState.Item1 == catalogueItemFurtherSkinnedByTagStepState)
						{
							num4 = Mathf.RoundToInt(copiedItemState.Item2);
						}
					}
					if (property.SkinnedSteps != null && property.SkinnedSteps.Length > num3)
					{
						SkinProperty skinProperty = property.SkinnedSteps[num3];
						num2 = skinProperty.CatalogueItem;
						if (outcome.CatalogueItemFurtherSkinned)
						{
							num = ((outcome.CatalogueItemFurtherSkinnedByTagStepState == 0L || skinProperty.SkinReferences == null || skinProperty.SkinReferences.Length <= num4) ? skinProperty.SkinReference : ((ulong)skinProperty.SkinReferences[num4]));
						}
					}
				}
				else
				{
					num2 = property.CatalogueItem;
				}
			}
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(num2);
		ulong num5 = outcome.PrefabGUID;
		if (num5 == 0L && itemByGUID != null)
		{
			num5 = itemByGUID.Prefab;
		}
		if (num5 == 0L)
		{
			return _errorResult;
		}
		ItemManager instance = ItemManager.Instance;
		ulong lotGUID = 0uL;
		ItemObjectRoot itemByInstanceID = instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID != null)
		{
			lotGUID = itemByInstanceID.LotPlacedOnGUID;
		}
		Color[] colors = null;
		if (data.ItemInstanceID > 0)
		{
			colors = instance.GetItemByInstanceID(data.ItemInstanceID).Colors;
		}
		if (itemByGUID != null && (itemByGUID.SwatchGroup != 0L || itemByGUID.DefaultSwatch != 0L))
		{
			colors = SwatchManager.Instance.GetColorsForObject(itemByGUID.SwatchGroup, itemByGUID.DefaultSwatch);
		}
		ItemObjectRoot itemObjectRoot = instance.SpawnItemFromPrefab(num2, num5, lotGUID, colors);
		itemObjectRoot.CreatorGUID = data.CharacterGUID;
		itemObjectRoot.InstanceID = InstanceIDManager.Get();
		itemObjectRoot.SetupSkin(num);
		instance.RefreshItem(itemObjectRoot);
		if (itemByInstanceID != null)
		{
			if (outcome.PlaceItemOnTargetedItemPlacementSlot)
			{
				data.Interaction.TargetItem.IsSome(out var value);
				ulong num6 = 0uL;
				if (data.Interaction != null && value.ItemSlotGUID != null && value.ItemSlotGUID.Count > 0)
				{
					num6 = value.ItemSlotGUID[0];
				}
				ulong targetSlot = num6;
				itemByInstanceID.GetValidPlacementSlot(outcome.ItemPlacementSlotsTypeGUID, targetSlot, new List<ItemObjectRoot> { itemObjectRoot }, ignoreBoxCast: true)?.SetItemToSlot(itemObjectRoot);
				itemByInstanceID.ItemsOnThis.Add(itemObjectRoot);
				itemObjectRoot.ItemPlacedOn = itemByInstanceID;
			}
			itemObjectRoot.Layer = itemByInstanceID.Layer;
			ItemManager.UpdateItemInvisibleBecauses(PlayerManager.Instance.Players[0], itemObjectRoot);
			instance.ItemOnItemInitialize.AddUnique(itemObjectRoot);
		}
		instance.SetupComponents(itemObjectRoot);
		if (interaction != null)
		{
			interaction.ItemCreatedInstanceID = itemObjectRoot.InstanceID;
		}
		if (interaction.ItemInstanceID != 0 && outcome.CopyItemStates)
		{
			foreach (KeyValuePair<ulong, float> stateValue in instance.GetItemByInstanceID(interaction.ItemInstanceID).StateValues)
			{
				if (!itemObjectRoot.StateValues.ContainsKey(stateValue.Key))
				{
					itemObjectRoot.StateValues.Add(stateValue.Key, stateValue.Value);
				}
			}
		}
		ulong characterGUID = data.CharacterGUID;
		if (characterGUID != 0L)
		{
			StatusEffects statusEffects = Settings.Get<StatusEffects>();
			AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
			character.Data.LastItemCreatedInstanceID = itemObjectRoot.InstanceID;
			foreach (StatusEffectReturnValues item in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.AddsStateToCreatedItem, 0uL, character))
			{
				StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(item.StatusEffect);
				if (statusEffectByGUID == null)
				{
					continue;
				}
				StatusEffectEffect[] effects = statusEffectByGUID.Effects;
				foreach (StatusEffectEffect statusEffectEffect in effects)
				{
					if (statusEffectEffect.EffectType != StatusEffectEffectTypes.AddsStateToCreatedItem)
					{
						continue;
					}
					bool flag = false;
					if (statusEffectEffect.AffectedItems == null || statusEffectEffect.AffectedItems.Length == 0)
					{
						flag = true;
					}
					else
					{
						UlongAndGuid[] affectedItems = statusEffectEffect.AffectedItems;
						for (int j = 0; j < affectedItems.Length; j++)
						{
							if (affectedItems[j] == itemObjectRoot.CatalogueGUID)
							{
								flag = true;
							}
						}
					}
					if (flag && !itemObjectRoot.StateValues.ContainsKey(statusEffectEffect.StateToAdd))
					{
						itemObjectRoot.StateValues.Add(statusEffectEffect.StateToAdd, 1f);
					}
				}
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.CatalogueItemSkinnedByTag != 0L)
		{
			return "Create item from action skin";
		}
		if (outcome.CatalogueItemGUID == 0L)
		{
			return "Create item: [Not set]";
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(outcome.CatalogueItemGUID);
		if (itemByGUID == null)
		{
			return "Create item: [null]";
		}
		return "Create item: " + itemByGUID.DisplayName + " ";
	}
}
