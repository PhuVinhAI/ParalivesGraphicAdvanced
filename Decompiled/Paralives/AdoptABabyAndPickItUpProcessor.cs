using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class AdoptABabyAndPickItUpProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter adopter = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (adopter.Data.CarryingCharacterGUID != 0L)
		{
			return _errorResult;
		}
		Genders genders = Settings.Get<Genders>();
		Genetics genetics = Settings.Get<Genetics>();
		AssetCharacter randomPremadeCharacterAsset = CharacterManager.Instance.GetRandomPremadeCharacterAsset(genders.AllGenders[0].GUID, 18f, adopter.Data.CurrentSpeciesGUID, canUseExistingCharacters: true);
		AssetCharacter randomPremadeCharacterAsset2 = CharacterManager.Instance.GetRandomPremadeCharacterAsset(genders.AllGenders[1].GUID, 18f, adopter.Data.CurrentSpeciesGUID, canUseExistingCharacters: true);
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(Settings.Get<CharacterModels>().DefaultModel);
		AssetCharacter newBabyCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(modelByGUID.DefaultPremade, HouseholdManager.Instance.CurrentHousehold, clearName: true);
		newBabyCharacter.GetCurrentCharacterModel().Outfits.Clear();
		CharacterManager.Instance.SetGenderOrRandom(newBabyCharacter, 0uL);
		newBabyCharacter.ClearSpriteAndTexture();
		newBabyCharacter.Data.FirstName = CharacterManager.Instance.GetRandomCharacterName(newBabyCharacter, useGender: true, canUseCopyrighted: true).FirstName;
		newBabyCharacter.Data.LastName = adopter.Data.LastName;
		newBabyCharacter.Data.Position = adopter.Data.Position;
		newBabyCharacter.Data.Age = 0f;
		newBabyCharacter.Visual.Data.IsCreatedFromGenetics = true;
		adopter.Data.CarryingCharacterGUID = newBabyCharacter.GUID;
		newBabyCharacter.Data.CarriedByCharacterGUID = adopter.GUID;
		newBabyCharacter.Data.CarriedState = CharacterCarriedStates.Carrying;
		newBabyCharacter.Data.CarriedLocatorStateStartTime = Time.time;
		Sex childSex = Sex.Custom;
		if (newBabyCharacter.Data.Gender == genetics.GenderAssignedToFeminine)
		{
			childSex = Sex.Female;
		}
		else if (newBabyCharacter.Data.Gender == genetics.GenderAssignedToMasculine)
		{
			childSex = Sex.Male;
		}
		try
		{
			Genome genome = GeneticsManager.Instance.CreateChildGenomeFromParents(randomPremadeCharacterAsset, randomPremadeCharacterAsset.Data.Gender, randomPremadeCharacterAsset2, randomPremadeCharacterAsset2.Data.Gender, childSex, forceRecreateParentsGenomeFromVisual: true);
			newBabyCharacter.GetCurrentSpecies().Genome = genome;
			GeneticsManager.Instance.PhenotypeToPAM(newBabyCharacter.GetCurrentSpecies().Genome, newBabyCharacter, newBabyCharacter.GetSelectingPlayer());
			CharacterManager.Instance.RefreshCharacterLifestage(newBabyCharacter, doRefreshVisual: true, checkForCarrying: false);
			newBabyCharacter.Visual.Data.HasComputedGlobalColorsFromGenetics = true;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		CharacterThumbnailManager.Instance.CreateRequest(newBabyCharacter.GUID, 0uL, 0uL, 0uL, OnThumbnailCreated, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		return _normalResult;
		void OnThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
		{
			newBabyCharacter.ResetThumbnail();
			newBabyCharacter.SaveThumbnailTexture(texture);
			newBabyCharacter.IsSaveDirty = true;
			RelationshipLabels relationshipSetting = Settings.Get<RelationshipLabels>();
			UnlockSiblings(adopter);
			RelationshipManager.Instance.UnlockLabel(adopter.GUID, newBabyCharacter.GUID, relationshipSetting.LabelsChild[0], canAddInverseLabels: true, canAddOtherRelativeLabels: true);
			MemoryManager.Instance.WriteMemory(newBabyCharacter, MemoryLogType.WasBorn, new MemoryData(), forceEvenPaused: true);
			Pregnancy pregnancy = Settings.Get<Pregnancy>();
			NotificationData notificationData = new NotificationData
			{
				NotificationGUID = pregnancy.AdoptNotification
			};
			notificationData.CharacterGUIDs = new ulong[1] { newBabyCharacter.GUID };
			NotificationManager.Instance.ShowNotification(notificationData);
			PlayerManager.Instance.HybridPlayer1.Player.CameraCurrentCharacterFollowTarget = newBabyCharacter.GUID;
			UI.Get<UIBabyIsBorn>(0).Show(new List<AssetCharacter> { newBabyCharacter }, adopter, 0uL);
		}
		void UnlockSiblings(AssetCharacter parent)
		{
			foreach (AssetCharacterRelationshipData relationship in parent.Data.Relationships)
			{
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
				{
					if (relationshipLabelDatum.LabelGUID == P_1.relationshipSetting.LabelsChild[0] && CharacterManager.Instance.GetCharacterByGUID(relationship.With) != null)
					{
						RelationshipManager.Instance.UnlockLabel(relationship.With, newBabyCharacter.GUID, P_1.relationshipSetting.LabelsSibling[0], canAddInverseLabels: true, canAddOtherRelativeLabels: true);
					}
				}
			}
		}
	}
}
