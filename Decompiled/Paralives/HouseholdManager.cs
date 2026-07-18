using System;
using System.Collections.Generic;
using System.IO;
using Setting;
using UnityEngine;

public class HouseholdManager : MonoBehaviour
{
	public List<AssetHousehold> AllHouseholds = new List<AssetHousehold>();

	public List<AssetLot> CurrentPlayerHouseholdLots = new List<AssetLot>();

	public List<ulong> CurrentPlayerHouseholdLotGUIDs = new List<ulong>();

	public ulong CurrentHouseholdGUID => SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID;

	public AssetHousehold CurrentHousehold => (AssetHousehold)AssetManager.Instance.GetAsset(CurrentHouseholdGUID);

	public bool HasCurrentHousehold
	{
		get
		{
			if (SavedGameManager.Instance.HasLoadedSavedGame && CurrentHouseholdGUID != 0L)
			{
				return CurrentHousehold != null;
			}
			return false;
		}
	}

	public bool HasAtLeastOneLot
	{
		get
		{
			if (HasCurrentHousehold)
			{
				return CurrentHousehold.Data.OwnedLots.Count > 0;
			}
			return false;
		}
	}

	public static HouseholdManager Instance { get; private set; }

	public bool OwnsLot(ulong lotGUID)
	{
		if (HasAtLeastOneLot)
		{
			return CurrentHousehold.Data.OwnedLots.Contains(lotGUID);
		}
		return false;
	}

	private void Awake()
	{
		Instance = this;
	}

	public AssetHousehold GetHouseholdByGUID(ulong guid)
	{
		foreach (AssetHousehold allHousehold in AllHouseholds)
		{
			if (allHousehold.GUID == guid)
			{
				return allHousehold;
			}
		}
		return null;
	}

	public void RefreshPlayerLots()
	{
		List<AssetLot> list = new List<AssetLot>();
		List<ulong> list2 = new List<ulong>();
		if (!HasAtLeastOneLot)
		{
			CurrentPlayerHouseholdLots = list;
			CurrentPlayerHouseholdLotGUIDs = list2;
			return;
		}
		for (int num = CurrentHousehold.Data.OwnedLots.Count - 1; num >= 0; num--)
		{
			AssetData asset = AssetManager.Instance.GetAsset(CurrentHousehold.Data.OwnedLots[num]);
			if (asset == null)
			{
				CurrentHousehold.Data.OwnedLots.RemoveAt(num);
			}
			else
			{
				list.Add(asset as AssetLot);
				list2.Add(asset.GUID);
			}
		}
		CurrentPlayerHouseholdLots = list;
		CurrentPlayerHouseholdLotGUIDs = list2;
	}

	public void RegisterHousehold(AssetHousehold assetHousehold)
	{
		if (!assetHousehold.IsPremade)
		{
			AllHouseholds.Add(assetHousehold);
		}
	}

	public void UnregisterHousehold(AssetHousehold assetHousehold)
	{
		AllHouseholds.Remove(assetHousehold);
	}

	public void CreateNewHousehold(int playerOwnerIndex, bool isTemporaryHousehold = true)
	{
		Settings.Get<Audio>().CharacterCreator.AudioCharacterPopup.Play();
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "household", SavedGameManager.Instance.CurrentSavedGameGUID);
		assetHousehold.Data.Money = StorytellerManager.Instance.CurrentStoryteller.StartingFunds;
		assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
		assetHousehold.IsTemporaryHousehold = isTemporaryHousehold;
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = assetHousehold.GUID;
		AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(CharacterManager.Instance.GetRandomPremadeCharacterGUID(Settings.Get<CharacterModels>().DefaultModel), assetHousehold, clearName: true);
		UI.Get<UICharacterCreator>(playerOwnerIndex).UpdateUI(assetCharacter);
		CharacterManager.Instance.SelectCharacter(assetCharacter.GUID, playerOwnerIndex);
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerCharacterCreatorMode
		{
			PlayerIndex = playerOwnerIndex
		});
		PlayerManager.Instance.GetHybridPlayer(playerOwnerIndex).CharacterVisualInEdition.ResetObjects();
	}

	public void CreateNewHouseholdWithCharacters(List<ulong> characters)
	{
		Settings.Get<Audio>().CharacterCreator.AudioCharacterPopup.Play();
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "household", SavedGameManager.Instance.CurrentSavedGameGUID);
		assetHousehold.Data.Money = StorytellerManager.Instance.CurrentStoryteller.StartingFunds;
		assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
		assetHousehold.Data.Biography = "This is the default biography";
		foreach (ulong character in characters)
		{
			assetHousehold.Data.Characters.Add(character);
		}
		assetHousehold.IsSaveDirty = true;
	}

	public AssetHousehold SaveNewHouseholdAsPremade(List<ulong> characters, string biography, string householdName)
	{
		AssetMod assetMod = ModManager.Instance.MyPremadeHouseholdMod;
		string text = "";
		bool userCreated = true;
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			assetMod = (AssetMod)AssetManager.Instance.GetAsset(ModManager.Instance.ModBeingEdited);
			text = "PremadeHouseholds/";
			userCreated = false;
		}
		string folderPath = assetMod.FilePath + "/" + text;
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(folderPath, "household", assetMod.GUID);
		assetHousehold.Data.Money = StorytellerManager.Instance.CurrentStoryteller.StartingFunds;
		assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
		assetHousehold.Data.Biography = biography;
		assetHousehold.Data.HouseholdName = householdName;
		assetHousehold.IsPremade = true;
		CurrentHousehold.PremadeGUID = assetHousehold.GUID;
		foreach (ulong character in characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
			characterByGUID.TriggerSave();
			string json = JsonUtility.ToJson(characterByGUID.Data, prettyPrint: false);
			string json2 = JsonUtility.ToJson(characterByGUID.Visual.Data, prettyPrint: false);
			characterByGUID.TriggerSave();
			string filePath = characterByGUID.FilePath;
			string destinationPath = assetHousehold.FilePath + "/" + characterByGUID.FileName;
			AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.CopyAssetPackage(filePath, destinationPath, assetMod.GUID, autoLoad: false, changeChildAssetGUIDs: true, 0uL);
			assetCharacter.MustBeDeleted = false;
			assetCharacter.PremadeType = PremadeType.PremadeHousehold;
			assetCharacter.PremadeGUID = characterByGUID.PremadeGUID;
			assetCharacter.Data = characterByGUID.Data.GetDataForPremade();
			assetCharacter.Data.Personality = characterByGUID.Data.Personality;
			assetCharacter.Visual = characterByGUID.Visual.Copy();
			assetHousehold.Data.Characters.Add(assetCharacter.GUID);
			assetCharacter.TriggerSave();
			AssetManager.Instance.WriteMetaFile(assetCharacter);
			AssetManager.Instance.RenameAsset(assetCharacter.GUID, assetCharacter.GUID.ToString());
			characterByGUID.Data = JsonUtility.FromJson<AssetCharacterData>(json);
			characterByGUID.Visual.Data = JsonUtility.FromJson<AssetCharacterVisualData>(json2);
		}
		assetHousehold.UserCreated = userCreated;
		assetHousehold.IsFromWorkshop = false;
		assetHousehold.PublishedFileId = 0uL;
		assetHousehold.IsSaveDirty = true;
		assetHousehold.TriggerSave();
		AssetManager.Instance.WriteMetaFile(assetHousehold);
		AssetManager.Instance.WriteMetaFile(CurrentHousehold);
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_SaveHouseholdAsPremade"));
		return assetHousehold;
	}

	public void OverwritePremadeHousehold(string biography, string householdName)
	{
		AssetMod assetMod = ModManager.Instance.MyPremadeHouseholdMod;
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			assetMod = (AssetMod)AssetManager.Instance.GetAsset(ModManager.Instance.ModBeingEdited);
		}
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.GetAsset(CurrentHousehold.PremadeGUID);
		foreach (ulong character2 in assetHousehold.Data.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
			AssetManager.Instance.DeleteAsset(character);
		}
		assetHousehold.Data.Characters.Clear();
		assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
		assetHousehold.Data.Biography = biography;
		assetHousehold.Data.HouseholdName = householdName;
		foreach (ulong item in GetCharactersInCurrentHousehold())
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			characterByGUID.TriggerSave();
			string json = JsonUtility.ToJson(characterByGUID.Data, prettyPrint: false);
			string json2 = JsonUtility.ToJson(characterByGUID.Visual.Data, prettyPrint: false);
			characterByGUID.TriggerSave();
			string filePath = characterByGUID.FilePath;
			string destinationPath = assetHousehold.FilePath + "/" + characterByGUID.FileName;
			AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.CopyAssetPackage(filePath, destinationPath, assetMod.GUID, autoLoad: false, changeChildAssetGUIDs: true, 0uL);
			assetCharacter.PremadeType = PremadeType.PremadeHousehold;
			assetCharacter.PremadeGUID = characterByGUID.PremadeGUID;
			assetCharacter.Data = characterByGUID.Data.GetDataForPremade();
			assetCharacter.Data.Personality = characterByGUID.Data.Personality;
			assetCharacter.Visual = characterByGUID.Visual.Copy();
			assetHousehold.Data.Characters.Add(assetCharacter.GUID);
			assetCharacter.TriggerSave();
			AssetManager.Instance.WriteMetaFile(assetCharacter);
			AssetManager.Instance.RenameAsset(assetCharacter.GUID, assetCharacter.GUID.ToString());
			characterByGUID.Data = JsonUtility.FromJson<AssetCharacterData>(json);
			characterByGUID.Visual.Data = JsonUtility.FromJson<AssetCharacterVisualData>(json2);
		}
		assetHousehold.IsSaveDirty = true;
		assetHousehold.TriggerSave();
	}

	public void MergeHousehold(AssetHousehold householdAsset)
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(0);
		uITransitionFade.ActionFadedIn = delegate
		{
			foreach (ulong character in householdAsset.Data.Characters)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
				AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(characterByGUID.GUID, CurrentHousehold);
				assetCharacter.Data = characterByGUID.Data.GetDataForPremade();
				assetCharacter.Data.Personality = characterByGUID.Data.Personality;
			}
		};
		uITransitionFade.Show();
		CurrentHousehold.IsSaveDirty = true;
	}

	public void MergeHousehold(int playerIndex, List<ulong> charactersToCreate)
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(playerIndex);
		uITransitionFade.ActionFadedIn = delegate
		{
			foreach (ulong item in charactersToCreate)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
				AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(characterByGUID.GUID, CurrentHousehold);
				assetCharacter.Data = characterByGUID.Data.GetDataForPremade();
				assetCharacter.Data.Personality = characterByGUID.Data.Personality;
			}
		};
		uITransitionFade.Show();
		CurrentHousehold.IsSaveDirty = true;
	}

	public void ReplaceHousehold(int playerIndex, AssetHousehold householdAsset)
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(playerIndex);
		uITransitionFade.ActionFadedIn = delegate
		{
			List<ulong> ownedLots = CurrentHousehold.Data.OwnedLots;
			DiscardHousehold();
			AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "household", SavedGameManager.Instance.CurrentSavedGameGUID);
			new List<AssetCharacter>();
			foreach (ulong character in householdAsset.Data.Characters)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
				AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(characterByGUID.GUID, assetHousehold);
				assetCharacter.Data = characterByGUID.Data.GetDataForPremade();
				assetCharacter.Data.Personality = characterByGUID.Data.Personality;
			}
			assetHousehold.Data.OwnedLots = ownedLots;
			assetHousehold.Data.Biography = householdAsset.Data.Biography;
			assetHousehold.Data.HouseholdName = householdAsset.Data.HouseholdName;
			assetHousehold.Data.Money = householdAsset.Data.Money;
			assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(assetHousehold.Data.Characters[0]);
			CharacterManager.Instance.SelectCharacter(characterByGUID2.GUID, playerIndex);
			UI.Get<UICharacterCreator>(playerIndex).UpdateUI(characterByGUID2);
			PlayerManager.Instance.GetHybridPlayer(playerIndex).CharacterVisualInEdition.ResetObjects();
			SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = assetHousehold.GUID;
			assetHousehold.IsSaveDirty = true;
			UI.Get<UICharacterCreator>(playerIndex).ResetPreviousCharacters();
		};
		uITransitionFade.Show();
	}

	public void ReplaceHousehold(int playerIndex, List<ulong> charactersToCreate)
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(playerIndex);
		uITransitionFade.ActionFadedIn = delegate
		{
			foreach (ulong character2 in CurrentHousehold.Data.Characters)
			{
				AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
				UnityEngine.Object.Destroy(CharacterManager.Instance.GetLoadedCharacterVisual(character2).gameObject);
				CharacterManager.Instance.UnregisterCharacter(character);
				character.Unload();
				AssetManager.Instance.DeleteAsset(character);
			}
			CurrentHousehold.Data.Characters.Clear();
			new List<AssetCharacter>();
			foreach (ulong item in charactersToCreate)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
				AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(characterByGUID.GUID, CurrentHousehold);
				assetCharacter.Data = characterByGUID.Data.GetDataForPremade();
				assetCharacter.Data.Personality = characterByGUID.Data.Personality;
			}
			CurrentHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(CurrentHousehold.Data.Characters[0]);
			CharacterManager.Instance.SelectCharacter(characterByGUID2.GUID, playerIndex);
			UI.Get<UICharacterCreator>(playerIndex).UpdateUI(characterByGUID2);
			PlayerManager.Instance.GetHybridPlayer(playerIndex).CharacterVisualInEdition.ResetObjects();
			CurrentHousehold.IsSaveDirty = true;
			UI.Get<UICharacterCreator>(playerIndex).ResetPreviousCharacters();
		};
		uITransitionFade.Show();
	}

	public void SplitHousehold(int playerIndex, List<ulong> charactersForNewHousehold, int moneyForCurrentHousehold, int moneyForNewHousehold)
	{
		foreach (ulong item in charactersForNewHousehold)
		{
			CurrentHousehold.Data.Characters.Remove(item);
		}
		CurrentHousehold.Data.Money = moneyForCurrentHousehold;
		CurrentHousehold.IsSaveDirty = true;
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.CreateNewAssetPackage(SavedGameManager.Instance.CurrentSavedGame.FilePath, "household", SavedGameManager.Instance.CurrentSavedGameGUID);
		foreach (ulong item2 in charactersForNewHousehold)
		{
			assetHousehold.Data.Characters.Add(item2);
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item2);
			string text = assetHousehold.FilePath + "/" + characterByGUID.FileName;
			File.Move(characterByGUID.FilePath, text);
			characterByGUID.FilePath = text;
			text = characterByGUID.FilePath + "/" + characterByGUID.Visual.FileName;
			characterByGUID.Visual.FilePath = text;
			characterByGUID.IsSaveDirty = true;
		}
		assetHousehold.Data.Money = moneyForNewHousehold;
		assetHousehold.Data.TimestampCreated = ParaTime.TotalMinutes;
		UI.Get<UITransitionFade>(playerIndex).Show();
		assetHousehold.IsSaveDirty = true;
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = assetHousehold.GUID;
	}

	public bool IsCharacterInCurrentHousehold(ulong characterGUID)
	{
		if (!HasCurrentHousehold)
		{
			return false;
		}
		foreach (ulong character in CurrentHousehold.Data.Characters)
		{
			if (character == characterGUID)
			{
				return true;
			}
		}
		return false;
	}

	public List<ulong> GetCharactersInCurrentHousehold()
	{
		if (!HasCurrentHousehold)
		{
			return new List<ulong>();
		}
		return CurrentHousehold.Data.Characters;
	}

	public void DiscardHousehold()
	{
		foreach (ulong character2 in CurrentHousehold.Data.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
			UnityEngine.Object.Destroy(CharacterManager.Instance.GetLoadedCharacterVisual(character2).gameObject);
			CharacterManager.Instance.UnregisterCharacter(character);
			character.Unload();
			AssetManager.Instance.DeleteAsset(character);
		}
		CurrentHousehold.Unload();
		AssetManager.Instance.DeleteAsset(CurrentHouseholdGUID);
	}

	public List<ulong> GetOwnedLotsOfCharacterHousehold(ulong characterGUID)
	{
		return GetOwnedLotsOfCharacterHousehold(CharacterManager.Instance.GetCharacterByGUID(characterGUID));
	}

	public List<ulong> GetOwnedLotsOfCharacterHousehold(AssetCharacter character)
	{
		if (character == null || character.Household == null)
		{
			return null;
		}
		return character.Household.Data.OwnedLots;
	}

	public AssetHousehold GetHouseholdOwnerOfLot(ulong lotGUID)
	{
		foreach (AssetHousehold allHousehold in AllHouseholds)
		{
			foreach (ulong ownedLot in allHousehold.Data.OwnedLots)
			{
				if (ownedLot == lotGUID)
				{
					return allHousehold;
				}
			}
		}
		return null;
	}

	public AssetHousehold GetHouseholdOfCharacter(ulong characterGUID)
	{
		return GetHouseholdOfCharacter(CharacterManager.Instance.GetCharacterByGUID(characterGUID));
	}

	public AssetHousehold GetHouseholdOfCharacter(AssetCharacter character)
	{
		return character?.Household;
	}

	public AssetHousehold RefreshHousehold(ulong assetCharacterGUID)
	{
		foreach (AssetHousehold allHousehold in AllHouseholds)
		{
			if (allHousehold.Data.Characters.Contains(assetCharacterGUID))
			{
				return allHousehold;
			}
		}
		return null;
	}

	public void PlaceCharactersAtFrontLotSegment(List<AssetCharacter> characters, ulong lotGUID)
	{
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
		if (lotPerimeterZoneObjectByGUID == null)
		{
			return;
		}
		if (lotPerimeterZoneObjectByGUID.FrontSegmentIndex == -1)
		{
			lotPerimeterZoneObjectByGUID.FrontSegmentIndex = 0;
		}
		SegmentObject segment = lotPerimeterZoneObjectByGUID.Segments[lotPerimeterZoneObjectByGUID.FrontSegmentIndex].Segment;
		if (segment == null)
		{
			Debug.LogError($"Lot {lotGUID} missing front segment.");
			return;
		}
		ulong[] array = new ulong[characters.Count];
		for (int i = 0; i < characters.Count; i++)
		{
			array[i] = characters[i].GUID;
			SocialGroupManager.Instance.DeleteCharacter(characters[i].GUID);
			characters[i].Data.CurrentInteractionsInQueue.Clear();
			PathfindingManager.Instance.SetCharacterPathfindingDataToNull(characters[i]);
		}
		Vector3 center = segment.GetCenter();
		Vector3 normalized = (lotPerimeterZoneObjectByGUID.AveragePosition - center).normalized;
		center -= normalized;
		center.y = TerrainManager.Instance.GetHeightAtWorldPosition(center);
		foreach (SocialPlacementUnit item in SocialClusterManager.GetPositionsForCharactersByRuleAroundPoint(array, center, lotGUID, Settings.Get<SocialClusters>().GetPositionForCharactersRule).CharacterPlacement)
		{
			CharacterManager.Instance.GetCharacterByGUID(item.CharacterGUID).Data.Position = item.Position;
		}
	}

	public ZoneSegment GetLotNearestSegmentAt(ulong lotGUID, Vector3 position)
	{
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
		if (lotPerimeterZoneObjectByGUID == null)
		{
			return null;
		}
		return GetNearestSegmentAt(lotPerimeterZoneObjectByGUID.Segments, position);
	}

	public ZoneSegment GetNearestSegmentAt(List<ZoneSegment> segments, Vector3 position)
	{
		if (segments == null || segments.Count == 0)
		{
			return null;
		}
		ZoneSegment zoneSegment = segments[0];
		float num = Vector3.Distance(position, zoneSegment.Segment.GetCenter());
		for (int i = 1; i < segments.Count; i++)
		{
			float num2 = Vector3.Distance(position, segments[i].Segment.GetCenter());
			if (num2 < num)
			{
				num = num2;
				zoneSegment = segments[i];
			}
		}
		return zoneSegment;
	}

	public void SetIntroHousehold()
	{
		Needs needs = Settings.Get<Needs>();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetHousehold>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetHousehold assetHousehold = (AssetHousehold)assetsOfType.Item1[i];
			if (!assetHousehold.IsTutorialHousehold)
			{
				continue;
			}
			SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = assetHousehold.GUID;
			PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID = CurrentHousehold.Data.Characters;
			{
				foreach (ulong character2 in CurrentHousehold.Data.Characters)
				{
					AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
					character.IsPartOfTutorialHousehold = true;
					Need[] allNeeds = needs.AllNeeds;
					foreach (Need need in allNeeds)
					{
						NeedManager.Instance.ForceReliefNeed(need.GUID, character);
					}
				}
				break;
			}
		}
	}

	public void UnstuckHousehold()
	{
		SocialGroupData socialGroupData = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData;
		if (socialGroupData != null)
		{
			for (int i = 0; i < socialGroupData.SocialGroups.Count; i++)
			{
				SocialGroup socialGroup = socialGroupData.SocialGroups[i];
				bool flag = false;
				foreach (ulong item in socialGroup.CharactersInGroup)
				{
					foreach (ulong character in CurrentHousehold.Data.Characters)
					{
						if (item == character)
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					socialGroup.CharactersInGroup.Clear();
					socialGroupData.DirtySocialGroup.Add(socialGroup);
				}
			}
		}
		ulong lotGUID = 0uL;
		if (CurrentHousehold.Data.OwnedLots.Count > 0)
		{
			lotGUID = CurrentHousehold.Data.OwnedLots[0];
		}
		else
		{
			LotTypes lotTypes = Settings.Get<LotTypes>();
			foreach (AssetLot lot in LotManager.Instance.Lots)
			{
				LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lot.Data.LotTypeGUID);
				if (lotTypeByGUID != null && lotTypeByGUID.IntroDestination)
				{
					lotGUID = lot.GUID;
				}
			}
		}
		List<AssetCharacter> list = new List<AssetCharacter>();
		foreach (ulong character2 in CurrentHousehold.Data.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character2);
			if (characterByGUID != null)
			{
				characterByGUID.Data.CurrentRabbitHole = 0uL;
				CharacterManager.Instance.ResetCharacterInteractionsUncarryUnrestrict(characterByGUID);
				list.Add(characterByGUID);
			}
		}
		PlaceCharactersAtFrontLotSegment(list, lotGUID);
		HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera.FreeCamera;
		Vector3 position = list[0].Data.Position + freeCamera.LookTarget.transform.right * -1f;
		freeCamera.ZoomTo(position, 0.1f);
	}
}
