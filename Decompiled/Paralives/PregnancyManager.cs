using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class PregnancyManager
{
	private static readonly Lazy<PregnancyManager> lazy = new Lazy<PregnancyManager>(() => new PregnancyManager());

	public static PregnancyManager Instance => lazy.Value;

	private PregnancyManager()
	{
	}

	public void AttemptToGetCharacterPregnant(ulong characterGettingPregnantGUID, ulong impregnatingCharacterGUID, bool fromCheat = false, int forcedNumberOfBabies = -1, int forcedNumberOfTrueTwins = -1)
	{
		if (characterGettingPregnantGUID == 0L || (!fromCheat && impregnatingCharacterGUID == 0L))
		{
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGettingPregnantGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(impregnatingCharacterGUID);
		if (character == null || (!fromCheat && character2 == null))
		{
			return;
		}
		AssetCharacterPregnancyData pregnancy = character.Data.Pregnancy;
		if (pregnancy.IsPregnant || pregnancy.TimeLeftInMinutes > 0f)
		{
			return;
		}
		Pregnancy pregnancy2 = Settings.Get<Pregnancy>();
		PersonalityManager instance = PersonalityManager.Instance;
		if (!instance.CharacterHasTrait(character, pregnancy2.CanGetPregnant) || (!fromCheat && !instance.CharacterHasTrait(character2, pregnancy2.CanGetOthersPregnant)) || (!fromCheat && !(UnityEngine.Random.Range(0f, 100f) <= StorytellerManager.Instance.CurrentStoryteller.ChancesToGetPregnantWhenAttempting)))
		{
			return;
		}
		pregnancy.ImpregnatingCharacterGUID = impregnatingCharacterGUID;
		pregnancy.IsPregnant = true;
		pregnancy.TimeLeftInMinutes = StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration * 3f;
		StatusEffectManager.Instance.AddStatusEffectToCharacter(character, pregnancy2.PregnancyStatusEffect, new AddStatusEffectData
		{
			OverrideDuration = StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration * 3f - StorytellerManager.Instance.CurrentStoryteller.LaborDuration
		});
		if (forcedNumberOfBabies == -1)
		{
			float chancesToHaveTwins = StorytellerManager.Instance.CurrentStoryteller.ChancesToHaveTwins;
			float chancesToHaveTriplets = StorytellerManager.Instance.CurrentStoryteller.ChancesToHaveTriplets;
			float num = UnityEngine.Random.Range(0f, 100f);
			if (num < chancesToHaveTriplets)
			{
				pregnancy.NumberOfBabiesExpected = 3;
			}
			else if (num < chancesToHaveTriplets + chancesToHaveTwins)
			{
				pregnancy.NumberOfBabiesExpected = 2;
			}
			else
			{
				pregnancy.NumberOfBabiesExpected = 1;
			}
		}
		else
		{
			pregnancy.NumberOfBabiesExpected = forcedNumberOfBabies;
		}
		if (forcedNumberOfTrueTwins == -1)
		{
			if (pregnancy.NumberOfBabiesExpected == 2)
			{
				float num2 = UnityEngine.Random.Range(0f, 1f);
				pregnancy.NumberOfTrueTwins = ((num2 < pregnancy2.ChancesToHaveIdenticalTwins) ? 2 : 0);
			}
			else if (pregnancy.NumberOfBabiesExpected == 3)
			{
				float num3 = UnityEngine.Random.Range(0f, 1f);
				if (num3 < pregnancy2.ChancesToHaveThreeIdenticalTriplets)
				{
					pregnancy.NumberOfTrueTwins = 3;
				}
				else if (num3 < pregnancy2.ChancesToHaveThreeIdenticalTriplets + pregnancy2.ChancesToHaveThreeFraternalTriplets)
				{
					pregnancy.NumberOfTrueTwins = 0;
				}
				else
				{
					pregnancy.NumberOfTrueTwins = 2;
				}
			}
		}
		else
		{
			pregnancy.NumberOfTrueTwins = forcedNumberOfTrueTwins;
		}
	}

	public void GiveBirth(ulong characterGUID, bool force = false)
	{
		Pregnancy pregnancy = Settings.Get<Pregnancy>();
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null)
		{
			return;
		}
		AssetCharacterPregnancyData pregnancy2 = character.Data.Pregnancy;
		if (!force && (!pregnancy2.IsPregnant || pregnancy2.TimeLeftInMinutes > 0f))
		{
			return;
		}
		character.Data.Pregnancy.IsPregnant = false;
		character.Data.Pregnancy.TimeLeftInMinutes = 0f;
		character.IsSaveDirty = true;
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		UlongAndGuid[] pregnancyDeformationSliders = pregnancy.PregnancyDeformationSliders;
		foreach (UlongAndGuid ulongAndGuid in pregnancyDeformationSliders)
		{
			if (deformationSliders.GetDeformationSliderByGUID(ulongAndGuid).CharacterModelGUID == character.Data.CurrentCharacterModelGUID)
			{
				CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, ulongAndGuid);
			}
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character.Data.Pregnancy.ImpregnatingCharacterGUID);
		ulong parent1gender = characterByGUID?.Data.Gender ?? character.Data.Gender;
		Genetics genetics = Settings.Get<Genetics>();
		List<AssetCharacter> list = new List<AssetCharacter>();
		List<ulong> list2 = new List<ulong>();
		ulong num = 0uL;
		Genome genome = null;
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(Settings.Get<CharacterModels>().DefaultModel);
		for (int j = 0; j < pregnancy2.NumberOfBabiesExpected; j++)
		{
			ulong gender = ((j < pregnancy2.NumberOfTrueTwins) ? num : 0);
			AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(modelByGUID.DefaultPremade, HouseholdManager.Instance.CurrentHousehold, clearName: true);
			assetCharacter.GetCurrentCharacterModel().Outfits.Clear();
			CharacterManager.Instance.SetGenderOrRandom(assetCharacter, gender);
			assetCharacter.Data.Position = character.Data.Position + new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), 0f, UnityEngine.Random.Range(-0.5f, 0.5f));
			assetCharacter.Data.Age = 0f;
			assetCharacter.Visual.Data.IsCreatedFromGenetics = true;
			Sex childSex = Sex.Custom;
			if (assetCharacter.Data.Gender == genetics.GenderAssignedToFeminine)
			{
				childSex = Sex.Female;
			}
			else if (assetCharacter.Data.Gender == genetics.GenderAssignedToMasculine)
			{
				childSex = Sex.Male;
			}
			if (j == 0 || j >= pregnancy2.NumberOfTrueTwins)
			{
				Genome genome2 = GeneticsManager.Instance.CreateChildGenomeFromParents(character, character.Data.Gender, characterByGUID, parent1gender, childSex, forceRecreateParentsGenomeFromVisual: true);
				assetCharacter.GetCurrentSpecies().Genome = genome2;
				if (j == 0)
				{
					genome = genome2;
					num = assetCharacter.Data.Gender;
				}
			}
			else
			{
				assetCharacter.GetCurrentSpecies().Genome = genome;
			}
			GeneticsManager.Instance.PhenotypeToPAM(assetCharacter.GetCurrentSpecies().Genome, assetCharacter, assetCharacter.GetSelectingPlayer());
			CharacterManager.Instance.RefreshCharacterLifestage(assetCharacter, doRefreshVisual: true);
			assetCharacter.Visual.Data.HasComputedGlobalColorsFromGenetics = true;
			UnlockFamilyLabels(assetCharacter.GUID, character.GUID, characterByGUID.GUID);
			MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.WasBorn, new MemoryData(), forceEvenPaused: true);
			list.Add(assetCharacter);
			list2.Add(assetCharacter.GUID);
			assetCharacter.Visual.Data.LastGenomeToEquipmentDirtyIndex++;
			assetCharacter.Visual.Data.IsTextureDirty = true;
			assetCharacter.Visual.IsSaveDirty = true;
			assetCharacter.IsSaveDirty = true;
			assetCharacter.ResetThumbnail();
		}
		foreach (SocialPlacementUnit item in SocialClusterManager.GetPositionsForCharactersByRuleAroundPoint(list2.ToArray(), character.Data.Position, 0uL, Settings.Get<SocialClusters>().GetPositionForCharactersRule).CharacterPlacement)
		{
			CharacterManager.Instance.GetCharacterByGUID(item.CharacterGUID).Data.Position = item.Position;
		}
		UI.Get<UIBabyIsBorn>(0).Show(list, character, character.Data.Pregnancy.ImpregnatingCharacterGUID);
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = pregnancy.GaveBirthNotification
		};
		notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
		NotificationManager.Instance.ShowNotification(notificationData);
		PlayerManager.Instance.HybridPlayer1.Player.CameraCurrentCharacterFollowTarget = list[0].GUID;
		if (pregnancy.StatusEffectsToRemoveWhenGivingBirth != null)
		{
			pregnancyDeformationSliders = pregnancy.StatusEffectsToRemoveWhenGivingBirth;
			foreach (UlongAndGuid ulongAndGuid2 in pregnancyDeformationSliders)
			{
				StatusEffectManager.Instance.RemoveStatusEffectFromCharacter(character, ulongAndGuid2);
			}
		}
	}

	public void UnlockFamilyLabels(ulong child, ulong parent0, ulong parent1)
	{
		RelationshipLabels relationshipSetting = Settings.Get<RelationshipLabels>();
		UnlockSiblings(parent0);
		UnlockSiblings(parent1);
		RelationshipManager.Instance.UnlockLabel(parent0, child, relationshipSetting.LabelsChild[0], canAddInverseLabels: true, canAddOtherRelativeLabels: true);
		if (parent1 != 0L)
		{
			RelationshipManager.Instance.UnlockLabel(parent1, child, relationshipSetting.LabelsChild[0], canAddInverseLabels: true, canAddOtherRelativeLabels: true);
		}
		void UnlockSiblings(ulong parentGUID)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(parentGUID);
			if (characterByGUID == null)
			{
				return;
			}
			foreach (AssetCharacterRelationshipData relationship in characterByGUID.Data.Relationships)
			{
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
				{
					if (relationshipLabelDatum.LabelGUID == relationshipSetting.LabelsChild[0] && CharacterManager.Instance.GetCharacterByGUID(relationship.With) != null)
					{
						RelationshipManager.Instance.UnlockLabel(relationship.With, child, relationshipSetting.LabelsSibling[0], canAddInverseLabels: true, canAddOtherRelativeLabels: true);
					}
				}
			}
		}
	}
}
