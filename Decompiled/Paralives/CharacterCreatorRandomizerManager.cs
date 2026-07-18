using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class CharacterCreatorRandomizerManager : MonoBehaviour
{
	public enum RandomizerType
	{
		Equipment,
		Preset,
		Color
	}

	private PresetItem _lastEquipedPreset;

	public static CharacterCreatorRandomizerManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void RandomizeCreatorTagForCharacter(AssetCharacter assetCharacter, ulong characterTagGUID, RandomizerType randomizerType, int PlayerOwnerIndex, BodySides side = BodySides.Unspecified)
	{
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(characterTagGUID);
		switch (randomizerType)
		{
		case RandomizerType.Equipment:
			RandomizeEquipment(assetCharacter, tagByGUID, PlayerOwnerIndex, side);
			break;
		case RandomizerType.Preset:
			RandomizePreset(assetCharacter, tagByGUID, PlayerOwnerIndex);
			break;
		case RandomizerType.Color:
			RandomizeGlobalSwatch(assetCharacter, tagByGUID, PlayerOwnerIndex, side);
			break;
		}
	}

	private void RandomizeEquipment(AssetCharacter assetCharacter, CharacterCreatorTag characterCreatorTag, int playerOwnerIndex, BodySides bodySides = BodySides.Unspecified)
	{
		Equipment equipment = Settings.Get<Equipment>();
		Settings.Get<CharacterCreatorTags>();
		int actionID = UndoRedoManager.Instance.GenerateID(playerOwnerIndex);
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(playerOwnerIndex).Player.GetSelectedCharacterGUID();
		ulong num = 0uL;
		UICharacterCreator orNull = UI.GetOrNull<UICharacterCreator>(playerOwnerIndex);
		if (orNull != null && orNull.UICharacterCreatorContextualList.UIDecalPositions != null)
		{
			num = orNull.UICharacterCreatorContextualList.UIDecalPositions.SelectedDecalSection;
		}
		int maxRecursiveLevelForUnequipAll = Settings.Get<CharacterCreatorTags>().MaxRecursiveLevelForUnequipAll;
		List<SaveDataCharacterEquipment> list = EquipmentManager.Instance.UnequipAllByTagGUID(assetCharacter, bodySides, characterCreatorTag.GUID, maxRecursiveLevelForUnequipAll, forceUnequip: false, 0uL, null, num);
		if (bodySides == BodySides.Unspecified)
		{
			list.AddRange(EquipmentManager.Instance.UnequipAllByTagGUID(assetCharacter, BodySides.Left, characterCreatorTag.GUID, maxRecursiveLevelForUnequipAll, forceUnequip: false, 0uL, null, num));
			list.AddRange(EquipmentManager.Instance.UnequipAllByTagGUID(assetCharacter, BodySides.Right, characterCreatorTag.GUID, maxRecursiveLevelForUnequipAll, forceUnequip: false, 0uL, null, num));
		}
		foreach (SaveDataCharacterEquipment item in list)
		{
			UndoRedoManager.Instance.AddAction(new SetEquipmentAction
			{
				CharacterGUID = selectedCharacterGUID,
				EquipmentGUID = item.EquipmentGUID,
				SetValue = false,
				Colors = item.Colors,
				Opacity = item.Opacity,
				PatternGUID = item.PatternGUID,
				Side = item.Side,
				SelectedDecalSection = item.DecalSectionGUID,
				ActionID = actionID
			}, playerOwnerIndex);
			EquipmentManager.Instance.SetEquipmentDirty(assetCharacter, item.EquipmentGUID);
		}
		List<EquipmentItem> availableEquipment = EquipmentManager.Instance.GetAvailableEquipment(assetCharacter, characterCreatorTag);
		if (availableEquipment.Count > 1)
		{
			for (int num2 = availableEquipment.Count - 1; num2 >= 0; num2--)
			{
				EquipmentItem currentItem = availableEquipment[num2];
				if (list.Any((SaveDataCharacterEquipment x) => x.EquipmentGUID == currentItem.GUID))
				{
					availableEquipment.RemoveAt(num2);
				}
			}
		}
		int index = Random.Range(0, availableEquipment.Count);
		EquipmentItem equipmentItem = availableEquipment[index];
		if (equipmentItem.EquipmentVariants != null && equipmentItem.EquipmentVariants.Length != 0)
		{
			int num3 = Random.Range(0, equipmentItem.EquipmentVariants.Length + 1);
			if (num3 != 0)
			{
				equipmentItem = equipment.GetEquipmentByGUID(equipmentItem.EquipmentVariants[num3 - 1]);
			}
		}
		Color[] array = null;
		if (equipmentItem.SwatchGroup != 0L)
		{
			array = PickRandomSwatch(equipmentItem.SwatchGroup).GetColors();
		}
		UlongAndGuid[] secondaryPiecesOfEquipment = equipmentItem.SecondaryPiecesOfEquipment;
		ulong num4 = 0uL;
		Color[] overrideSecondaryEquipmentColors = null;
		if (secondaryPiecesOfEquipment != null && secondaryPiecesOfEquipment.Length != 0)
		{
			int num5 = Random.Range(0, secondaryPiecesOfEquipment.Length);
			num4 = secondaryPiecesOfEquipment[num5];
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(num4);
			if (equipmentByGUID.SwatchGroup != 0L)
			{
				overrideSecondaryEquipmentColors = PickRandomSwatch(equipmentByGUID.SwatchGroup).GetColors();
			}
		}
		EquipmentManager instance = EquipmentManager.Instance;
		ulong gUID = equipmentItem.GUID;
		Color[] overrideColors = array;
		foreach (SaveDataCharacterEquipment item2 in instance.EquipOrUnequipEquipment(assetCharacter, gUID, toEquip: true, bodySides, num, overrideColors, 0uL, -1, 0uL, num4, overrideSecondaryEquipmentColors, 0uL).Item1)
		{
			UndoRedoManager.Instance.AddAction(new SetEquipmentAction
			{
				CharacterGUID = selectedCharacterGUID,
				EquipmentGUID = item2.EquipmentGUID,
				SetValue = true,
				Colors = item2.Colors,
				Opacity = item2.Opacity,
				PatternGUID = item2.PatternGUID,
				Side = item2.Side,
				SelectedDecalSection = item2.DecalSectionGUID,
				IsEquippedAsASecondaryLayerOf = item2.IsEquippedAsASecondaryLayerOf,
				ActionID = actionID
			}, playerOwnerIndex);
		}
		assetCharacter.IsSaveDirty = true;
		assetCharacter.Visual.Data.IsTextureDirty = true;
	}

	private void RandomizeGlobalSwatch(AssetCharacter assetCharacter, CharacterCreatorTag characterCreatorTag, int playerIndex, BodySides side)
	{
		ulong swatchGroup = characterCreatorTag.SwatchGroup;
		int actionID = UndoRedoManager.Instance.GenerateID(playerIndex);
		Color[] globalOrOverridenColors = GlobalColorManager.Instance.GetGlobalOrOverridenColors(assetCharacter, characterCreatorTag.GUID, side);
		Swatch swatch = PickRandomSwatch(swatchGroup, SwatchManager.Instance.GetSwatchByColor(globalOrOverridenColors, 0uL));
		if (side == BodySides.Unspecified)
		{
			GlobalColorManager.Instance.SetGlobalColor(assetCharacter, characterCreatorTag.GUID, swatch.GetColors(), BodySides.Unspecified, playerIndex, actionID, assetCharacter.Visual.GUID, globalOrOverridenColors);
			GlobalColorManager.Instance.SetGlobalColor(assetCharacter, characterCreatorTag.GUID, swatch.GetColors(), BodySides.Left, playerIndex, actionID, assetCharacter.Visual.GUID, globalOrOverridenColors);
			GlobalColorManager.Instance.SetGlobalColor(assetCharacter, characterCreatorTag.GUID, swatch.GetColors(), BodySides.Right, playerIndex, actionID, assetCharacter.Visual.GUID, globalOrOverridenColors);
		}
		else
		{
			GlobalColorManager.Instance.SetGlobalColor(assetCharacter, characterCreatorTag.GUID, swatch.GetColors(), side, playerIndex, actionID, assetCharacter.GUID, globalOrOverridenColors);
		}
		assetCharacter.IsSaveDirty = true;
		assetCharacter.Visual.Data.IsTextureDirty = true;
		UICharacterCreatorContextualList uICharacterCreatorContextualList = UI.GetOrNull<UICharacterCreator>(playerIndex).UICharacterCreatorContextualList;
		if (uICharacterCreatorContextualList != null)
		{
			uICharacterCreatorContextualList.ActiveCharacterCreatorGlobalSwatches.SwatchList.SelectedSwatchGUID = swatch.GUID;
		}
	}

	private void RandomizePreset(AssetCharacter assetCharacter, CharacterCreatorTag characterCreatorTag, int playerIndex)
	{
		Preset preset = Settings.Get<Preset>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		List<PresetItem> list = new List<PresetItem>();
		PresetItem[] presets = preset.Presets;
		foreach (PresetItem presetItem in presets)
		{
			if (characterCreatorTags.ItemHasAllRequiredTags(new ulong[1] { presetItem.CharacterCreatorTag }, new ulong[1] { characterCreatorTag.GUID }) && (_lastEquipedPreset == null || _lastEquipedPreset != presetItem))
			{
				list.Add(presetItem);
			}
		}
		int index = Random.Range(0, list.Count);
		PresetItem presetItem2 = list[index];
		PresetManager.Instance.ApplyPresetItem(presetItem2, assetCharacter, playerIndex);
		_lastEquipedPreset = presetItem2;
	}

	private Swatch PickRandomSwatch(ulong groupGUID, Swatch ignoredSwatch = null)
	{
		List<Swatch> list = new List<Swatch>();
		Swatch[] allSwatches = SwatchManager.SwatchSettings.AllSwatches;
		foreach (Swatch swatch in allSwatches)
		{
			if ((groupGUID == 0L || swatch.SwatchGroup == groupGUID) && (ignoredSwatch == null || swatch != ignoredSwatch))
			{
				list.Add(swatch);
			}
		}
		int index = Random.Range(0, list.Count);
		return list[index];
	}
}
