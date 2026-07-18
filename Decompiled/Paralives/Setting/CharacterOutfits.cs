using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class CharacterOutfits : SettingBase
{
	public OutfitType[] OutfitTypes;

	public OutfitLifeStage[] OutfitLifeStages;

	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong DefaultOutfitType;

	[AssetInspector(AssetType.Texture)]
	public ulong AllOutfitsIcon;

	[Header("Outfit Pool")]
	[Tooltip("This is the pool of outfits for when a character does not have a outfit of type or lifestage, it will take one random from here")]
	public PremadeOutfitReference[] PoolOfRandomOutfits;

	[IgnoreGenerateSettingAPI]
	public Action FillListWithCharacterPremades;

	[Header("Thumbnail")]
	[SettingItemReference(typeof(CharacterCreatorThumbnails), "ThumbnailFramingRules", true)]
	public ulong ThumbnailPositionForAdultModelOutfit;

	[SettingItemReference(typeof(CharacterCreatorThumbnails), "ThumbnailFramingRules", true)]
	public ulong ThumbnailPositionForToddlerModelOutfit;

	public override void Start()
	{
		base.Start();
		OutfitManager outfitManager = OutfitManager.Instance;
		CharacterOutfits outfitSettings = Settings.Get<CharacterOutfits>();
		Genders genderSettings = Settings.Get<Genders>();
		FillListWithCharacterPremades = delegate
		{
			(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
			List<PremadeOutfitReference> list = PoolOfRandomOutfits.ToList();
			int num = 1;
			for (int i = 0; i < assetsOfType.Item2; i++)
			{
				AssetCharacter assetCharacter = assetsOfType.Item1[i] as AssetCharacter;
				if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !assetCharacter.IsDummy)
				{
					SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
					if (currentCharacterModel != null)
					{
						Gender genderByGUID = genderSettings.GetGenderByGUID(assetCharacter.Data.Gender);
						foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
						{
							if (!IsInReference(outfit.GUID))
							{
								OutfitType outfitTypeByGUID = outfitSettings.GetOutfitTypeByGUID(outfit.OutfitType);
								if (outfitTypeByGUID == null)
								{
									outfitTypeByGUID = outfitSettings.GetOutfitTypeByGUID(outfitSettings.DefaultOutfitType);
								}
								OutfitLifeStage outfitLifeStageByGUID = outfitSettings.GetOutfitLifeStageByGUID(outfit.OutfitLifeStage);
								ulong outfitAsset = outfitManager.SaveOutfitAsPremade(outfit, $"{outfitTypeByGUID.DisplayName}_{outfitLifeStageByGUID.DisplayName}_{genderByGUID.DisplayName}_{num++}");
								PremadeOutfitReference premadeOutfitReference = new PremadeOutfitReference
								{
									GUID = outfit.GUID,
									OutfitAsset = outfitAsset,
									OutfitType = outfitTypeByGUID.GUID,
									LifeStage = outfit.OutfitLifeStage,
									Gender = genderByGUID.GUID
								};
								list.Add(premadeOutfitReference);
								int index = PoolOfRandomOutfits.Length;
								Settings.CharacterOutfitsSetterAPI.PoolOfRandomOutfits_SetArraySize(PoolOfRandomOutfits.Length + 1);
								Settings.CharacterOutfitsSetterAPI.PoolOfRandomOutfits_GetArrayElement(index, premadeOutfitReference.GUID).SetGUID(premadeOutfitReference.GUID);
								Settings.CharacterOutfitsSetterAPI.PoolOfRandomOutfits_GetArrayElement(index, premadeOutfitReference.GUID).SetOutfitAsset(premadeOutfitReference.OutfitAsset);
								Settings.CharacterOutfitsSetterAPI.PoolOfRandomOutfits_GetArrayElement(index, premadeOutfitReference.GUID).SetOutfitType(premadeOutfitReference.OutfitType);
								Settings.CharacterOutfitsSetterAPI.PoolOfRandomOutfits_GetArrayElement(index, premadeOutfitReference.GUID).SetLifeStage(premadeOutfitReference.LifeStage);
								Settings.CharacterOutfitsSetterAPI.PoolOfRandomOutfits_GetArrayElement(index, premadeOutfitReference.GUID).SetGender(premadeOutfitReference.Gender);
							}
						}
						PoolOfRandomOutfits = list.ToArray();
					}
				}
			}
			Logging.Log($"Total outfits added: {num - 1}", "Start", 94, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\Assets\\AssetSetting\\AllSettingClasses\\CharacterOutfits.cs");
		};
		bool IsInReference(ulong GUID)
		{
			PremadeOutfitReference[] poolOfRandomOutfits = PoolOfRandomOutfits;
			for (int i = 0; i < poolOfRandomOutfits.Length; i++)
			{
				if (poolOfRandomOutfits[i].GUID == GUID)
				{
					return true;
				}
			}
			return false;
		}
	}

	public OutfitLifeStage GetOutfitLifeStageByGUID(ulong GUID)
	{
		OutfitLifeStage[] outfitLifeStages = OutfitLifeStages;
		foreach (OutfitLifeStage outfitLifeStage in outfitLifeStages)
		{
			if (outfitLifeStage.GUID == GUID)
			{
				return outfitLifeStage;
			}
		}
		return null;
	}

	public OutfitLifeStage GetOutfitLigeStageByLifeStage(ulong lifeStageGUID)
	{
		OutfitLifeStage[] outfitLifeStages = OutfitLifeStages;
		foreach (OutfitLifeStage outfitLifeStage in outfitLifeStages)
		{
			if (outfitLifeStage.LifeStage.Contains(lifeStageGUID))
			{
				return outfitLifeStage;
			}
		}
		return null;
	}

	public OutfitType GetOutfitTypeByGUID(ulong GUID)
	{
		OutfitType[] outfitTypes = OutfitTypes;
		foreach (OutfitType outfitType in outfitTypes)
		{
			if (outfitType.GUID == GUID)
			{
				return outfitType;
			}
		}
		return null;
	}
}
