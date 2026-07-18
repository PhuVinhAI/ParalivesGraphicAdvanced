using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
	public static EquipmentManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public EquipmentItem GetEquipmentPieceByGUID(ulong equipmentGuid)
	{
		return Settings.Get<Equipment>()?.GetEquipmentByGUID(equipmentGuid);
	}

	public bool EquipmentHasMesh(ulong equipmentGuid)
	{
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGuid);
		if (equipmentPieceByGUID == null)
		{
			return false;
		}
		if (equipmentPieceByGUID.Meshes != null)
		{
			return equipmentPieceByGUID.Meshes.Length != 0;
		}
		return false;
	}

	public bool EquipmentIsStandalone(ulong equipmentGuid)
	{
		return GetEquipmentPieceByGUID(equipmentGuid)?.IsStandalone ?? false;
	}

	public bool EquipmentHasSkinTexture(ulong equipmentGuid)
	{
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGuid);
		if (equipmentPieceByGUID == null)
		{
			return false;
		}
		if (equipmentPieceByGUID.Textures != null)
		{
			return equipmentPieceByGUID.Textures.Length != 0;
		}
		return false;
	}

	public bool CanUnequip(ulong equipmentGUID)
	{
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGUID);
		if (equipmentPieceByGUID == null)
		{
			return true;
		}
		UlongAndGuid[] tags = equipmentPieceByGUID.Tags;
		foreach (UlongAndGuid ulongAndGuid in tags)
		{
			CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(ulongAndGuid);
			if (tagByGUID != null && tagByGUID.MustHaveOneEquiped)
			{
				return false;
			}
		}
		return true;
	}

	public ulong GetVariantGUID(AssetCharacter assetCharacter, ulong equipmentGUID, ulong decalSectionGUID)
	{
		if (assetCharacter == null)
		{
			return 0uL;
		}
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGUID);
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.DecalSectionGUID != decalSectionGUID)
			{
				continue;
			}
			if (item.EquipmentGUID == equipmentGUID)
			{
				return equipmentGUID;
			}
			if (equipmentPieceByGUID == null || equipmentPieceByGUID.EquipmentVariants == null)
			{
				continue;
			}
			UlongAndGuid[] equipmentVariants = equipmentPieceByGUID.EquipmentVariants;
			foreach (UlongAndGuid ulongAndGuid in equipmentVariants)
			{
				if (item.EquipmentGUID == ulongAndGuid)
				{
					return ulongAndGuid;
				}
			}
		}
		return 0uL;
	}

	public bool GetIsEquipped(AssetCharacter assetCharacter, ulong equipmentGUID, bool includeVariants = false, bool asSecondaryLayer = false)
	{
		if (assetCharacter == null)
		{
			return false;
		}
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGUID);
		if (equipmentPieceByGUID == null)
		{
			return false;
		}
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.EquipmentGUID == equipmentGUID)
			{
				if (asSecondaryLayer)
				{
					return item.IsEquippedAsASecondaryLayerOf != 0;
				}
				return true;
			}
			if (!includeVariants || equipmentPieceByGUID.EquipmentVariants == null)
			{
				continue;
			}
			UlongAndGuid[] equipmentVariants = equipmentPieceByGUID.EquipmentVariants;
			foreach (UlongAndGuid ulongAndGuid in equipmentVariants)
			{
				if (item.EquipmentGUID == ulongAndGuid)
				{
					if (asSecondaryLayer)
					{
						return item.IsEquippedAsASecondaryLayerOf != 0;
					}
					return true;
				}
			}
		}
		return false;
	}

	public bool GetIsEquippedOnSide(AssetCharacter assetCharacter, ulong equipmentGUID, BodySides side)
	{
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.EquipmentGUID == equipmentGUID && item.Side == side)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetIsEquippedInDecalSection(AssetCharacter assetCharacter, ulong equipmentGUID, ulong decalSectionGUID, bool includeVariants = false)
	{
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGUID);
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.DecalSectionGUID != decalSectionGUID)
			{
				continue;
			}
			if (item.EquipmentGUID == equipmentGUID)
			{
				return true;
			}
			if (!includeVariants || equipmentPieceByGUID.EquipmentVariants == null)
			{
				continue;
			}
			UlongAndGuid[] equipmentVariants = equipmentPieceByGUID.EquipmentVariants;
			foreach (UlongAndGuid ulongAndGuid in equipmentVariants)
			{
				if (item.EquipmentGUID == ulongAndGuid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public SaveDataCharacterEquipment GetSecondaryLayerEquipment(AssetCharacter character, ulong upperLayerGUID)
	{
		foreach (SaveDataCharacterEquipment item in character.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.IsEquippedAsASecondaryLayerOf == upperLayerGUID)
			{
				return item;
			}
		}
		return null;
	}

	public SaveDataCharacterEquipment GetEquippedEquipement(AssetCharacter character, ulong equipmentGUID, BodySides sideEquipped = BodySides.Unspecified, bool includeVariants = true)
	{
		if (character == null)
		{
			return null;
		}
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGUID);
		if (equipmentPieceByGUID == null)
		{
			return null;
		}
		foreach (SaveDataCharacterEquipment item in character.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.EquipmentGUID == equipmentGUID && item.Side == sideEquipped)
			{
				return item;
			}
			if (!includeVariants || equipmentPieceByGUID.EquipmentVariants == null)
			{
				continue;
			}
			UlongAndGuid[] equipmentVariants = equipmentPieceByGUID.EquipmentVariants;
			foreach (UlongAndGuid ulongAndGuid in equipmentVariants)
			{
				if (item.EquipmentGUID == ulongAndGuid && item.Side == sideEquipped)
				{
					return item;
				}
			}
		}
		return null;
	}

	public SaveDataCharacterEquipment GetEquippedInDecalSection(AssetCharacter character, ulong equipmentGUID, ulong decalSectionGUID, bool includeVariants = true)
	{
		EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGUID);
		foreach (SaveDataCharacterEquipment item in character.GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.DecalSectionGUID != decalSectionGUID)
			{
				continue;
			}
			if (item.EquipmentGUID == equipmentGUID)
			{
				return item;
			}
			if (!includeVariants || equipmentPieceByGUID.EquipmentVariants == null)
			{
				continue;
			}
			UlongAndGuid[] equipmentVariants = equipmentPieceByGUID.EquipmentVariants;
			foreach (UlongAndGuid ulongAndGuid in equipmentVariants)
			{
				if (item.EquipmentGUID == ulongAndGuid)
				{
					return item;
				}
			}
		}
		return null;
	}

	public void SetEquipments(AssetCharacter assetCharacter, List<SaveDataCharacterEquipment> equipmentToEquip)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		Equipment equipment = Settings.Get<Equipment>();
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		List<SaveDataCharacterEquipment> currentOutfitEquipment = currentCharacterModel.GetCurrentOutfitEquipment();
		currentCharacterModel.ToEquipForAllOutfits.Clear();
		currentOutfitEquipment.Clear();
		foreach (SaveDataCharacterEquipment item in equipmentToEquip)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(item.EquipmentGUID);
			if (equipmentByGUID == null || equipmentByGUID.Tags == null)
			{
				continue;
			}
			bool flag = true;
			UlongAndGuid[] tags = equipmentByGUID.Tags;
			foreach (UlongAndGuid ulongAndGuid in tags)
			{
				CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(ulongAndGuid);
				if (tagByGUID != null && !tagByGUID.IsEquippedPerOutfit)
				{
					flag = false;
					break;
				}
			}
			CleanOutfits(assetCharacter, item.EquipmentGUID, flag, toEquip: true);
			List<SaveDataCharacterEquipment> list = ((!flag) ? currentCharacterModel.ToEquipForAllOutfits : currentOutfitEquipment);
			list.Add(item);
		}
	}

	public (List<SaveDataCharacterEquipment>, List<SaveDataCharacterEquipment>) EquipOrUnequipEquipment(AssetCharacter assetCharacter, ulong equipmentGUID, bool toEquip, BodySides side, ulong decalSectionGUID = 0uL, Color[] overrideColors = null, ulong overridePatternGUID = 0uL, int maxLevelOfRecursion = -1, ulong isEquippedAsASecondaryLayerOf = 0uL, ulong overrideSecondaryEquipmentGUID = 0uL, Color[] overrideSecondaryEquipmentColors = null, ulong overrideSecondaryEquipmentPatternGUID = 0uL)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		Equipment equipment = Settings.Get<Equipment>();
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		List<SaveDataCharacterEquipment> currentOutfitEquipment = currentCharacterModel.GetCurrentOutfitEquipment();
		EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(equipmentGUID);
		if (equipmentByGUID == null)
		{
			return (null, null);
		}
		bool flag = true;
		UlongAndGuid[] tags = equipmentByGUID.Tags;
		foreach (UlongAndGuid ulongAndGuid in tags)
		{
			if (!characterCreatorTags.GetTagByGUID(ulongAndGuid).IsEquippedPerOutfit)
			{
				flag = false;
				break;
			}
		}
		CleanOutfits(assetCharacter, equipmentGUID, flag, toEquip);
		List<SaveDataCharacterEquipment> listToAffect = ((!flag) ? currentCharacterModel.ToEquipForAllOutfits : currentOutfitEquipment);
		return SetIsEquipped(assetCharacter, listToAffect, equipmentGUID, toEquip, side, decalSectionGUID, overrideColors, overridePatternGUID, maxLevelOfRecursion, isEquippedAsASecondaryLayerOf, overrideSecondaryEquipmentPatternGUID, overrideSecondaryEquipmentColors, overrideSecondaryEquipmentPatternGUID);
	}

	private void CleanOutfits(AssetCharacter character, ulong equipmentGUID, bool isEquippedPerOutfit, bool toEquip)
	{
		Equipment equipmentSettings = Settings.Get<Equipment>();
		CharacterCreatorTags creatorTagSettings = Settings.Get<CharacterCreatorTags>();
		SaveDataCharacterModel characterModel = character.GetCurrentCharacterModel();
		bool flag = false;
		if (isEquippedPerOutfit)
		{
			for (int num = characterModel.ToEquipForAllOutfits.Count - 1; num >= 0; num--)
			{
				SaveDataCharacterEquipment saveDataCharacterEquipment = characterModel.ToEquipForAllOutfits[num];
				if (saveDataCharacterEquipment.EquipmentGUID == equipmentGUID)
				{
					characterModel.ToEquipForAllOutfits.Remove(saveDataCharacterEquipment);
					foreach (SaveDataCharacterOutfit outfit in characterModel.Outfits)
					{
						if (toEquip)
						{
							outfit.Equipments.Add(saveDataCharacterEquipment);
						}
					}
					flag = true;
				}
			}
		}
		else
		{
			foreach (SaveDataCharacterOutfit outfit2 in characterModel.Outfits)
			{
				for (int num2 = outfit2.Equipments.Count - 1; num2 >= 0; num2--)
				{
					SaveDataCharacterEquipment saveDataCharacterEquipment2 = outfit2.Equipments[num2];
					if (saveDataCharacterEquipment2.EquipmentGUID == equipmentGUID)
					{
						EquipmentItem equipmentByGUID = equipmentSettings.GetEquipmentByGUID(equipmentGUID);
						bool equipOnlyOne = false;
						UlongAndGuid[] tags = equipmentByGUID.Tags;
						foreach (UlongAndGuid ulongAndGuid in tags)
						{
							if (!creatorTagSettings.GetTagByGUID(ulongAndGuid).CanOnlyEquipOneAtOnce)
							{
								equipOnlyOne = false;
								break;
							}
						}
						outfit2.Equipments.Remove(saveDataCharacterEquipment2);
						flag = true;
						if (!characterModel.ToEquipForAllOutfits.Contains(saveDataCharacterEquipment2) && toEquip && !CanOnlyEquipOnce(equipmentByGUID.Tags, equipOnlyOne))
						{
							characterModel.ToEquipForAllOutfits.Add(saveDataCharacterEquipment2);
						}
					}
				}
			}
		}
		if (flag)
		{
			SetEquipmentDirty(character, equipmentGUID);
		}
		bool CanOnlyEquipOnce(UlongAndGuid[] source, bool flag2)
		{
			foreach (SaveDataCharacterEquipment toEquipForAllOutfit in characterModel.ToEquipForAllOutfits)
			{
				UlongAndGuid[] tags2 = equipmentSettings.GetEquipmentByGUID(toEquipForAllOutfit.EquipmentGUID).Tags;
				foreach (UlongAndGuid ulongAndGuid2 in tags2)
				{
					if (source.Contains(ulongAndGuid2) && creatorTagSettings.GetTagByGUID(ulongAndGuid2).CanOnlyEquipOneAtOnce == flag2)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	private (List<SaveDataCharacterEquipment>, List<SaveDataCharacterEquipment>) SetIsEquipped(AssetCharacter assetCharacter, List<SaveDataCharacterEquipment> listToAffect, ulong equipmentGuid, bool toEquip, BodySides side, ulong decalSectionGUID = 0uL, Color[] overrideColors = null, ulong overridePatternGUID = 0uL, int maxLevelOfRecursion = -1, ulong isEquippedAsASecondaryLayerOf = 0uL, ulong overrideSecondaryEquipmentGUID = 0uL, Color[] overrideSecondaryEquipmentColors = null, ulong overrideSecondaryEquipmentPatternGUID = 0uL)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		Equipment equipment = Settings.Get<Equipment>();
		if (maxLevelOfRecursion == -1)
		{
			maxLevelOfRecursion = characterCreatorTags.MaxRecursiveLevelForUnequipAll;
		}
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
		List<SaveDataCharacterEquipment> list2 = new List<SaveDataCharacterEquipment>();
		assetCharacter.GetCurrentCharacterModel();
		bool flag = false;
		bool flag2 = false;
		UlongAndGuid[] secondaryPiecesOfEquipment = equipment.GetEquipmentByGUID(equipmentGuid).SecondaryPiecesOfEquipment;
		for (int num = listToAffect.Count - 1; num >= 0; num--)
		{
			SaveDataCharacterEquipment saveDataCharacterEquipment = listToAffect[num];
			if (saveDataCharacterEquipment.EquipmentGUID == equipmentGuid)
			{
				if (decalSectionGUID != 0L)
				{
					if (saveDataCharacterEquipment.DecalSectionGUID == decalSectionGUID)
					{
						if (isEquippedAsASecondaryLayerOf == saveDataCharacterEquipment.IsEquippedAsASecondaryLayerOf)
						{
							flag = true;
						}
						if (!toEquip)
						{
							list.Add(saveDataCharacterEquipment);
							listToAffect.RemoveAt(num);
							flag2 = true;
							break;
						}
					}
				}
				else if (saveDataCharacterEquipment.Side == side)
				{
					if (isEquippedAsASecondaryLayerOf == saveDataCharacterEquipment.IsEquippedAsASecondaryLayerOf)
					{
						flag = true;
					}
					if (!toEquip)
					{
						list.Add(saveDataCharacterEquipment);
						listToAffect.RemoveAt(num);
						flag2 = true;
						break;
					}
				}
			}
		}
		if (!toEquip && secondaryPiecesOfEquipment != null)
		{
			for (int num2 = listToAffect.Count - 1; num2 >= 0; num2--)
			{
				SaveDataCharacterEquipment saveDataCharacterEquipment2 = listToAffect[num2];
				if (saveDataCharacterEquipment2.IsEquippedAsASecondaryLayerOf == equipmentGuid)
				{
					list.Add(saveDataCharacterEquipment2);
					listToAffect.RemoveAt(num2);
					flag2 = true;
					break;
				}
			}
		}
		if (toEquip && !flag)
		{
			EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentGuid);
			bool flag3 = false;
			ulong patternGUID = 0uL;
			Color[] array = null;
			Swatch swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(equipmentPieceByGUID.DefaultSwatch);
			if (swatch == null && equipmentPieceByGUID.SwatchGroup != 0L)
			{
				swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(equipmentPieceByGUID.SwatchGroup);
			}
			if (swatch != null)
			{
				array = swatch.GetColors();
			}
			if (equipmentPieceByGUID.Textures != null)
			{
				Color[] array2 = new Color[equipmentPieceByGUID.Textures.Length];
				for (int i = 0; i < equipmentPieceByGUID.Textures.Length; i++)
				{
					EquipmentTexture equipmentTexture = equipmentPieceByGUID.Textures[i];
					if (equipmentTexture.AllowsPatterns)
					{
						flag3 = true;
					}
					array2[i] = equipmentTexture.Color;
				}
				if (swatch == null && equipmentPieceByGUID.Textures.Length != 0)
				{
					array = array2;
				}
				if (flag3 && swatch != null)
				{
					patternGUID = swatch.Pattern;
				}
			}
			if (overrideColors != null)
			{
				array = overrideColors;
			}
			if (flag3 && overridePatternGUID != 0L)
			{
				patternGUID = overridePatternGUID;
			}
			if (array == null)
			{
				array = SwatchManager.Instance.GetNullColors();
			}
			if (isEquippedAsASecondaryLayerOf != 0L)
			{
				for (int num3 = listToAffect.Count - 1; num3 >= 0; num3--)
				{
					SaveDataCharacterEquipment saveDataCharacterEquipment3 = listToAffect[num3];
					if (saveDataCharacterEquipment3.IsEquippedAsASecondaryLayerOf == isEquippedAsASecondaryLayerOf)
					{
						list.AddRange(EquipOrUnequipEquipment(assetCharacter, saveDataCharacterEquipment3.EquipmentGUID, toEquip: false, saveDataCharacterEquipment3.Side, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL).Item2);
					}
				}
			}
			else if (equipmentPieceByGUID.Tags != null)
			{
				UlongAndGuid[] tags = equipmentPieceByGUID.Tags;
				foreach (UlongAndGuid ulongAndGuid in tags)
				{
					if (!IsExclusiveTag(ulongAndGuid))
					{
						continue;
					}
					CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(ulongAndGuid);
					foreach (ulong item2 in GetHighestLevelTagsToUnequip(ulongAndGuid))
					{
						list.AddRange(UnequipAllByTagGUID(assetCharacter, side, item2, (!tagByGUID.CanOnlyEquipOneAtOnceConsiderParentTag) ? 1 : maxLevelOfRecursion, forceUnequip: true, equipmentGuid, null, 0uL));
					}
				}
			}
			float defaultOpacity = GetDefaultOpacity(assetCharacter, equipmentPieceByGUID);
			SaveDataCharacterEquipment item = new SaveDataCharacterEquipment
			{
				EquipmentGUID = equipmentGuid,
				Opacity = defaultOpacity,
				Colors = array,
				Side = side,
				PatternGUID = patternGUID,
				Position = equipmentPieceByGUID.GetDefaultPosition(decalSectionGUID),
				Rotation = equipmentPieceByGUID.GetDefaultRotation(decalSectionGUID),
				RealScale = equipmentPieceByGUID.GetDefaultScale(decalSectionGUID),
				Flip = equipmentPieceByGUID.GetDefaultFlip(decalSectionGUID),
				DecalSectionGUID = decalSectionGUID,
				IsEquippedAsASecondaryLayerOf = isEquippedAsASecondaryLayerOf,
				UsesAlternateZOrder = false
			};
			listToAffect.Add(item);
			list2.Add(item);
			MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.EquipmentWorn, new MemoryData
			{
				EquipmentGUID = equipmentGuid
			});
			if (secondaryPiecesOfEquipment != null && secondaryPiecesOfEquipment.Length != 0)
			{
				UlongAndGuid ulongAndGuid2 = secondaryPiecesOfEquipment[0];
				if (overrideSecondaryEquipmentGUID != 0L)
				{
					ulongAndGuid2 = overrideSecondaryEquipmentGUID;
				}
				list2.AddRange(EquipOrUnequipEquipment(assetCharacter, ulongAndGuid2, toEquip, side, 0uL, overrideSecondaryEquipmentColors, overrideSecondaryEquipmentPatternGUID, -1, equipmentGuid, 0uL, null, 0uL).Item1);
			}
			flag2 = true;
		}
		if (flag2)
		{
			SetEquipmentDirty(assetCharacter, equipmentGuid);
		}
		return (list2, list);
	}

	private float GetDefaultOpacity(AssetCharacter character, EquipmentItem equipmentPiece)
	{
		float result = (equipmentPiece.CanChangeOpacity ? equipmentPiece.DefaultOpacity : 1f);
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		if (equipmentPiece.CanChangeOpacity && equipmentPiece.Tags != null)
		{
			UlongAndGuid[] tags = equipmentPiece.Tags;
			foreach (UlongAndGuid ulongAndGuid in tags)
			{
				CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(ulongAndGuid);
				if (tagByGUID.DefaultOpacityOverrideBasedOnSkinColor)
				{
					Color.RGBToHSV(GetSkinColorForDefaultOpacityOfEquipments(character), out var _, out var _, out var V);
					return math.remap(0f, 1f, tagByGUID.DefaultOpacityOverrideForDarkSkinTone, tagByGUID.DefaultOpacityOverrideForPaleSkinTone, V);
				}
			}
		}
		return result;
	}

	private Color GetSkinColorForDefaultOpacityOfEquipments(AssetCharacter character)
	{
		Equipment equipment = Settings.Get<Equipment>();
		Color white = Color.white;
		foreach (SaveDataCharacterGlobalColor globalColor in character.Visual.Data.GlobalColors)
		{
			if (globalColor.Tag == equipment.SkinTagForDefaultOpacityOverrideCaculation)
			{
				return globalColor.Colors[0];
			}
		}
		return white;
	}

	public List<ulong> GetHighestLevelTagsToUnequip(ulong tag)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		List<ulong> list = new List<ulong>();
		ulong num = tag;
		bool flag = false;
		do
		{
			CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(num);
			if (tagByGUID == null)
			{
				continue;
			}
			if (tagByGUID.CanOnlyEquipOneAtOnceConsiderParentTag)
			{
				ulong parent = characterCreatorTags.GetParent(num);
				if (parent != 0L)
				{
					if (characterCreatorTags.GetTagByGUID(parent).CanOnlyEquipOneAtOnce)
					{
						num = parent;
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		while (!flag);
		list.Add(num);
		CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(num);
		if (tagByGUID2.CanOnlyEquipOneAtOnceExtraDependencies != null)
		{
			UlongAndGuid[] canOnlyEquipOneAtOnceExtraDependencies = tagByGUID2.CanOnlyEquipOneAtOnceExtraDependencies;
			foreach (UlongAndGuid ulongAndGuid in canOnlyEquipOneAtOnceExtraDependencies)
			{
				list.Add(ulongAndGuid);
			}
		}
		return list;
	}

	public bool ProcessCharacterRequirement(ulong characterGUID, EquipmentItem equipment, CharacterCreatorTags tagSettings, CharacterRequirements requirementSettings)
	{
		if (equipment.OverrideCharacterRequirementTag && equipment.CharacterRequirements != null)
		{
			UlongAndGuid[] characterRequirements = equipment.CharacterRequirements;
			foreach (UlongAndGuid ulongAndGuid in characterRequirements)
			{
				CharacterRequirement characterRequirementByGUID = requirementSettings.GetCharacterRequirementByGUID(ulongAndGuid);
				if (characterRequirementByGUID != null && !ContextEvaluationManager.Instance.Evaluate(characterRequirementByGUID.ContextRequirements, new ContextData
				{
					CharacterGUID = characterGUID
				}))
				{
					return false;
				}
			}
		}
		else
		{
			UlongAndGuid[] characterRequirements = equipment.Tags;
			foreach (UlongAndGuid ulongAndGuid2 in characterRequirements)
			{
				CharacterCreatorTag tagByGUID = tagSettings.GetTagByGUID(ulongAndGuid2);
				if (tagByGUID == null)
				{
					continue;
				}
				tagByGUID = GetMostParentWithCharacterRequirement(tagByGUID, tagSettings);
				if (tagByGUID == null)
				{
					continue;
				}
				UlongAndGuid[] characterRequirements2 = tagByGUID.CharacterRequirements;
				foreach (UlongAndGuid ulongAndGuid3 in characterRequirements2)
				{
					CharacterRequirement characterRequirementByGUID2 = requirementSettings.GetCharacterRequirementByGUID(ulongAndGuid3);
					if (characterRequirementByGUID2 != null && !ContextEvaluationManager.Instance.Evaluate(characterRequirementByGUID2.ContextRequirements, new ContextData
					{
						CharacterGUID = characterGUID
					}))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public bool ProcessRequirementForAutoEquipItems(ulong characterGUID, EquipmentItem equipment, CharacterCreatorTags tagSettings, CharacterRequirements requirementSettings)
	{
		if (equipment.AutoEquipCharacterRequirement != 0L)
		{
			CharacterRequirement characterRequirementByGUID = requirementSettings.GetCharacterRequirementByGUID(equipment.AutoEquipCharacterRequirement);
			if (characterRequirementByGUID != null && !ContextEvaluationManager.Instance.Evaluate(characterRequirementByGUID.ContextRequirements, new ContextData
			{
				CharacterGUID = characterGUID
			}))
			{
				return false;
			}
		}
		if (equipment.AutoEquipContextRequirement != null && equipment.AutoEquipContextRequirement.Type != ContextRequirementType.Undefined && !ContextEvaluationManager.Instance.Evaluate(equipment.AutoEquipContextRequirement, new ContextData
		{
			CharacterGUID = characterGUID
		}))
		{
			return false;
		}
		return true;
	}

	private UlongAndGuid[] GetTagsHiddenByStatusEffects(AssetCharacter character)
	{
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum == null || !statusEffectSaveDatum.Active)
			{
				continue;
			}
			StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID == null || statusEffectByGUID.Effects == null || statusEffectByGUID.Effects.Length == 0)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffectByGUID.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.HideEquipmentWithTags)
				{
					return statusEffectEffect.TagsToHide;
				}
			}
		}
		return null;
	}

	private CharacterCreatorTag GetMostParentWithCharacterRequirement(CharacterCreatorTag tag, CharacterCreatorTags tagSettings)
	{
		if (tag.CharacterRequirements != null && tag.CharacterRequirements.Length != 0)
		{
			return tag;
		}
		CharacterCreatorTag tagByGUID = tagSettings.GetTagByGUID(tagSettings.GetParent(tag.GUID));
		if (tagByGUID != null)
		{
			return GetMostParentWithCharacterRequirement(tagByGUID, tagSettings);
		}
		return null;
	}

	public void GetAllVisibleChildren(ulong tagGUID, ref List<ulong> listOfTags, int maxLevelOfRecursion, bool ignoreAlwaysVisibile = false)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(tagGUID);
		if ((!ignoreAlwaysVisibile && (tagByGUID == null || tagByGUID.AlwaysVisible)) || maxLevelOfRecursion <= 0)
		{
			return;
		}
		listOfTags.Add(tagGUID);
		CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(tagGUID);
		if (tagByGUID2 != null && tagByGUID2.ChildrenTagsInCharacterCreatorUI != null)
		{
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID2.ChildrenTagsInCharacterCreatorUI;
			foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
			{
				GetAllVisibleChildren(ulongAndGuid, ref listOfTags, maxLevelOfRecursion - 1, ignoreAlwaysVisibile);
			}
		}
	}

	public List<ulong> FindTagsToHide(AssetCharacter character)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		List<ulong> list = new List<ulong>();
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
		if (character.Visual.Data.ForThumbnail)
		{
			return list;
		}
		if (player.State != GameStates.CharacterCreator)
		{
			UlongAndGuid[] tagsHiddenByStatusEffects = GetTagsHiddenByStatusEffects(character);
			if (tagsHiddenByStatusEffects != null)
			{
				list.AddRange(tagsHiddenByStatusEffects.GetEnumerable());
			}
		}
		if (player.State != GameStates.CharacterCreator || player.CharacterCreatorCurrentTagGUIDs == null)
		{
			return list;
		}
		if (hybridPlayer.CharacterVisualInEdition.CharacterGUID != character.GUID)
		{
			return list;
		}
		ulong[] characterCreatorCurrentTagGUIDs = player.CharacterCreatorCurrentTagGUIDs;
		foreach (ulong guid in characterCreatorCurrentTagGUIDs)
		{
			CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(guid);
			if (tagByGUID.HideOtherEquipmentsWhenOpened != null && tagByGUID.HideOtherEquipmentsWhenOpened.Length != 0)
			{
				list.AddRange(tagByGUID.HideOtherEquipmentsWhenOpened.GetEnumerable());
			}
		}
		CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(player.CharacterCreatorTags[0]);
		if (tagByGUID2 != null && tagByGUID2.HideOtherEquipmentsWhenOpened != null && tagByGUID2.HideOtherEquipmentsWhenOpened.Length != 0)
		{
			list.AddRange(tagByGUID2.HideOtherEquipmentsWhenOpened.GetEnumerable());
		}
		return list;
	}

	public bool IsEquipmentMismatched(ulong equipmentGUID, AssetCharacter assetCharacter)
	{
		bool isEquippedOnSide = GetIsEquippedOnSide(assetCharacter, equipmentGUID, BodySides.Left);
		bool isEquippedOnSide2 = GetIsEquippedOnSide(assetCharacter, equipmentGUID, BodySides.Right);
		SaveDataCharacterEquipment equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGUID, BodySides.Left);
		SaveDataCharacterEquipment equippedEquipement2 = GetEquippedEquipement(assetCharacter, equipmentGUID, BodySides.Right);
		bool flag = isEquippedOnSide != isEquippedOnSide2;
		if (!flag && isEquippedOnSide)
		{
			flag = equippedEquipement.Opacity != equippedEquipement2.Opacity || SwatchManager.Instance.CompareColors(equippedEquipement.Colors, equippedEquipement2.Colors) || equippedEquipement.PatternGUID != equippedEquipement2.PatternGUID;
		}
		return flag;
	}

	public void CopyEquipmentData(SaveDataCharacterEquipment from, SaveDataCharacterEquipment to)
	{
		if (from != null && to != null)
		{
			to.Colors = from.Colors.Copy();
			to.Opacity = from.Opacity;
			to.PatternGUID = from.PatternGUID;
		}
	}

	public void MakeEquipmentAssymetrical(SaveDataCharacterEquipment oldEquipment, AssetCharacter assetCharacter, ulong equipmentGUID)
	{
		EquipOrUnequipEquipment(assetCharacter, equipmentGUID, toEquip: false, BodySides.Unspecified, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
		EquipOrUnequipEquipment(assetCharacter, equipmentGUID, toEquip: true, BodySides.Left, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
		EquipOrUnequipEquipment(assetCharacter, equipmentGUID, toEquip: true, BodySides.Right, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
		SaveDataCharacterEquipment equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGUID, BodySides.Left);
		SaveDataCharacterEquipment equippedEquipement2 = GetEquippedEquipement(assetCharacter, equipmentGUID, BodySides.Right);
		CopyEquipmentData(oldEquipment, equippedEquipement);
		CopyEquipmentData(oldEquipment, equippedEquipement2);
	}

	public void MakeEquipmentSymmetrical(SaveDataCharacterEquipment oldLeftEquipment, SaveDataCharacterEquipment oldRightEquipment, AssetCharacter assetCharacter, ulong equipmentGUID)
	{
		if (oldLeftEquipment != null)
		{
			EquipOrUnequipEquipment(assetCharacter, equipmentGUID, toEquip: false, BodySides.Left, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
		}
		if (oldRightEquipment != null)
		{
			EquipOrUnequipEquipment(assetCharacter, equipmentGUID, toEquip: false, BodySides.Right, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
		}
		EquipOrUnequipEquipment(assetCharacter, equipmentGUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
		SaveDataCharacterEquipment equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGUID);
		if (oldLeftEquipment == null)
		{
			CopyEquipmentData(oldRightEquipment, equippedEquipement);
		}
		else
		{
			CopyEquipmentData(oldLeftEquipment, equippedEquipement);
		}
	}

	public void SetEquipmentDirty(AssetCharacter assetCharacter, ulong equipmentGuid)
	{
		assetCharacter.IsSaveDirty = true;
		if (EquipmentHasMesh(equipmentGuid))
		{
			assetCharacter.Visual.Data.IsAutoEquipedDirty = true;
			assetCharacter.Visual.Data.IsMeshCompositionDirty = true;
		}
		if (EquipmentIsStandalone(equipmentGuid))
		{
			assetCharacter.Visual.Data.IsStandaloneItemsDirty = true;
		}
		assetCharacter.Visual.Data.IsTextureDirty = true;
		ComputeCharacterYOffset(assetCharacter);
	}

	public void ComputeCharacterYOffset(AssetCharacter assetCharacter)
	{
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		List<SaveDataCharacterEquipment> currentEquipment = currentCharacterModel.CurrentEquipment;
		Equipment equipment = Settings.Get<Equipment>();
		float num = 0f;
		foreach (SaveDataCharacterEquipment item in currentEquipment)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(item.EquipmentGUID);
			if (equipmentByGUID != null)
			{
				CharacterYOffset characterYOffsetByGUID = equipment.GetCharacterYOffsetByGUID(equipmentByGUID.CharacterYOffset);
				if (characterYOffsetByGUID != null && characterYOffsetByGUID.Value > num)
				{
					num = characterYOffsetByGUID.Value;
				}
			}
		}
		assetCharacter.Visual.Data.CharacterYOffset = num;
	}

	public List<SaveDataCharacterEquipment> UnequipAllByTagGUID(AssetCharacter assetCharacter, BodySides side, ulong tagGUID, int maxLevelOfRecursion, bool forceUnequip, ulong equipmentGUIDToIgnore = 0uL, List<SaveDataCharacterEquipment> unequippedItems = null, ulong inDecalSectionGUID = 0uL)
	{
		if (unequippedItems == null)
		{
			unequippedItems = new List<SaveDataCharacterEquipment>();
		}
		if (maxLevelOfRecursion <= 0)
		{
			return unequippedItems;
		}
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(tagGUID);
		if (tagByGUID.ChildrenTagsInCharacterCreatorUI != null)
		{
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID.ChildrenTagsInCharacterCreatorUI;
			foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
			{
				unequippedItems.AddRange(UnequipAllByTagGUID(assetCharacter, side, ulongAndGuid, maxLevelOfRecursion - 1, forceUnequip, 0uL, null, inDecalSectionGUID));
			}
		}
		List<SaveDataCharacterEquipment> currentEquipment = assetCharacter.GetCurrentCharacterModel().CurrentEquipment;
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
		foreach (SaveDataCharacterEquipment item in currentEquipment)
		{
			EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID == null || (equipmentGUIDToIgnore != 0L && equipmentPieceByGUID.GUID == equipmentGUIDToIgnore) || item.Side != side || (equipmentPieceByGUID.IsDecal && inDecalSectionGUID != 0L && inDecalSectionGUID != item.DecalSectionGUID) || equipmentPieceByGUID.Tags == null)
			{
				continue;
			}
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = equipmentPieceByGUID.Tags;
			for (int i = 0; i < childrenTagsInCharacterCreatorUI.Length; i++)
			{
				if (childrenTagsInCharacterCreatorUI[i] == tagGUID && (forceUnequip || (!forceUnequip && CanUnequip(item.EquipmentGUID))))
				{
					list.Add(item);
				}
			}
		}
		foreach (SaveDataCharacterEquipment item2 in list)
		{
			unequippedItems.Add(item2);
			EquipOrUnequipEquipment(assetCharacter, item2.EquipmentGUID, toEquip: false, item2.Side, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
		}
		return unequippedItems;
	}

	public bool IsAnyEquippedByTagGUID(AssetCharacter assetCharacter, ulong tagGUID, int maxLevelOfRecursion, bool forceUnequip = false)
	{
		if (maxLevelOfRecursion <= 0)
		{
			return false;
		}
		CharacterCreatorTag[] tags = Settings.Get<CharacterCreatorTags>().Tags;
		foreach (CharacterCreatorTag characterCreatorTag in tags)
		{
			if (characterCreatorTag.GUID != tagGUID || characterCreatorTag.ChildrenTagsInCharacterCreatorUI == null)
			{
				continue;
			}
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = characterCreatorTag.ChildrenTagsInCharacterCreatorUI;
			foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
			{
				if (IsAnyEquippedByTagGUID(assetCharacter, ulongAndGuid, maxLevelOfRecursion - 1, forceUnequip))
				{
					return true;
				}
			}
		}
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID == null || equipmentPieceByGUID.Tags == null)
			{
				continue;
			}
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = equipmentPieceByGUID.Tags;
			for (int i = 0; i < childrenTagsInCharacterCreatorUI.Length; i++)
			{
				if (childrenTagsInCharacterCreatorUI[i] == tagGUID && (forceUnequip || (!forceUnequip && CanUnequip(item.EquipmentGUID))))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsAnyEquippedByGeneticsTagGUID(AssetCharacter assetCharacter, ulong geneticsTag)
	{
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID != null && equipmentPieceByGUID.GeneticsTags != null && equipmentPieceByGUID.GeneticsTags.Contains(geneticsTag))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsExclusiveTag(ulong tagGUID)
	{
		return Settings.Get<CharacterCreatorTags>().GetTagByGUID(tagGUID)?.CanOnlyEquipOneAtOnce ?? false;
	}

	public bool EquipmentPieceHasTag(EquipmentItem equipmentPiece, ulong wantedTag)
	{
		UlongAndGuid[] tags = equipmentPiece.Tags;
		for (int i = 0; i < tags.Length; i++)
		{
			if (tags[i] == wantedTag)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanChangeToAlternateZOrder(AssetCharacter assetCharacter, ulong alternateZorder)
	{
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			ulong equipmentGUID = item.EquipmentGUID;
			EquipmentItem equipmentPieceByGUID = Instance.GetEquipmentPieceByGUID(equipmentGUID);
			if (equipmentPieceByGUID == null || equipmentPieceByGUID.CompatibleWithAlternateZOrders == null)
			{
				continue;
			}
			UlongAndGuid[] compatibleWithAlternateZOrders = equipmentPieceByGUID.CompatibleWithAlternateZOrders;
			for (int i = 0; i < compatibleWithAlternateZOrders.Length; i++)
			{
				if (compatibleWithAlternateZOrders[i] == alternateZorder)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SetCharacterTextureDirtyBasedOnTextureConditions(AssetCharacter assetCharacter, ulong deformationSliderGUID)
	{
		if (assetCharacter.Visual.Data.IsTextureDirty)
		{
			return;
		}
		bool flag = false;
		foreach (SaveDataCharacterEquipment item in assetCharacter.GetCurrentCharacterModel().CurrentEquipment)
		{
			ulong equipmentGUID = item.EquipmentGUID;
			EquipmentItem equipmentPieceByGUID = Instance.GetEquipmentPieceByGUID(equipmentGUID);
			if (equipmentPieceByGUID == null || equipmentPieceByGUID.Textures == null)
			{
				continue;
			}
			EquipmentTexture[] textures = equipmentPieceByGUID.Textures;
			foreach (EquipmentTexture equipmentTexture in textures)
			{
				if (equipmentTexture.TextureCondition != 0L && Settings.Get<Equipment>().GetTextureConditionByGUID(equipmentTexture.TextureCondition).Deformation == deformationSliderGUID)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		assetCharacter.Visual.Data.IsTextureDirty = flag;
	}

	public void SetCharacterTextureDirtyBasedOnModifiedDeformationSlider(AssetCharacter character, AssetCharacterVisual visual, ulong deformationSliderGUID)
	{
		if (visual.Data.IsTextureDirty)
		{
			return;
		}
		Equipment equipment = Settings.Get<Equipment>();
		bool flag = false;
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem.CharacterModelGUID == character.Data.CurrentCharacterModelGUID && equipmentItem.Textures != null && equipmentItem.Textures.Length != 0 && equipmentItem.AutoEquipBasedOnSliderGroups != null && equipmentItem.AutoEquipBasedOnSliderGroups.Length != 0)
			{
				AutoEquipSliderLogicGroup[] autoEquipBasedOnSliderGroups = equipmentItem.AutoEquipBasedOnSliderGroups;
				foreach (AutoEquipSliderLogicGroup autoEquipSliderLogicGroup in autoEquipBasedOnSliderGroups)
				{
					if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length != 0)
					{
						AutoEquipSliderLogic[] autoEquipBasedOnSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnSlider;
						for (int k = 0; k < autoEquipBasedOnSlider.Length; k++)
						{
							if (autoEquipBasedOnSlider[k].Slider == deformationSliderGUID)
							{
								flag = true;
								break;
							}
						}
					}
					if (flag || autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider == null || autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length == 0)
					{
						continue;
					}
					AutoEquipSliderDeltaLogic[] autoEquipBasedOnDeltaSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider;
					foreach (AutoEquipSliderDeltaLogic autoEquipSliderDeltaLogic in autoEquipBasedOnDeltaSlider)
					{
						if (autoEquipSliderDeltaLogic.Slider1 == deformationSliderGUID || autoEquipSliderDeltaLogic.Slider2 == deformationSliderGUID)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		visual.Data.IsTextureDirty = flag;
	}

	public void PruneEquipmentList(AssetCharacter character, ref List<SaveDataCharacterEquipment> equipmentList, List<ulong> tagsToPrune, bool ignoreAlwaysVisible = false)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements requirementSettings = Settings.Get<CharacterRequirements>();
		Settings.Get<Equipment>();
		List<ulong> listOfTags = new List<ulong>();
		foreach (ulong item in tagsToPrune)
		{
			GetAllVisibleChildren(item, ref listOfTags, characterCreatorTags.MaxRecursiveLevelForUnequipAll, ignoreAlwaysVisible);
		}
		for (int num = equipmentList.Count - 1; num >= 0; num--)
		{
			EquipmentItem equipmentPieceByGUID = GetEquipmentPieceByGUID(equipmentList[num].EquipmentGUID);
			if (equipmentPieceByGUID != null && equipmentPieceByGUID.Tags != null && (listOfTags.Intersect(equipmentPieceByGUID.Tags.GetEnumerable()).Count() > 0 || !ProcessCharacterRequirement(character.GUID, equipmentPieceByGUID, characterCreatorTags, requirementSettings)))
			{
				equipmentList.RemoveAt(num);
			}
		}
	}

	public bool GetIsEquippedAsymmetrical(AssetCharacter assetCharacter, ulong equipmentGID, bool isEquipped, UICharacterCreatorContextualListHeader UICharacterCreatorAsymmetricalEquipments)
	{
		bool flag = GetIsEquippedOnSide(assetCharacter, equipmentGID, BodySides.Left);
		bool flag2 = GetIsEquippedOnSide(assetCharacter, equipmentGID, BodySides.Right);
		SaveDataCharacterEquipment equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Left);
		SaveDataCharacterEquipment equippedEquipement2 = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Right);
		if (isEquipped)
		{
			SaveDataCharacterEquipment equippedEquipement3 = GetEquippedEquipement(assetCharacter, equipmentGID);
			if (equippedEquipement3 != null)
			{
				MakeEquipmentAssymetrical(equippedEquipement3, assetCharacter, equipmentGID);
				flag = true;
				flag2 = true;
				equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Left);
				equippedEquipement2 = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Right);
			}
		}
		bool flag3 = IsEquipmentMismatched(equipmentGID, assetCharacter);
		if (UICharacterCreatorAsymmetricalEquipments.IsBoth && flag3)
		{
			if (UICharacterCreatorAsymmetricalEquipments.IsPreviousLeft)
			{
				EquipOrUnequipEquipment(assetCharacter, equipmentGID, flag, BodySides.Left, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
				EquipOrUnequipEquipment(assetCharacter, equipmentGID, flag, BodySides.Right, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
				if (flag)
				{
					equippedEquipement2 = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Right);
					CopyEquipmentData(equippedEquipement, equippedEquipement2);
				}
			}
			else
			{
				EquipOrUnequipEquipment(assetCharacter, equipmentGID, flag2, BodySides.Left, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
				EquipOrUnequipEquipment(assetCharacter, equipmentGID, flag2, BodySides.Right, 0uL, null, 0uL, 1, 0uL, 0uL, null, 0uL);
				if (flag2)
				{
					equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Left);
					CopyEquipmentData(equippedEquipement2, equippedEquipement);
				}
			}
			SetEquipmentDirty(assetCharacter, equipmentGID);
		}
		if (UICharacterCreatorAsymmetricalEquipments.IsBoth)
		{
			return GetIsEquipped(assetCharacter, equipmentGID);
		}
		if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
		{
			return GetIsEquippedOnSide(assetCharacter, equipmentGID, BodySides.Left);
		}
		if (UICharacterCreatorAsymmetricalEquipments.IsRightLimb)
		{
			return GetIsEquippedOnSide(assetCharacter, equipmentGID, BodySides.Right);
		}
		return isEquipped;
	}

	public void UpdateEquipmentToBeNonAsymmetrical(AssetCharacter assetCharacter, ulong equipmentGID)
	{
		SaveDataCharacterEquipment equippedEquipement = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Left);
		SaveDataCharacterEquipment equippedEquipement2 = GetEquippedEquipement(assetCharacter, equipmentGID, BodySides.Right);
		if (equippedEquipement2 != null || equippedEquipement != null)
		{
			MakeEquipmentSymmetrical(equippedEquipement, equippedEquipement2, assetCharacter, equipmentGID);
		}
	}

	public List<EquipmentItem> GetAvailableEquipment(AssetCharacter assetCharacter, CharacterCreatorTag characterCreatorTag = null)
	{
		Equipment equipment = Settings.Get<Equipment>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements requirementSettings = Settings.Get<CharacterRequirements>();
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		List<EquipmentItem> list = new List<EquipmentItem>();
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (!equipmentItem.VisibleInCatalog || equipmentItem.CharacterModelGUID != currentCharacterModel.CharacterModelGUID)
			{
				continue;
			}
			if (equipmentItem.Tags == null)
			{
				Debug.LogWarning("Equipment " + equipmentItem.DisplayName + " shown in catalogue but has no tags");
			}
			else
			{
				if (!ProcessCharacterRequirement(assetCharacter.GUID, equipmentItem, characterCreatorTags, requirementSettings))
				{
					continue;
				}
				if (characterCreatorTag != null)
				{
					if (characterCreatorTag.ShowChildCategoryItems)
					{
						if (equipmentItem.Tags != null && equipmentItem.Tags.Length != 0 && !characterCreatorTags.IsTagOrChildOfRequiredTag(equipmentItem.Tags[0], characterCreatorTag.GUID))
						{
							continue;
						}
					}
					else if (!characterCreatorTags.ItemHasAllRequiredTags(equipmentItem.Tags.ToUlongArray(), new ulong[1] { characterCreatorTag.GUID }))
					{
						continue;
					}
				}
				list.Add(equipmentItem);
			}
		}
		return list;
	}

	public IEnumerator GenerateAllThumbnails(bool force, EquipmentItem[] EquipmentItems)
	{
		int totalThumbnails = 0;
		int currentThumbnails = 0;
		PresetItem[] presets = Settings.Get<Preset>().Presets;
		PresetItem[] array = presets;
		foreach (PresetItem presetItem in array)
		{
			if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetPresetThumbnailPath(presetItem.GUID)))
			{
				totalThumbnails++;
			}
		}
		foreach (EquipmentItem equipmentItem in EquipmentItems)
		{
			if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetEquipmentThumbnailPath(equipmentItem.GUID)))
			{
				totalThumbnails++;
			}
			ulong swatchGroup = equipmentItem.SwatchGroup;
			ulong num = GetGlobalSwatch(equipmentItem);
			if (num != 0L)
			{
				swatchGroup = Settings.Get<CharacterCreatorTags>().GetTagByGUID(num).SwatchGroup;
			}
			if (num != 0L)
			{
				foreach (Swatch item in SwatchManager.Instance.GetAllSwatchesForGroup(swatchGroup))
				{
					_ = item;
					if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetEquipmentThumbnailPath(equipmentItem.GUID)))
					{
						totalThumbnails++;
					}
				}
			}
			else
			{
				totalThumbnails++;
			}
		}
		foreach (EquipmentItem equipmentItem2 in EquipmentItems)
		{
			ulong num2 = GetGlobalSwatch(equipmentItem2);
			if (num2 != 0L)
			{
				ulong swatchGroup2 = Settings.Get<CharacterCreatorTags>().GetTagByGUID(num2).SwatchGroup;
				foreach (Swatch item2 in SwatchManager.Instance.GetAllSwatchesForGroup(swatchGroup2))
				{
					if ((force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetEquipmentThumbnailPath(equipmentItem2.GUID))) && CharacterThumbnailManager.Instance.CreateRequest(0uL, equipmentItem2.GUID, 0uL, 0uL, ThumbnailsPlus, item2.GetColors(), item2.Pattern, 0uL, 0uL, writeOnDisk: true, null, 0uL, num2, item2.GetColors()) == null)
					{
						ErrorPlus();
					}
				}
			}
			else
			{
				ulong swatchGroup3 = equipmentItem2.SwatchGroup;
				Swatch swatch = SwatchManager.Instance.GetSwatchForObject(equipmentItem2.SwatchGroup, equipmentItem2.DefaultSwatch);
				if (swatch == null)
				{
					swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(swatchGroup3);
				}
				if ((force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetEquipmentThumbnailPath(equipmentItem2.GUID))) && CharacterThumbnailManager.Instance.CreateRequest(0uL, equipmentItem2.GUID, 0uL, 0uL, ThumbnailsPlus, swatch.GetColors(), swatch.Pattern, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL) == null)
				{
					ErrorPlus();
				}
			}
			while (CharacterThumbnailManager.Instance.HasRequests)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		PresetItem[] array2 = presets;
		foreach (PresetItem presetItem2 in array2)
		{
			if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetPresetThumbnailPath(presetItem2.GUID)))
			{
				CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(presetItem2.CharacterCreatorTag);
				Color[] overrideGlobalColors = new Color[0];
				ulong overrideGlobalColorTag = 0uL;
				if (tagByGUID != null && tagByGUID.ColorThumbnailWithSkinTone && presetItem2.SwatchToApply != 0L)
				{
					overrideGlobalColorTag = ((tagByGUID.GlobalColorReferenceOverride == 0L) ? tagByGUID.GUID : tagByGUID.GlobalColorReferenceOverride);
					Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(presetItem2.SwatchToApply);
					if (swatchByGUID != null)
					{
						overrideGlobalColors = swatchByGUID.GetColors();
					}
				}
				if (CharacterThumbnailManager.Instance.CreateRequest(0uL, 0uL, presetItem2.GUID, 0uL, ThumbnailsPlus, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, overrideGlobalColorTag, overrideGlobalColors) == null)
				{
					ErrorPlus();
				}
			}
			while (CharacterThumbnailManager.Instance.HasRequests)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		void ErrorPlus()
		{
			totalThumbnails--;
			Debug.Log(currentThumbnails + "/" + totalThumbnails + " thumbnails regenerated");
		}
		static ulong GetGlobalSwatch(EquipmentItem equipment)
		{
			if (equipment.Textures == null || equipment.Textures.Length == 0)
			{
				return 0uL;
			}
			EquipmentTexture[] textures = equipment.Textures;
			foreach (EquipmentTexture equipmentTexture in textures)
			{
				if (equipmentTexture.GlobalColor != 0L)
				{
					return equipmentTexture.GlobalColor;
				}
			}
			return 0uL;
		}
		void ThumbnailsPlus(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
		{
			currentThumbnails++;
			Debug.Log(currentThumbnails + "/" + totalThumbnails + " thumbnails regenerated");
		}
	}
}
