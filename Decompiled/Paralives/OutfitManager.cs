using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OutfitManager
{
	private static readonly Lazy<OutfitManager> lazy = new Lazy<OutfitManager>(() => new OutfitManager());

	public static OutfitManager Instance => lazy.Value;

	public ulong SaveOutfitAsPremade(SaveDataCharacterOutfit outfit, string name, int price = 0)
	{
		AssetMod myPremadeOutfitsMod = ModManager.Instance.MyPremadeOutfitsMod;
		string text = "";
		string folderPath = myPremadeOutfitsMod.FilePath + "/" + text;
		AssetOutfit assetOutfit = (AssetOutfit)AssetManager.Instance.CreateNewAssetFile(folderPath, "outfit", myPremadeOutfitsMod.GUID, name, 0uL);
		assetOutfit.OutfitName = name;
		assetOutfit.SellPrice = price;
		assetOutfit.Data.OutfitLifeStage = outfit.OutfitLifeStage;
		assetOutfit.Data.OutfitType = outfit.OutfitType;
		assetOutfit.Data.Equipments = outfit.Equipments.Copy();
		assetOutfit.IsSaveDirty = true;
		assetOutfit.TriggerSave();
		AssetManager.Instance.WriteMetaFile(assetOutfit);
		return assetOutfit.GUID;
	}

	public AssetOutfit GetPremadeOutfitByGUID(ulong outfitGUID)
	{
		return (AssetOutfit)AssetManager.Instance.GetAsset(outfitGUID);
	}

	public void EquipPremadeOutfit(AssetCharacter character, ulong outfitGUID)
	{
		AssetOutfit premadeOutfitByGUID = GetPremadeOutfitByGUID(outfitGUID);
		if (premadeOutfitByGUID == null)
		{
			return;
		}
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		SaveDataCharacterOutfit saveDataCharacterOutfit = new SaveDataCharacterOutfit
		{
			GUID = premadeOutfitByGUID.GUID,
			OutfitLifeStage = premadeOutfitByGUID.Data.OutfitLifeStage,
			OutfitType = premadeOutfitByGUID.Data.OutfitType,
			Equipments = premadeOutfitByGUID.Data.Equipments.Copy()
		};
		List<SaveDataCharacterEquipment> list = GetCurrentOutfit(character).Equipments.Copy();
		PurgeEquipmentListOfIgnorePerOutfitType(list);
		foreach (SaveDataCharacterEquipment item in list)
		{
			saveDataCharacterOutfit.Equipments.Add(item);
		}
		currentCharacterModel.Outfits.Add(saveDataCharacterOutfit);
		ChangeCurrentOutfit(character, premadeOutfitByGUID.GUID);
	}

	public void EquipEquipmentsFromOutfit(AssetCharacter character, ulong outfitGUID)
	{
		AssetOutfit premadeOutfitByGUID = GetPremadeOutfitByGUID(outfitGUID);
		if (premadeOutfitByGUID == null)
		{
			return;
		}
		character.GetCurrentCharacterModel();
		SaveDataCharacterOutfit currentOutfit = GetCurrentOutfit(character);
		Equipment equipment = Settings.Get<Equipment>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		EquipmentManager instance = EquipmentManager.Instance;
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
		foreach (SaveDataCharacterEquipment equipment2 in premadeOutfitByGUID.Data.Equipments)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(equipment2.EquipmentGUID);
			if (equipmentByGUID.Tags == null)
			{
				continue;
			}
			UlongAndGuid[] tags = equipmentByGUID.Tags;
			foreach (UlongAndGuid ulongAndGuid in tags)
			{
				if (!instance.IsExclusiveTag(ulongAndGuid))
				{
					continue;
				}
				CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(ulongAndGuid);
				foreach (ulong item in instance.GetHighestLevelTagsToUnequip(ulongAndGuid))
				{
					list.AddRange(instance.UnequipAllByTagGUID(character, equipment2.Side, item, (!tagByGUID.CanOnlyEquipOneAtOnceConsiderParentTag) ? 1 : characterCreatorTags.MaxRecursiveLevelForUnequipAll, forceUnequip: true, equipment2.EquipmentGUID, null, 0uL));
				}
			}
		}
		foreach (SaveDataCharacterEquipment item2 in list)
		{
			if (currentOutfit.Equipments.Contains(item2))
			{
				currentOutfit.Equipments.Remove(item2);
			}
		}
		foreach (SaveDataCharacterEquipment item3 in premadeOutfitByGUID.Data.Equipments.Copy())
		{
			currentOutfit.Equipments.Add(item3);
		}
		ChangeCurrentOutfit(character, currentOutfit.GUID);
	}

	public void EquipPremadeOutfitTemporary(AssetCharacter character, ulong assetOutfitGUID)
	{
		EquipPremadeOutfitTemporary(character, GetPremadeOutfitByGUID(assetOutfitGUID));
	}

	public void EquipPremadeOutfitTemporary(AssetCharacter character, AssetOutfit outfitAsset)
	{
		if (outfitAsset == null)
		{
			return;
		}
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		SaveDataCharacterOutfit saveDataCharacterOutfit = new SaveDataCharacterOutfit
		{
			GUID = outfitAsset.GUID,
			OutfitLifeStage = outfitAsset.Data.OutfitLifeStage,
			Equipments = outfitAsset.Data.Equipments.Copy()
		};
		List<SaveDataCharacterEquipment> list = GetCurrentOutfit(character).Equipments.Copy();
		PurgeEquipmentListOfIgnorePerOutfitType(list);
		foreach (SaveDataCharacterEquipment item in list)
		{
			saveDataCharacterOutfit.Equipments.Add(item);
		}
		currentCharacterModel.TemporaryOutfit = saveDataCharacterOutfit;
		ChangeCurrentOutfit(character, saveDataCharacterOutfit.GUID);
	}

	public void ChangeCurrentOutfitForLifeStage(AssetCharacter assetCharacter, OutfitLifeStage outfitLifeStage, bool emptyList = false)
	{
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
		{
			if (outfit.OutfitLifeStage == outfitLifeStage.GUID)
			{
				currentCharacterModel.CurrentOutfit = outfit.GUID;
				return;
			}
		}
		List<SaveDataCharacterEquipment> equipments = new List<SaveDataCharacterEquipment>();
		if (!emptyList)
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter);
			equipments = currentCharacterModel.GetCurrentOutfitEquipment().Copy();
			AssetCharacter randomPremadeCharacterAsset = CharacterManager.Instance.GetRandomPremadeCharacterAsset(assetCharacter.Data.Gender, currentLifeStageOfCharacter.StartAge, assetCharacter.Data.CurrentSpeciesGUID, canUseExistingCharacters: true);
			if (randomPremadeCharacterAsset != null && randomPremadeCharacterAsset.GetCurrentCharacterModel() != null)
			{
				equipments = randomPremadeCharacterAsset.GetCurrentCharacterModel().GetCurrentOutfitEquipment().Copy();
			}
		}
		SaveDataCharacterOutfit saveDataCharacterOutfit = new SaveDataCharacterOutfit
		{
			GUID = AssetManager.GetNewGUID(),
			OutfitLifeStage = outfitLifeStage.GUID,
			Equipments = equipments
		};
		currentCharacterModel.CurrentOutfit = saveDataCharacterOutfit.GUID;
		currentCharacterModel.Outfits.Add(saveDataCharacterOutfit);
	}

	public SaveDataCharacterOutfit GetOutfit(AssetCharacter assetCharacter, ulong outfitGUID)
	{
		foreach (SaveDataCharacterOutfit outfit in assetCharacter.GetCurrentCharacterModel().Outfits)
		{
			if (outfit.GUID == outfitGUID)
			{
				return outfit;
			}
		}
		return null;
	}

	public SaveDataCharacterOutfit GetCurrentOutfit(AssetCharacter assetCharacter)
	{
		if (assetCharacter == null)
		{
			return null;
		}
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return null;
		}
		if (currentCharacterModel.TemporaryOutfit.GUID == currentCharacterModel.CurrentOutfit)
		{
			return currentCharacterModel.TemporaryOutfit;
		}
		return GetOutfit(assetCharacter, currentCharacterModel.CurrentOutfit);
	}

	public SaveDataCharacterOutfit GetRandomOutfitOfType(AssetCharacter assetCharacter, ulong outfitLifeStageGUID, ulong outfitTypeGUID)
	{
		CharacterOutfits characterOutfits = Settings.Get<CharacterOutfits>();
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		List<SaveDataCharacterOutfit> list = new List<SaveDataCharacterOutfit>();
		foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
		{
			if (outfit.OutfitLifeStage == outfitLifeStageGUID && (outfit.OutfitType != 0L || outfitTypeGUID == characterOutfits.DefaultOutfitType) && (outfit.OutfitType == 0L || outfit.OutfitType == outfitTypeGUID))
			{
				list.Add(outfit);
			}
		}
		if (list.Count > 0)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
		return null;
	}

	public SaveDataCharacterOutfit GetRandomOutfitOfTypeFromPremadeOutfits(AssetCharacter character, ulong outfitLifeStageGUID, ulong outfitTypeGUID, ulong outfitGUID = 0uL)
	{
		CharacterOutfits characterOutfits = Settings.Get<CharacterOutfits>();
		PremadeOutfitReference[] poolOfRandomOutfits = characterOutfits.PoolOfRandomOutfits;
		List<ulong> list = new List<ulong>();
		PremadeOutfitReference[] array = poolOfRandomOutfits;
		foreach (PremadeOutfitReference premadeOutfitReference in array)
		{
			if (premadeOutfitReference.GUID != outfitGUID && premadeOutfitReference.LifeStage == outfitLifeStageGUID)
			{
				ulong num = ((premadeOutfitReference.OutfitType == 0L) ? characterOutfits.DefaultOutfitType : premadeOutfitReference.OutfitType);
				ulong num2 = ((outfitTypeGUID == 0L) ? characterOutfits.DefaultOutfitType : outfitTypeGUID);
				if (num == num2 && premadeOutfitReference.Gender == character.Data.Gender)
				{
					list.Add(premadeOutfitReference.OutfitAsset);
				}
			}
		}
		if (list.Count == 0 && character.Data.Gender == Settings.Get<Genders>().OtherGender)
		{
			ulong maleGender = Settings.Get<Genders>().MaleGender;
			array = poolOfRandomOutfits;
			foreach (PremadeOutfitReference premadeOutfitReference2 in array)
			{
				if (premadeOutfitReference2.GUID != outfitGUID && premadeOutfitReference2.LifeStage == outfitLifeStageGUID)
				{
					ulong num3 = ((premadeOutfitReference2.OutfitType == 0L) ? characterOutfits.DefaultOutfitType : premadeOutfitReference2.OutfitType);
					ulong num4 = ((outfitTypeGUID == 0L) ? characterOutfits.DefaultOutfitType : outfitTypeGUID);
					if (num3 == num4 && premadeOutfitReference2.Gender == maleGender)
					{
						list.Add(premadeOutfitReference2.OutfitAsset);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			list.Shuffle();
			ulong assetGUID = list[UnityEngine.Random.Range(0, list.Count)];
			AssetOutfit assetOfType = AssetManager.Instance.GetAssetOfType<AssetOutfit>(assetGUID);
			return new SaveDataCharacterOutfit
			{
				GUID = assetOfType.GUID,
				OutfitLifeStage = assetOfType.Data.OutfitLifeStage,
				OutfitType = assetOfType.Data.OutfitType,
				Equipments = assetOfType.Data.Equipments.Copy()
			};
		}
		ulong gUID = ((outfitTypeGUID == 0L) ? characterOutfits.DefaultOutfitType : outfitTypeGUID);
		Debug.LogError("No outfit found for " + character.Data.FullName + " with " + characterOutfits.GetOutfitTypeByGUID(gUID)?.DisplayName + " - " + characterOutfits.GetOutfitLifeStageByGUID(outfitLifeStageGUID)?.DisplayName + " - " + Settings.Get<Genders>().GetGenderByGUID(character.Data.Gender)?.DisplayName);
		return null;
	}

	public ulong GetFirstOutfitOfType(AssetCharacter assetCharacter, ulong outfitLifeStageGUID, ulong outfitTypeGUID)
	{
		CharacterOutfits characterOutfits = Settings.Get<CharacterOutfits>();
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
		{
			if (outfit.OutfitLifeStage == outfitLifeStageGUID && (outfit.OutfitType != 0L || outfitTypeGUID == characterOutfits.DefaultOutfitType) && (outfit.OutfitType == 0L || outfit.OutfitType == outfitTypeGUID))
			{
				return outfit.GUID;
			}
		}
		List<SaveDataCharacterEquipment> list = currentCharacterModel.GetCurrentOutfitEquipment().Copy();
		SaveDataCharacterOutfit randomOutfitOfTypeFromPremadeOutfits = GetRandomOutfitOfTypeFromPremadeOutfits(assetCharacter, outfitLifeStageGUID, outfitTypeGUID, 0uL);
		PurgeEquipmentsOfIgnoreByOutfitType(list, randomOutfitOfTypeFromPremadeOutfits);
		SaveDataCharacterOutfit saveDataCharacterOutfit = new SaveDataCharacterOutfit
		{
			GUID = AssetManager.GetNewGUID(),
			OutfitLifeStage = outfitLifeStageGUID,
			OutfitType = outfitTypeGUID,
			Equipments = list
		};
		currentCharacterModel.Outfits.Add(saveDataCharacterOutfit);
		return saveDataCharacterOutfit.GUID;
	}

	public void PurgeEquipmentsOfIgnoreByOutfitType(List<SaveDataCharacterEquipment> outfitEquipment, SaveDataCharacterOutfit outfit)
	{
		if (outfit == null)
		{
			return;
		}
		Equipment equipment = Settings.Get<Equipment>();
		for (int num = outfitEquipment.Count - 1; num >= 0; num--)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(outfitEquipment[num].EquipmentGUID);
			if (equipmentByGUID != null && equipmentByGUID.Tags != null)
			{
				bool flag = false;
				UlongAndGuid[] tags = equipmentByGUID.Tags;
				int num2 = 0;
				if (num2 < tags.Length)
				{
					UlongAndGuid ulongAndGuid = tags[num2];
					if (GetMostParentWithIgnorePerOutfitType(ulongAndGuid) == null)
					{
						flag = true;
					}
				}
				if (flag)
				{
					outfitEquipment.RemoveAt(num);
				}
			}
		}
		foreach (SaveDataCharacterEquipment item in outfit.Equipments.Copy())
		{
			EquipmentItem equipmentByGUID2 = equipment.GetEquipmentByGUID(item.EquipmentGUID);
			if (equipmentByGUID2 == null || equipmentByGUID2.Tags == null)
			{
				continue;
			}
			bool flag2 = false;
			UlongAndGuid[] tags = equipmentByGUID2.Tags;
			int num2 = 0;
			if (num2 < tags.Length)
			{
				UlongAndGuid ulongAndGuid2 = tags[num2];
				if (GetMostParentWithIgnorePerOutfitType(ulongAndGuid2) == null)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				outfitEquipment.Add(item);
			}
		}
	}

	private void PurgeEquipmentListOfIgnorePerOutfitType(List<SaveDataCharacterEquipment> equipments)
	{
		Equipment equipment = Settings.Get<Equipment>();
		for (int num = equipments.Count - 1; num >= 0; num--)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(equipments[num].EquipmentGUID);
			if (equipmentByGUID != null && equipmentByGUID.Tags != null)
			{
				bool flag = false;
				UlongAndGuid[] tags = equipmentByGUID.Tags;
				int num2 = 0;
				if (num2 < tags.Length)
				{
					UlongAndGuid ulongAndGuid = tags[num2];
					if (GetMostParentWithIgnorePerOutfitType(ulongAndGuid) == null)
					{
						flag = true;
					}
				}
				if (flag)
				{
					equipments.RemoveAt(num);
				}
			}
		}
	}

	public CharacterCreatorTag GetMostParentWithIgnorePerOutfitType(ulong tagGUID)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(tagGUID);
		if (tagByGUID == null)
		{
			return null;
		}
		if (!tagByGUID.IsEquippedPerOutfit)
		{
			return tagByGUID;
		}
		if (tagByGUID.IgnoreForOutfitType)
		{
			return tagByGUID;
		}
		CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(characterCreatorTags.GetParent(tagByGUID.GUID));
		if (tagByGUID2 != null)
		{
			return GetMostParentWithIgnorePerOutfitType(tagByGUID2.GUID);
		}
		return null;
	}

	public void ChangeCurrentOutfit(AssetCharacter assetCharacter, ulong outfitGUID, bool updateThumbnail = true)
	{
		assetCharacter.GetCurrentCharacterModel().CurrentOutfit = outfitGUID;
		assetCharacter.Visual.Data.IsTextureDirty = true;
		assetCharacter.Visual.Data.IsMeshCompositionDirty = true;
		assetCharacter.IsSaveDirty = true;
		assetCharacter.Visual.IsSaveDirty = true;
		EquipmentManager.Instance.ComputeCharacterYOffset(assetCharacter);
		if (updateThumbnail)
		{
			CharacterThumbnailManager.Instance.CreateRequest(assetCharacter.GUID, 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		}
	}

	public void ChangeCurrentOutfit(AssetCharacter assetCharacter, ulong outfitLifeStageGUID, ulong outfitTypeGUID, bool emptyList = false)
	{
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
		{
			if (outfit.OutfitLifeStage == outfitLifeStageGUID && outfit.OutfitType == outfitTypeGUID)
			{
				currentCharacterModel.CurrentOutfit = outfit.GUID;
				return;
			}
		}
		List<SaveDataCharacterEquipment> equipments = new List<SaveDataCharacterEquipment>();
		if (!emptyList)
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter);
			equipments = currentCharacterModel.GetCurrentOutfitEquipment().Copy();
			AssetCharacter randomPremadeCharacterAsset = CharacterManager.Instance.GetRandomPremadeCharacterAsset(assetCharacter.Data.Gender, currentLifeStageOfCharacter.StartAge, assetCharacter.Data.CurrentSpeciesGUID, canUseExistingCharacters: true);
			if (randomPremadeCharacterAsset != null && randomPremadeCharacterAsset.GetCurrentCharacterModel() != null)
			{
				equipments = randomPremadeCharacterAsset.GetCurrentCharacterModel().GetCurrentOutfitEquipment().Copy();
			}
		}
		SaveDataCharacterOutfit saveDataCharacterOutfit = new SaveDataCharacterOutfit
		{
			GUID = AssetManager.GetNewGUID(),
			OutfitLifeStage = outfitLifeStageGUID,
			OutfitType = outfitTypeGUID,
			Equipments = equipments
		};
		currentCharacterModel.CurrentOutfit = saveDataCharacterOutfit.GUID;
		currentCharacterModel.Outfits.Add(saveDataCharacterOutfit);
	}

	public ulong AddOutfitOfType(AssetCharacter assetCharacter, ulong outfitLifeStageGUID, ulong outfitTypeGUID)
	{
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		List<SaveDataCharacterEquipment> equipments = currentCharacterModel.GetCurrentOutfitEquipment().Copy();
		SaveDataCharacterOutfit saveDataCharacterOutfit = new SaveDataCharacterOutfit
		{
			GUID = AssetManager.GetNewGUID(),
			OutfitLifeStage = outfitLifeStageGUID,
			OutfitType = outfitTypeGUID,
			Equipments = equipments
		};
		currentCharacterModel.Outfits.Add(saveDataCharacterOutfit);
		return saveDataCharacterOutfit.GUID;
	}

	public void RemoveOutfitOfType(AssetCharacter assetCharacter, ulong outfitGUID)
	{
		SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
		for (int num = currentCharacterModel.Outfits.Count - 1; num >= 0; num--)
		{
			if (currentCharacterModel.Outfits[num].GUID == outfitGUID)
			{
				currentCharacterModel.Outfits.RemoveAt(num);
			}
		}
	}
}
