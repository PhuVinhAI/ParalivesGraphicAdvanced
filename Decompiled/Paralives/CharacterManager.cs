using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
	public CharacterVisual CharacterPrefab;

	public List<AssetCharacter> FakePhotoCharacters = new List<AssetCharacter>();

	public Dictionary<ulong, CharacterVisual> LoadedCharacterVisuals = new Dictionary<ulong, CharacterVisual>();

	public Dictionary<ulong, CharacterVisual> PhotoModeTemporaryAddedCharacterVisuals = new Dictionary<ulong, CharacterVisual>();

	public Dictionary<ulong, CharacterVisual> PhotoModeDuplicatedCharacterVisuals = new Dictionary<ulong, CharacterVisual>();

	public List<CharacterVisual> CharactersToDeformBones = new List<CharacterVisual>();

	private float _characterTextureQualityScale = -1f;

	public static CharacterManager Instance { get; set; }

	public List<AssetCharacter> Characters { get; set; } = new List<AssetCharacter>();

	public AssetCharacter GetPhotoModeCharacterByGUID(ulong GUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(GUID);
		if (character != null)
		{
			return character;
		}
		foreach (AssetCharacter fakePhotoCharacter in FakePhotoCharacters)
		{
			if (fakePhotoCharacter.GUID == GUID)
			{
				return fakePhotoCharacter;
			}
		}
		return null;
	}

	private void Awake()
	{
		Instance = this;
	}

	public CharacterVisual LoadCharacterVisual(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null || !character.IsVisibleInWorld)
		{
			return null;
		}
		CharacterVisual characterVisual = UnityEngine.Object.Instantiate(CharacterPrefab, base.transform);
		characterVisual.CharacterGUID = characterGUID;
		EquipmentManager.Instance.ComputeCharacterYOffset(character);
		characterVisual.transform.position = new Vector3(character.Data.Position.x, character.Visual.Data.CharacterYOffset, character.Data.Position.z);
		characterVisual.transform.rotation = character.Data.Rotation;
		LoadedCharacterVisuals.Add(characterGUID, characterVisual);
		return characterVisual;
	}

	public CharacterVisual GetLoadedCharacterVisual(ulong characterGUID)
	{
		if (LoadedCharacterVisuals.ContainsKey(characterGUID))
		{
			return LoadedCharacterVisuals[characterGUID];
		}
		if (PhotoModeTemporaryAddedCharacterVisuals.ContainsKey(characterGUID))
		{
			return PhotoModeTemporaryAddedCharacterVisuals[characterGUID];
		}
		return null;
	}

	public void ClearAllCharacters()
	{
		foreach (AssetCharacter character in Characters)
		{
			if (character.MustBeDeleted)
			{
				AssetManager.Instance.DeleteAsset(character);
			}
		}
		Characters.Clear();
		foreach (KeyValuePair<ulong, CharacterVisual> loadedCharacterVisual in LoadedCharacterVisuals)
		{
			UnityEngine.Object.Destroy(loadedCharacterVisual.Value.gameObject);
		}
		LoadedCharacterVisuals.Clear();
	}

	public CharacterVisual GetAnyLoadedCharacter()
	{
		using (Dictionary<ulong, CharacterVisual>.Enumerator enumerator = LoadedCharacterVisuals.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Value;
			}
		}
		return null;
	}

	public AssetCharacter GetCharacterFromVisual(ulong visual)
	{
		foreach (AssetCharacter character in Characters)
		{
			if (character.Visual.GUID == visual)
			{
				return character;
			}
		}
		return null;
	}

	public void RegisterCharacter(AssetCharacter assetCharacter)
	{
		if (assetCharacter.MustBeDeleted)
		{
			AssetManager.Instance.DeleteAsset(assetCharacter);
		}
		else if (assetCharacter.PremadeType == PremadeType.No)
		{
			Characters.Add(assetCharacter);
		}
	}

	public void UnregisterCharacter(AssetCharacter assetCharacter)
	{
		Characters.Remove(assetCharacter);
		LoadedCharacterVisuals.Remove(assetCharacter.GUID);
	}

	public void SaveCharacterAsPremade(ulong characterGUID, int playerOwnerIndex)
	{
		if (((AssetCharacter)AssetManager.Instance.GetAsset(characterGUID)).PremadeGUID != 0L)
		{
			UI.Get<UIPrompt>(playerOwnerIndex).Show("", "UIPrompt_PremadeOverwriteQuestion", new UIPromptData
			{
				ButtonText = "UIPrompt_PremadeOverwrite",
				CallbackAction = delegate
				{
					OverridePremade(characterGUID);
				}
			}, new UIPromptData
			{
				ButtonText = "UIPrompt_PremadeSaveAsNew",
				CallbackAction = delegate
				{
					SavePremadeAsNew(characterGUID);
				}
			}, new UIPromptData
			{
				ButtonText = "UIPrompt_Cancel"
			});
		}
		else
		{
			SavePremadeAsNew(characterGUID);
		}
	}

	private void OverridePremade(ulong characterGUID)
	{
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(characterGUID);
		_ = (AssetCharacter)AssetManager.Instance.GetAsset(assetCharacter.PremadeGUID);
		assetCharacter.TriggerSave();
		CharacterThumbnailManager.Instance.CreateRequest(characterGUID, 0uL, 0uL, 0uL, OnOverridePremadeThumbnailFinished, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
	}

	private void OnOverridePremadeThumbnailFinished(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
	{
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(characterAssetGUID);
		AssetCharacter assetCharacter2 = (AssetCharacter)AssetManager.Instance.GetAsset(assetCharacter.PremadeGUID);
		assetCharacter2.SaveThumbnailTexture(assetCharacter.ThumbnailTexture);
		assetCharacter2.Visual.Data = assetCharacter.Visual.Data;
		assetCharacter2.Visual.IsSaveDirty = true;
		AssetCharacterData data = assetCharacter2.Data.Copy();
		assetCharacter2.Data = assetCharacter.Data.GetDataForPremade();
		assetCharacter2.PatreonKey = assetCharacter.PatreonKey;
		assetCharacter2.PremadeTags = assetCharacter.PremadeTags;
		assetCharacter2.TriggerSave();
		AssetManager.Instance.WriteMetaFile(assetCharacter2);
		AssetManager.Instance.WriteMetaFile(assetCharacter);
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_PremadeParaOverwritten"));
		assetCharacter2.Data = data;
		assetCharacter2.Data.Gender = assetCharacter.Data.Gender;
	}

	private void SavePremadeAsNew(ulong characterGUID)
	{
		CharacterThumbnailManager.Instance.CreateRequest(characterGUID, 0uL, 0uL, 0uL, OnNewPremadeThumbnailCreated, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
	}

	private void OnNewPremadeThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
	{
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(characterAssetGUID);
		AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(ModManager.MainModGUID);
		string text = "PremadeCharacters/";
		string filePath = assetCharacter.FilePath;
		string destinationPath = assetMod.FilePath + "/" + text + assetCharacter.FileName;
		assetCharacter.TriggerSave();
		string json = JsonUtility.ToJson(assetCharacter.Data, prettyPrint: false);
		assetCharacter.Data = assetCharacter.Data.GetDataForPremade();
		assetCharacter.TriggerSave();
		AssetCharacter assetCharacter2 = (AssetCharacter)AssetManager.Instance.CopyAssetPackage(filePath, destinationPath, assetMod.GUID, autoLoad: false, changeChildAssetGUIDs: true, 0uL);
		assetCharacter2.PremadeType = PremadeType.PremadeCharacter;
		assetCharacter2.PatreonKey = assetCharacter.PatreonKey;
		assetCharacter2.PremadeTags = assetCharacter.PremadeTags;
		AssetManager.Instance.WriteMetaFile(assetCharacter2);
		AssetManager.Instance.RenameAsset(assetCharacter2.GUID, assetCharacter2.GUID.ToString());
		AssetManager.Instance.LoadAssetPackage(assetCharacter2.GUID);
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIGameBar_SaveCharacterAsPremade"));
		assetCharacter.PremadeGUID = assetCharacter2.GUID;
		AssetManager.Instance.WriteMetaFile(assetCharacter);
		assetCharacter.Data = JsonUtility.FromJson<AssetCharacterData>(json);
	}

	public void RandomizeCurrentCharacter(ulong characterGUID)
	{
		Settings.Get<Audio>().CharacterCreator.AudioCreateCreatorRandomize.Play();
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(characterGUID);
		if (assetCharacter.Visual.Data.MeshStatus == CharacterVisualComponentUpdateStatus.Idle && assetCharacter.Visual.Data.TextureStatus == CharacterVisualComponentUpdateStatus.Idle)
		{
			_ = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter).GUID;
			AssetCharacter randomPremadeCharacterAsset = GetRandomPremadeCharacterAsset(assetCharacter.Data.Gender, assetCharacter.Data.Age, assetCharacter.Data.CurrentSpeciesGUID, canUseExistingCharacters: false);
			if (randomPremadeCharacterAsset != null)
			{
				UndoRedoManager.Instance.AddAction(new RandomizeCharacterAction
				{
					CharacterGUID = characterGUID,
					PreviousVisualData = assetCharacter.Visual.Data.Copy(),
					NextVisualData = randomPremadeCharacterAsset.Visual.Data.Copy(),
					ActionID = UndoRedoManager.Instance.GenerateID(0)
				}, 0);
				assetCharacter.PremadeGUID = randomPremadeCharacterAsset.GUID;
				assetCharacter.Visual.Data = randomPremadeCharacterAsset.Visual.Data.Copy();
				assetCharacter.Visual.Data.IsTextureDirty = true;
				assetCharacter.Visual.Data.IsMeshCompositionDirty = true;
				assetCharacter.Visual.IsSaveDirty = true;
				EquipmentManager.Instance.ComputeCharacterYOffset(assetCharacter);
				Settings.Get<Audio>().General.AudioClick.Play();
				CharacterThumbnailManager.Instance.CreateRequest(characterGUID, 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
			}
		}
	}

	public ulong GetRandomPremadeCharacterGUID(ulong characterModel = 0uL, bool useDefaultLifestages = true, bool mustBePatronPremade = false)
	{
		List<ulong> list = new List<ulong>();
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(characterModel);
		if (modelByGUID != null && modelByGUID.DefaultLifestages != null)
		{
			list.AddRange(modelByGUID.DefaultLifestages.GetEnumerable());
		}
		List<ulong> list2 = new List<ulong>();
		foreach (AssetCharacter character in Characters)
		{
			list2.Add(character.PremadeGUID);
		}
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		List<ulong> list3 = new List<ulong>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = assetsOfType.Item1[i] as AssetCharacter;
			if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !assetCharacter.IsDummy && !assetCharacter.DoNotLoadVisual && (characterModel == 0L || assetCharacter.Data.CurrentCharacterModelGUID == characterModel) && (!useDefaultLifestages || list.Count <= 0 || list.Contains(LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter).GUID)) && !list2.Contains(assetCharacter.GUID) && (!mustBePatronPremade || !(assetCharacter.PatreonKey == "")) && !assetCharacter.PrivatePatreonCharacter)
			{
				list3.Add(assetCharacter.GUID);
			}
		}
		if (list3.Count == 0)
		{
			return 0uL;
		}
		return list3[UnityEngine.Random.Range(0, list3.Count)];
	}

	public List<ulong> GetAllCharactersInPatreonHousehold(string patreonKey)
	{
		List<ulong> list = new List<ulong>();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = (AssetCharacter)assetsOfType.Item1[i];
			if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !(assetCharacter.PatreonKey == "") && !(assetCharacter.PatreonKey != patreonKey))
			{
				list.Add(assetCharacter.GUID);
			}
		}
		return list;
	}

	public AssetCharacter GetRandomPremadeCharacterAsset(ulong genderGUID, float age, ulong speciesGUID, bool canUseExistingCharacters)
	{
		ulong gUID = LifeStageManager.Instance.GetLifeStageAtAge(Mathf.RoundToInt(age), speciesGUID).GUID;
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		List<ulong> list = new List<ulong>();
		List<AssetCharacter> list2 = new List<AssetCharacter>();
		Genders genders = Settings.Get<Genders>();
		if (!canUseExistingCharacters)
		{
			foreach (AssetCharacter character in Characters)
			{
				list.Add(character.PremadeGUID);
			}
		}
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = assetsOfType.Item1[i] as AssetCharacter;
			if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !assetCharacter.IsDummy && !assetCharacter.DoNotLoadVisual && (canUseExistingCharacters || !list.Contains(assetCharacter.GUID)) && (genderGUID == 0L || genderGUID == genders.OtherGender || assetCharacter.Data.Gender == genderGUID) && LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter).GUID == gUID && !assetCharacter.PrivatePatreonCharacter)
			{
				list2.Add(assetCharacter);
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		return list2[UnityEngine.Random.Range(0, list2.Count)];
	}

	public void CreateNewCharacterInSavedGameFromGenetics(int playerIndex, ulong modelGUID)
	{
		UI.Get<UICreateCharacterFromGenetics>(playerIndex).ShowAndCreateCharacter(modelGUID);
		UndoRedoManager.Instance.ClearStack(playerIndex);
	}

	public void SetGenderOrRandom(AssetCharacter character, ulong gender)
	{
		Genders genders = Settings.Get<Genders>();
		Gender genderByGUID = genders.GetGenderByGUID(gender);
		if (genderByGUID == null)
		{
			List<ulong> list = new List<ulong>();
			Gender[] allGenders = genders.AllGenders;
			foreach (Gender gender2 in allGenders)
			{
				if (gender2.GUID != genders.OtherGender)
				{
					list.Add(gender2.GUID);
				}
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			gender = list[index];
			genderByGUID = genders.GetGenderByGUID(gender);
		}
		character.Data.Gender = gender;
		Actor voiceActorByGUID = VoiceOverManager.Instance.GetVoiceActorByGUID(genderByGUID.DefaultVoiceActor);
		if (voiceActorByGUID != null)
		{
			character.Data.VoiceActor = voiceActorByGUID.GUID;
		}
	}

	public AssetCharacter CreateNewCharacterByPremadeGUID(ulong premadeGUID, AssetHousehold createInHousehold = null, bool clearName = false, bool setPersonality = false, int playerIndex = -1)
	{
		string obj = ((createInHousehold != null) ? createInHousehold.FilePath : SavedGameManager.Instance.CurrentSavedGame.FilePath);
		ulong parentPackageGUID = createInHousehold?.GUID ?? SavedGameManager.Instance.CurrentSavedGameGUID;
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(premadeGUID);
		string filePath = assetCharacter.FilePath;
		string destinationPath = obj + "/" + assetCharacter.FileName;
		AssetCharacter assetCharacter2 = (AssetCharacter)AssetManager.Instance.CopyAssetPackage(filePath, destinationPath, parentPackageGUID, autoLoad: false, changeChildAssetGUIDs: true, 0uL);
		assetCharacter2.PremadeType = PremadeType.No;
		assetCharacter2.PremadeGUID = premadeGUID;
		AssetManager.Instance.WriteMetaFile(assetCharacter2);
		AssetManager.Instance.RenameAsset(assetCharacter2.GUID, assetCharacter2.GUID.ToString());
		assetCharacter2.TriggerLoadProcess();
		assetCharacter2.MustBeDeleted = true;
		AssetManager.Instance.WriteMetaFile(assetCharacter2);
		AssetCharacter character = AssetManager.Instance.GetCharacter(assetCharacter2.GUID);
		character.ReleaseVisual();
		character.Data.TimeCreated = ParaTime.TotalMinutes;
		character.Visual.Data.IsAutoEquipedDirty = true;
		character.Visual.Data.IsTextureDirty = true;
		character.Visual.Data.IsMeshCompositionDirty = true;
		character.Visual.Data.IsStandaloneItemsDirty = true;
		AssetManager.Instance.WriteMetaFile(character.Visual);
		float characterYOffset = character.Visual.Data.CharacterYOffset;
		if (clearName)
		{
			assetCharacter2.Data.FirstName = "";
			assetCharacter2.Data.LastName = "";
			assetCharacter2.Data.MiddleName = "";
			assetCharacter2.Data.HasMiddleName = false;
			assetCharacter2.Data.NickName = "";
			assetCharacter2.Data.HasNickName = false;
		}
		assetCharacter2.Data.Age = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter2).StartAge;
		if (!(assetCharacter2.Data.Age < (float)Settings.Get<LifeStages>().GetLifeStageByGUID(Settings.Get<LifeStages>().TeenLifeStage).StartAge))
		{
			Gender genderByGUID = Settings.Get<Genders>().GetGenderByGUID(assetCharacter2.Data.Gender);
			Actor voiceActorByGUID = VoiceOverManager.Instance.GetVoiceActorByGUID(genderByGUID.DefaultVoiceActor);
			if (voiceActorByGUID != null)
			{
				assetCharacter2.Data.VoiceActor = voiceActorByGUID.GUID;
			}
		}
		if (setPersonality)
		{
			UnityEngine.Random.InitState((int)premadeGUID);
			PersonalityManager.Instance.RandomizePersonality(assetCharacter2);
			UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
		}
		if (createInHousehold != null)
		{
			createInHousehold.Data.Characters.Add(assetCharacter2.GUID);
			createInHousehold.IsSaveDirty = true;
			createInHousehold.TriggerSave();
			if (createInHousehold == HouseholdManager.Instance.CurrentHousehold)
			{
				assetCharacter2.IsInHousehold = true;
			}
			if (createInHousehold.Data.OwnedLots.Count > 0)
			{
				ulong lotGUID = createInHousehold.Data.OwnedLots[0];
				HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(new List<AssetCharacter> { assetCharacter2 }, lotGUID);
			}
			else if (createInHousehold.Data.Characters.Count > 1)
			{
				Vector3 position = GetCharacterByGUID(createInHousehold.Data.Characters[0]).Data.Position;
				assetCharacter2.Data.Position = position + new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
			}
			else
			{
				Bounds terrainBounds = TerrainManager.Instance.Chunks.TerrainBounds;
				assetCharacter2.Data.Position = new float3(UnityEngine.Random.Range(terrainBounds.min.x, terrainBounds.max.x), characterYOffset, UnityEngine.Random.Range(terrainBounds.min.z, terrainBounds.max.z));
			}
		}
		else
		{
			Bounds terrainBounds2 = TerrainManager.Instance.Chunks.TerrainBounds;
			assetCharacter2.Data.Position = new float3(UnityEngine.Random.Range(terrainBounds2.min.x, terrainBounds2.max.x), characterYOffset, UnityEngine.Random.Range(terrainBounds2.min.z, terrainBounds2.max.z));
		}
		if (playerIndex != -1)
		{
			UndoRedoManager.Instance.ClearStack(playerIndex);
		}
		CharacterThumbnailManager.Instance.CreateRequest(assetCharacter2.GUID, 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		return assetCharacter2;
	}

	public ulong CreateNewCharacterInSavedGame(int playerIndex)
	{
		ulong randomPremadeCharacterGUID = GetRandomPremadeCharacterGUID(0uL);
		if (randomPremadeCharacterGUID == 0L)
		{
			Debug.LogError("Could not create character. No premade character found in main mod.");
			return 0uL;
		}
		AssetCharacter assetCharacter = CreateNewCharacterByPremadeGUID(randomPremadeCharacterGUID, HouseholdManager.Instance.CurrentHousehold);
		SelectCharacter(assetCharacter.GUID, playerIndex);
		return assetCharacter.GUID;
	}

	public void SelectCharacter(ulong characterGUID, int playerIndex, bool force = false)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		Player player = hybridPlayer.Player;
		if (force || player.CanChangeCharacterSelection())
		{
			hybridPlayer.CharacterVisualInEdition.CharacterGUID = characterGUID;
			player.SelectedCharactersGUID = new List<ulong> { characterGUID };
		}
	}

	public void AddSelectedCharacter(ulong characterGUID, int playerIndex)
	{
		Player player = PlayerManager.Instance.Players[playerIndex];
		if (player.CanChangeCharacterSelection())
		{
			List<ulong> selectedCharactersGUID = player.SelectedCharactersGUID;
			if (!selectedCharactersGUID.Contains(characterGUID))
			{
				selectedCharactersGUID.Add(characterGUID);
			}
		}
	}

	public void ClearCharacterSelection(int playerIndex, bool force = false)
	{
		Player player = PlayerManager.Instance.Players[playerIndex];
		if (player.CanChangeCharacterSelection() || force)
		{
			player.SelectedCharactersGUID.Clear();
		}
	}

	public void SelectAllCharactersInHousehold(int playerIndex)
	{
		Player player = PlayerManager.Instance.Players[playerIndex];
		if (!player.CanChangeCharacterSelection())
		{
			return;
		}
		player.SelectedCharactersGUID.Clear();
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			player.SelectedCharactersGUID.Add(character);
		}
	}

	public void UnselectCharacter(ulong characterGUID, int playerIndex)
	{
		Player player = PlayerManager.Instance.Players[playerIndex];
		if (!player.CanChangeCharacterSelection())
		{
			return;
		}
		List<ulong> selectedCharactersGUID = player.SelectedCharactersGUID;
		selectedCharactersGUID.Remove(characterGUID);
		if (!HasAtLeastOneCurrentHouseholdCharacter(selectedCharactersGUID))
		{
			for (int num = selectedCharactersGUID.Count - 1; num >= 0; num--)
			{
				selectedCharactersGUID.RemoveAt(num);
			}
		}
	}

	public bool HasAtLeastOneCurrentHouseholdCharacter(List<ulong> characters)
	{
		if (HouseholdManager.Instance.CurrentHousehold == null)
		{
			return false;
		}
		List<ulong> characters2 = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		foreach (ulong character in characters)
		{
			if (characters2.Contains(character))
			{
				return true;
			}
		}
		return false;
	}

	public AssetCharacter CreateCharacterByModelGUID(ulong characterModelGUID)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.CreateNewAssetPackage(currentHousehold.FilePath, "character", currentHousehold.GUID);
		assetCharacter.TriggerLoadProcess();
		AssetCharacter character = AssetManager.Instance.GetCharacter(assetCharacter.GUID);
		character.ReleaseVisual();
		character.Visual.Data.IsAutoEquipedDirty = true;
		character.Visual.Data.IsTextureDirty = true;
		character.Visual.Data.IsMeshCompositionDirty = true;
		character.Visual.Data.IsStandaloneItemsDirty = true;
		character.Data.Position = new float3(UnityEngine.Random.Range(0f, 20f), 0f, UnityEngine.Random.Range(0f, 20f));
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			ulong lotGUID = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots[0];
			HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(new List<AssetCharacter> { assetCharacter }, lotGUID);
		}
		character.Data.TimeCreated = ParaTime.TotalMinutes;
		character.PremadeGUID = 0uL;
		character.Data.CurrentCharacterModelGUID = characterModelGUID;
		CharacterModel[] models = Settings.Get<CharacterModels>().Models;
		foreach (CharacterModel characterModel in models)
		{
			if (characterModel.GUID == characterModelGUID)
			{
				character.Data.CurrentSpeciesGUID = characterModel.SpeciesGUID;
			}
		}
		character.IsSaveDirty = true;
		character.Visual.IsSaveDirty = true;
		character.TriggerSave();
		HouseholdManager.Instance.CurrentHousehold.Data.Characters.Add(assetCharacter.GUID);
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		HouseholdManager.Instance.CurrentHousehold.TriggerSave();
		return character;
	}

	public void DeleteCharacter(int playerOwnerIndex, ulong characterGUID, bool fromCancel = false)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(character);
		if (householdOfCharacter != null)
		{
			householdOfCharacter.Data.Characters.Remove(characterGUID);
			householdOfCharacter.IsSaveDirty = true;
			householdOfCharacter.TriggerSave();
		}
		SocialGroupManager.Instance.DeleteCharacter(characterGUID);
		bool num = PlayerManager.Instance.GetHybridPlayer(playerOwnerIndex).Player.GetSelectedCharacterGUID() == characterGUID;
		CharacterVisual loadedCharacterVisual = GetLoadedCharacterVisual(characterGUID);
		if (loadedCharacterVisual != null)
		{
			UnityEngine.Object.Destroy(loadedCharacterVisual.gameObject);
		}
		if (character != null)
		{
			if (character.Data.CarriedByCharacterGUID != 0)
			{
				AssetManager.Instance.GetCharacter(character.Data.CarriedByCharacterGUID).Data.CarryingCharacterGUID = 0uL;
			}
			UnregisterCharacter(character);
			character.Unload();
			AssetManager.Instance.DeleteAsset(character);
		}
		if (num && householdOfCharacter.Data.Characters.Count > 0 && !fromCancel)
		{
			ulong characterGUID2 = householdOfCharacter.Data.Characters[0];
			SelectCharacter(characterGUID2, playerOwnerIndex);
			PlayerSelectionManager.SwitchCharacterInEditon(playerOwnerIndex, characterGUID2);
		}
		if (!fromCancel)
		{
			UndoRedoManager.Instance.ClearStack(playerOwnerIndex);
		}
	}

	public bool IsCharacterInEdition(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character.GetSelectingPlayer() == -1)
		{
			return false;
		}
		if (PlayerManager.Instance.Players[character.GetSelectingPlayer()].State == GameStates.CharacterCreator)
		{
			return true;
		}
		return false;
	}

	public CharacterVisual GetCharacterCreatorVisual(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null || character.GetSelectingPlayer() == -1)
		{
			return null;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(character.GetSelectingPlayer());
		if (hybridPlayer.Player.State == GameStates.CharacterCreator)
		{
			return hybridPlayer.CharacterVisualInEdition;
		}
		return null;
	}

	public int GetNumberOfCharactersInHousehold()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return 0;
		}
		return HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count;
	}

	public AssetCharacter GetCharacterByGUID(ulong characterGUID)
	{
		return AssetManager.Instance.GetCharacter(characterGUID);
	}

	public void RefreshMetRequirements(AssetCharacter character)
	{
		if (character == null)
		{
			return;
		}
		CharacterRequirements characterRequirements = Settings.Get<CharacterRequirements>();
		ContextData data = new ContextData
		{
			CharacterGUID = character.GUID
		};
		character.CharacterRequirementsMet.Clear();
		CharacterRequirement[] allCharacterRequirements = characterRequirements.AllCharacterRequirements;
		foreach (CharacterRequirement characterRequirement in allCharacterRequirements)
		{
			if (characterRequirement.ContextRequirements == null)
			{
				continue;
			}
			bool flag = true;
			ContextRequirement[] contextRequirements = characterRequirement.ContextRequirements;
			foreach (ContextRequirement contextRequirement in contextRequirements)
			{
				if (!contextRequirement.Evaluator.Evaluate(contextRequirement, data) == contextRequirement.MustBeTrue)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				character.CharacterRequirementsMet.Add(characterRequirement.GUID);
			}
		}
	}

	public bool CharacterHasCharacterRequirement(ulong characterGUID, ulong characterRequirementGUID)
	{
		if (characterRequirementGUID == 0L)
		{
			return true;
		}
		AssetCharacter characterByGUID = GetCharacterByGUID(characterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		return CharacterHasCharacterRequirement(characterByGUID, characterRequirementGUID);
	}

	public bool CharacterHasCharacterRequirement(AssetCharacter character, ulong characterRequirementGUID)
	{
		if (characterRequirementGUID == 0L)
		{
			return true;
		}
		if (!character.RefreshedCharacterRequirements)
		{
			character.RefreshedCharacterRequirements = true;
			RefreshMetRequirements(character);
		}
		return character.CharacterRequirementsMet.Contains(characterRequirementGUID);
	}

	public bool AnyCharacterHasCharacterRequirement(ulong[] charactersGUID, ulong characterRequirement)
	{
		if (characterRequirement == 0L)
		{
			return true;
		}
		foreach (ulong num in charactersGUID)
		{
			if (num != 0L && CharacterHasCharacterRequirement(num, characterRequirement))
			{
				return true;
			}
		}
		return false;
	}

	public void StopCarryingCharacterOnFloor(AssetCharacter carryingCharacter, AssetCharacter carriedCharacter, float angleOffset)
	{
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		CharacterBodyLocator locatorByGUID = characterBodyLocators.GetLocatorByGUID(characterBodyLocators.LocatorToHoldCharacters);
		Vector3 item = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(Instance.GetLoadedCharacterVisual(carryingCharacter.GUID), locatorByGUID).Item1;
		PathfindingManager.GroundCastResult groundCastResult = PathfindingManager.GroundCastAtWorldPositionByRaycast(item + Vector3.up * 0.1f);
		Vector3 vector = (groundCastResult.Hit ? groundCastResult.HitPosition : item);
		Vector3 forward = carryingCharacter.Data.Position - vector;
		forward.y = 0f;
		Quaternion rotation = Quaternion.LookRotation(forward);
		rotation *= Quaternion.Euler(0f, angleOffset, 0f);
		carriedCharacter.Data.CarriedState = CharacterCarriedStates.None;
		carriedCharacter.Data.CarriedLocatorStateStartTime = Time.time;
		carriedCharacter.Data.Position = vector;
		carriedCharacter.Data.Rotation = rotation;
		carriedCharacter.Data.CarriedByCharacterGUID = 0uL;
		if (carryingCharacter != null)
		{
			carryingCharacter.Data.CarryingCharacterGUID = 0uL;
		}
	}

	public void SwitchCharacterFromCarriedToRestrictToItemProcessor(AssetCharacter carryingCharacter, AssetCharacter carriedCharacter, ItemIDAndSlotOption UsedItem, ulong itemLocatorTagGUID)
	{
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		CharacterBodyLocator locatorByGUID = characterBodyLocators.GetLocatorByGUID(characterBodyLocators.LocatorToHoldCharacters);
		Vector3 item = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(Instance.GetLoadedCharacterVisual(carryingCharacter.GUID), locatorByGUID).Item1;
		Quaternion rotation = Instance.GetLoadedCharacterVisual(carriedCharacter.GUID).transform.rotation;
		carriedCharacter.Data.CarriedState = CharacterCarriedStates.None;
		carriedCharacter.Data.CarriedLocatorStateStartTime = Time.time;
		carriedCharacter.Data.Position = item;
		carriedCharacter.Data.Rotation = rotation;
		carriedCharacter.Data.CarriedByCharacterGUID = 0uL;
		if (UsedItem.IsSomeValue)
		{
			carriedCharacter.Data.RestrictedOnItem = UsedItem;
			TeleportToItemLocator(carriedCharacter, UsedItem, itemLocatorTagGUID);
		}
		else
		{
			carriedCharacter.Data.RestrictedOnItem = ItemIDAndSlotOption.None;
			Debug.LogError("SwitchCharacterFromCarriedToRestriectToItemProcessor requires carryingCharacter (" + carryingCharacter.Data.FullName + ") to have a usedItem.");
		}
		carryingCharacter.Data.CarryingCharacterGUID = 0uL;
	}

	public void TeleportToItemLocator(AssetCharacter characterAsset, ItemIDAndSlotOption targetItem, ulong itemLocatorTagGUID)
	{
		if (targetItem.IsSome(out var value) && value.ItemSlotGUID.Count != 0)
		{
			ulong slotGUID = value.ItemSlotGUID[0];
			List<LocatorData> itemLocatorsByGUID = ItemLocatorManager.Instance.GetItemLocatorsByGUID(value.ItemInstanceID, itemLocatorTagGUID, characterAsset.Visual.Data.CharacterHeight, characterAsset.Data.CurrentCharacterModelGUID, slotGUID);
			if (itemLocatorsByGUID.Count > 0)
			{
				characterAsset.Data.Position = itemLocatorsByGUID[0].Position;
				characterAsset.Data.Rotation = itemLocatorsByGUID[0].Rotation;
			}
		}
	}

	public bool RefreshCharacterLifestage(AssetCharacter character, bool doRefreshVisual = false, bool checkForCarrying = true)
	{
		bool flag = false;
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, currentLifeStageOfCharacter.CharacterCreatorAgeSlider);
		LifeStage lifeStageAtAge = LifeStageManager.Instance.GetLifeStageAtAge(Mathf.RoundToInt(characterSliderValue * 100f), character.Data.CurrentSpeciesGUID);
		character.GetCurrentCharacterModel();
		bool flag2 = character.Data.CurrentCharacterModelGUID != currentLifeStageOfCharacter.CharacterModelToUseAtThisStage;
		if (flag2)
		{
			character.Data.CurrentCharacterModelGUID = currentLifeStageOfCharacter.CharacterModelToUseAtThisStage;
			if (IsCharacterInEdition(character.GUID))
			{
				GetCharacterCreatorVisual(character.GUID).ResetObjects();
			}
			CharacterVisual loadedCharacterVisual = Instance.GetLoadedCharacterVisual(character.GUID);
			if (loadedCharacterVisual != null)
			{
				loadedCharacterVisual.ResetObjects();
			}
		}
		int startAge = currentLifeStageOfCharacter.StartAge;
		float lifeStageDurationInYears = LifeStageManager.Instance.GetLifeStageDurationInYears(currentLifeStageOfCharacter, character.Data.CurrentSpeciesGUID);
		float num = (character.Data.Age - (float)startAge) / lifeStageDurationInYears;
		float nextGrowthSpurt = LifeStageManager.Instance.GetNextGrowthSpurt(currentLifeStageOfCharacter, character.Data.LastGrowthSpurtHad);
		if (num >= nextGrowthSpurt)
		{
			character.Data.LastGrowthSpurtHad = nextGrowthSpurt;
			doRefreshVisual = true;
		}
		if (lifeStageAtAge != currentLifeStageOfCharacter)
		{
			SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
			OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
			OutfitLifeStage outfitLigeStageByLifeStage2 = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(lifeStageAtAge.GUID);
			if (outfitLigeStageByLifeStage != outfitLigeStageByLifeStage2)
			{
				OutfitManager.Instance.ChangeCurrentOutfitForLifeStage(character, outfitLigeStageByLifeStage);
			}
			List<SaveDataCharacterEquipment> currentEquipment = currentCharacterModel.CurrentEquipment;
			EquipmentManager.Instance.SetEquipments(character, currentEquipment);
			AddAutoEquipmentByLifeStage(character, currentEquipment);
			flag = true;
			doRefreshVisual = true;
			character.Data.LastGrowthSpurtHad = 0f;
			if (PlayerManager.Instance.HybridPlayer1.Player.State == GameStates.LiveMode && lifeStageAtAge.StartAge < currentLifeStageOfCharacter.StartAge && !PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
			{
				string customString = TranslationManager.Get("LifeStage_" + currentLifeStageOfCharacter.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(character));
				NotificationManager.Instance.ShowNotification(new NotificationData
				{
					NotificationGUID = Settings.Get<LifeStages>().NotificationLifestageUp,
					CharacterGUIDs = new ulong[1] { character.GUID },
					CustomString = customString
				});
			}
		}
		if (doRefreshVisual)
		{
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, currentLifeStageOfCharacter.CharacterCreatorAgeSlider, character.Data.Age * 0.01f);
			CharacterThumbnailManager.Instance.CreateRequest(character.GUID, 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
			CharacterHeightManager.Instance.ResetHeight(character.Visual.GUID);
		}
		if (flag2 && character.Visual.Data.IsCreatedFromGenetics)
		{
			GeneticsManager.Instance.PhenotypeToPAM(character.GetCurrentSpecies().Genome, character, character.GetSelectingPlayer());
		}
		if (flag && checkForCarrying)
		{
			bool flag3 = ReleaseFromCarrying(character);
			if (ReleaseFromRestrictedItem(character) || flag3)
			{
				PathfindingManager.Instance.Unstuck(character);
			}
			CheckForInteractionValidityWithNewLifestage(character);
		}
		return flag;
	}

	private void AddAutoEquipmentByLifeStage(AssetCharacter character, List<SaveDataCharacterEquipment> equipments)
	{
		EquipmentManager instance = EquipmentManager.Instance;
		CharacterCreatorTags tagSettings = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements requirementSettings = Settings.Get<CharacterRequirements>();
		List<ulong> list = new List<ulong>();
		foreach (SaveDataCharacterEquipment equipment in equipments)
		{
			EquipmentItem equipmentPieceByGUID = instance.GetEquipmentPieceByGUID(equipment.EquipmentGUID);
			if (equipmentPieceByGUID == null || equipmentPieceByGUID.Tags == null)
			{
				continue;
			}
			UlongAndGuid[] tags = equipmentPieceByGUID.Tags;
			foreach (UlongAndGuid ulongAndGuid in tags)
			{
				if (!list.Contains(ulongAndGuid))
				{
					list.Add(ulongAndGuid);
				}
			}
		}
		Dictionary<ulong, List<ulong>> dictionary = new Dictionary<ulong, List<ulong>>();
		EquipmentItem[] equipmentItems = Settings.Get<Equipment>().EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if ((equipmentItem.AutoEquipHasAdditionalRequirements && !instance.ProcessRequirementForAutoEquipItems(character.GUID, equipmentItem, tagSettings, requirementSettings)) || equipmentItem.AutoEquipWhenLifeStageChangedIfTagIsEmpty == 0L || list.Contains(equipmentItem.AutoEquipWhenLifeStageChangedIfTagIsEmpty))
			{
				continue;
			}
			if (equipmentItem.AutoEquipRandomlyWhenLifeStageChangedIfEmptyTag)
			{
				if (dictionary.ContainsKey(equipmentItem.AutoEquipIfTagIsEmpty))
				{
					dictionary[equipmentItem.AutoEquipIfTagIsEmpty].Add(equipmentItem.GUID);
					continue;
				}
				dictionary.Add(equipmentItem.AutoEquipIfTagIsEmpty, new List<ulong> { equipmentItem.GUID });
			}
			else
			{
				instance.EquipOrUnequipEquipment(character, equipmentItem.GUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
			}
		}
		foreach (ulong key in dictionary.Keys)
		{
			List<ulong> list2 = dictionary[key];
			UnityEngine.Random.InitState((int)character.GUID);
			int index = UnityEngine.Random.Range(0, list2.Count);
			UnityEngine.Random.InitState((int)DateTime.Now.Ticks);
			ulong equipmentGUID = list2[index];
			EquipmentManager.Instance.EquipOrUnequipEquipment(character, equipmentGUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
		}
	}

	public void ReloadCharacterVisual(AssetCharacter character)
	{
		character.IsVisualLoaded = true;
		CharacterVisual loadedCharacterVisual = GetLoadedCharacterVisual(character.GUID);
		if (loadedCharacterVisual != null)
		{
			loadedCharacterVisual.gameObject.SetActive(value: true);
		}
		else
		{
			LoadCharacterVisual(character.GUID);
		}
	}

	public void ReloadCharacterVisual(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character != null)
		{
			ReloadCharacterVisual(character);
		}
	}

	public void UnloadCharacterVisual(AssetCharacter character, bool clearCurrentInteractions = true)
	{
		CharacterVisual loadedCharacterVisual = GetLoadedCharacterVisual(character.GUID);
		if (clearCurrentInteractions)
		{
			character.Data.CurrentInteractionsInQueue.Clear();
		}
		SocialGroup socialGroup = character.SocialGroup;
		if (socialGroup != null && socialGroup.CharactersInGroup.Count > 1)
		{
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(socialGroup, character.GUID);
		}
		if (loadedCharacterVisual != null)
		{
			loadedCharacterVisual.gameObject.SetActive(value: false);
		}
		if (character.Data.CarriedByCharacterGUID != 0L)
		{
			AssetCharacter characterByGUID = GetCharacterByGUID(character.Data.CarriedByCharacterGUID);
			character.Data.CarriedState = CharacterCarriedStates.None;
			character.Data.CarriedLocatorStateStartTime = Time.time;
			character.Data.CarriedByCharacterGUID = 0uL;
			if (characterByGUID != null)
			{
				characterByGUID.Data.CarryingCharacterGUID = 0uL;
			}
		}
		character.IsVisualLoaded = false;
	}

	public void UnloadCharacterVisual(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character != null)
		{
			UnloadCharacterVisual(character);
		}
	}

	public CharacterName GetRandomCharacterName(AssetCharacter character, bool useGender, bool canUseCopyrighted)
	{
		CharacterName[] allNames = Settings.Get<CharacterNames>().AllNames;
		Genders genders = Settings.Get<Genders>();
		List<CharacterName> list = new List<CharacterName>();
		CharacterName[] array = allNames;
		foreach (CharacterName characterName in array)
		{
			if (characterName.Species == character.Data.CurrentSpeciesGUID && (!useGender || character.Data.Gender == genders.OtherGender || characterName.Gender == character.Data.Gender) && !(characterName.FirstName == character.Data.FirstName) && !(characterName.LastName == character.Data.LastName) && (!characterName.IsCopyrighted || canUseCopyrighted))
			{
				list.Add(characterName);
			}
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public string GetLiveModeDebugCharacterTooltip(AssetCharacter character)
	{
		Autonomy autonomy = Settings.Get<Autonomy>();
		LotTypes lotTypes = Settings.Get<LotTypes>();
		Personalities personalities = Settings.Get<Personalities>();
		Occupations occupations = Settings.Get<Occupations>();
		AssetCharacterData data = character.Data;
		string text = ((data.FullName == " ") ? character.GUID.ToString() : (data.FullName + "\n" + ((character.PatreonKey == "") ? "" : ("\n[Is from patron " + character.PatreonKey + "]\n\n")) + data.TownAutonomyDestinationState.ToString() + "\n\n"));
		if (data.Personality != null)
		{
			foreach (PersonalityTraitSaveData personalityTrait in data.Personality.PersonalityTraits)
			{
				PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
				text += personalityTraitByGUID.DisplayName;
				if (personalityTraitByGUID.Type == PersonalityTraitType.Stat)
				{
					text = text + "(" + personalityTrait.Points + ")";
				}
				text += "\n";
				if (personalityTrait.Evolutions != null && personalityTrait.Evolutions.Length != 0)
				{
					UlongAndGuid[] evolutions = personalityTrait.Evolutions;
					foreach (UlongAndGuid ulongAndGuid in evolutions)
					{
						text = text + personalities.GetPersonalityTraitByGUID(ulongAndGuid).DisplayName + "\n";
					}
				}
			}
		}
		if (data.Occupations != null)
		{
			bool flag = false;
			foreach (AssetCharacterOccupationData occupation in data.Occupations)
			{
				if (occupation.IsActive)
				{
					if (!flag)
					{
						flag = true;
						text += "\n";
					}
					string formattedTime = ParaTime.GetFormattedTime(occupation.ChosenScheduleHours.StartTime);
					string formattedTime2 = ParaTime.GetFormattedTime(occupation.ChosenScheduleHours.StartTime + occupation.ChosenScheduleHours.Duration);
					string text2 = "";
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Monday))
					{
						text2 += "M ";
					}
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Tuesday))
					{
						text2 += "Tu ";
					}
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Wednesday))
					{
						text2 += "W ";
					}
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Thursday))
					{
						text2 += "Th ";
					}
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Friday))
					{
						text2 += "F ";
					}
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Saturday))
					{
						text2 += "Sa ";
					}
					if (occupation.ChosenScheduledDays.HasFlag(ScheduleDaysOfWeek.Sunday))
					{
						text2 += "Su ";
					}
					Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
					text = text + "Rank " + occupation.Level + " " + occupationByGUID.DisplayName + " at " + occupations.GetCompanyByGUID(occupationByGUID.Company).DisplayName + "\n";
					text = text + text2 + formattedTime + " - " + formattedTime2;
				}
			}
		}
		if (data.CurrentTownAutonomyRule != 0L)
		{
			text = text + "\n" + autonomy.GetTownAutonomyRuleByGUID(data.CurrentTownAutonomyRule).DisplayName;
			if (data.EndOfCurrentTownAutonomyAction != 0f)
			{
				text = text + " for " + Mathf.RoundToInt(data.EndOfCurrentTownAutonomyAction - ParaTime.TotalMinutes) + "m";
			}
		}
		UlongAndGuid[] currentCharacterAutonomyTags = AutonomyManager.Instance.GetCurrentCharacterAutonomyTags(character);
		string text3 = "";
		if (currentCharacterAutonomyTags != null && currentCharacterAutonomyTags.Length != 0)
		{
			UlongAndGuid[] evolutions = currentCharacterAutonomyTags;
			foreach (UlongAndGuid ulongAndGuid2 in evolutions)
			{
				text3 = text3 + Settings.Get<Autonomy>().GetAutonomyTagByGUID(ulongAndGuid2).DisplayName + " ";
			}
			text = text + "\nAutonomy tags: " + text3 + "\n";
		}
		SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(character);
		if (currentOutfit != null)
		{
			OutfitType outfitTypeByGUID = Settings.Get<CharacterOutfits>().GetOutfitTypeByGUID(currentOutfit.OutfitType);
			text = ((outfitTypeByGUID == null) ? (text + "\nNo specific outfit type \n") : (text + "\nCurrent outfit: " + outfitTypeByGUID.DisplayName + "\n"));
		}
		if (data.TownAutonomyDestinationState == TownAutonomyDestinationState.Idle || character.IsInHousehold)
		{
			if (!character.IsInHousehold && data.CurrentTownAutonomyTargetLot != 0L)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(character.Data.CurrentTownAutonomyTargetLot);
				if (lotByGUID != null)
				{
					LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
					if (lotTypeByGUID != null)
					{
						text = text + "\n\nTown autonomy current lot: " + data.CurrentTownAutonomyTargetLot + " (type: " + lotTypeByGUID.DisplayName + ")";
					}
				}
			}
			else if (data.OnLotPerimeterZone != null)
			{
				LotType lotTypeByGUID2 = lotTypes.GetLotTypeByGUID(data.OnLotPerimeterZone.GetLotTypeGUID());
				if (lotTypeByGUID2 != null)
				{
					text = text + "\n\nOn Lot Perimeter Zone: " + data.OnLotPerimeterZone.RealLotGUID + " (type: " + lotTypeByGUID2.DisplayName + ")";
				}
			}
		}
		if (data.CurrentTownAutonomyWalkPath.Count > 0)
		{
			string[] obj = new string[8]
			{
				text,
				"\n\nSteps in town autonomy walk: ",
				data.CurrentTownAutonomyWalkPath.Count.ToString(),
				" [",
				null,
				null,
				null,
				null
			};
			Vector3 vector = data.CurrentTownAutonomyWalkPath[0].From;
			obj[4] = vector.ToString();
			obj[5] = " -> ";
			vector = data.CurrentTownAutonomyWalkPath[0].To;
			obj[6] = vector.ToString();
			obj[7] = "]";
			text = string.Concat(obj);
		}
		if (character.IsInImpostorLot)
		{
			text += "\nIs in impostor";
		}
		SocialGroup socialGroup = character.SocialGroup;
		if (socialGroup != null)
		{
			text = text + "\n\nIn social group of size " + socialGroup.CharactersInGroup.Count;
		}
		string text4 = "";
		for (int j = 0; j < data.CurrentInteractionsInQueue.Count; j++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = data.CurrentInteractionsInQueue[j];
			if (assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.Pending && assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.ToBeStarted)
			{
				InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(assetCharacterDataInteraction.InteractionSettingGUID);
				if (text4 == "")
				{
					text4 = "\n\nRunning interactions: ";
				}
				text4 = text4 + interactionByGUID.DisplayName + " " + assetCharacterDataInteraction.Target.ToString();
			}
		}
		return text + text4;
	}

	public List<AssetCharacter> GetAllNPCs()
	{
		return Characters.Where((AssetCharacter c) => !c.IsInHousehold).ToList();
	}

	public void ResetTownAutonomy(AssetCharacter character)
	{
		character.Data.CurrentTownAutonomyDuration = 0f;
		character.Data.CurrentTownAutonomyRule = 0uL;
		character.Data.CurrentTownAutonomyWalkPath.Clear();
		character.Data.CurrentTownAutonomyTargetLot = 0uL;
		character.Data.LastUpdatedTownAutonomy = 0f;
		character.IsInImpostorLot = false;
		character.Data.EndOfCurrentTownAutonomyAction = 0f;
		character.Data.TownAutonomyDestinationState = TownAutonomyDestinationState.Idle;
		character.Data.CurrentTownAutonomyTargetsAnImpostor = false;
	}

	public ulong GetLotForCharacter(AssetCharacter assetCharacter, bool canCheckLastFrequentedLot = true)
	{
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		if (charactersInCurrentHousehold.Contains(assetCharacter.GUID))
		{
			LotPerimeterZoneObject onLotPerimeterZone = assetCharacter.Data.OnLotPerimeterZone;
			if (onLotPerimeterZone == null)
			{
				if (canCheckLastFrequentedLot)
				{
					return assetCharacter.Data.LastFrequentedLotGUID;
				}
				return 0uL;
			}
			return onLotPerimeterZone.RealLotGUID;
		}
		SocialGroup socialGroup = assetCharacter.SocialGroup;
		if (socialGroup == null)
		{
			return assetCharacter.Data.CurrentTownAutonomyTargetLot;
		}
		foreach (ulong item in socialGroup.CharactersInGroup)
		{
			if (charactersInCurrentHousehold.Contains(item))
			{
				return GetLotForCharacter(GetCharacterByGUID(item), canCheckLastFrequentedLot);
			}
		}
		return assetCharacter.Data.CurrentTownAutonomyTargetLot;
	}

	public Color GetColorToDisplayOnCharacterThumbnail(AssetCharacter character)
	{
		Emotions emotions = Settings.Get<Emotions>();
		bool flag = character.Data.IsAtDaycare || character.Data.CurrentOccupationIndex != -1;
		bool flag2 = character.Data.CurrentRabbitHole != 0;
		Color positiveEmotionColor = emotions.PositiveEmotionColor;
		if (PlayerManager.Instance.HybridPlayer1.Player.State == GameStates.CharacterCreator)
		{
			return positiveEmotionColor;
		}
		if (flag || flag2)
		{
			return Settings.Get<TownMap>().BackgroundColorForCharacterThumbnailInOccupation;
		}
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID != null && statusEffectByGUID.EmotionDisplay != EmotionDisplays.NotDisplayed && statusEffectByGUID.IsShownAsMainEmotion)
			{
				return (statusEffectByGUID.EmotionDisplay == EmotionDisplays.HasCustomBackground) ? statusEffectByGUID.BackgroundColor : ((statusEffectByGUID.EmotionDisplay == EmotionDisplays.DisplayedAsNegativeEmotion) ? emotions.NegativeEmotionColor : emotions.PositiveEmotionColor);
			}
		}
		ulong mainEmotion = EmotionManager.Instance.GetMainEmotion(character);
		if (mainEmotion == 0L)
		{
			return positiveEmotionColor;
		}
		Emotion emotionByGUID = emotions.GetEmotionByGUID(mainEmotion);
		if (emotionByGUID == null)
		{
			return positiveEmotionColor;
		}
		if (!emotionByGUID.OverridesBackgroundColor)
		{
			if (!emotionByGUID.IsPositiveEmotion)
			{
				return emotions.NegativeEmotionColor;
			}
			return emotions.PositiveEmotionColor;
		}
		return emotionByGUID.BackgroundColor;
	}

	public bool ReleaseFromCarrying(AssetCharacter character)
	{
		bool flag = false;
		if (character.Data.CarriedByCharacterGUID != 0)
		{
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(character.Data.CarriedByCharacterGUID);
			if (character2 == null)
			{
				return false;
			}
			foreach (AssetCharacterDataInteraction item in character2.Data.CurrentInteractionsInQueue)
			{
				item.State = AssetCharacterDataInteractionState.ToBeDeleted;
			}
			StopCarryingCharacterOnFloor(character2, character, 0f);
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(character2.GUID), character2.GUID);
			flag = true;
		}
		if (character.Data.CarryingCharacterGUID != 0)
		{
			AssetCharacter character3 = AssetManager.Instance.GetCharacter(character.Data.CarryingCharacterGUID);
			if (character3 == null)
			{
				return false;
			}
			foreach (AssetCharacterDataInteraction item2 in character3.Data.CurrentInteractionsInQueue)
			{
				item2.State = AssetCharacterDataInteractionState.ToBeDeleted;
			}
			StopCarryingCharacterOnFloor(character, character3, 0f);
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(character3.GUID), character3.GUID);
			flag = true;
		}
		if (flag)
		{
			foreach (AssetCharacterDataInteraction item3 in character.Data.CurrentInteractionsInQueue)
			{
				item3.State = AssetCharacterDataInteractionState.ToBeDeleted;
			}
			SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(character.GUID), character.GUID);
		}
		return flag;
	}

	public bool ReleaseFromRestrictedItem(AssetCharacter character)
	{
		bool result = false;
		CharacterCarrying.ItemCarryCharacter[] itemCarryingCharacter = Settings.Get<CharacterCarrying>().ItemCarryingCharacter;
		foreach (CharacterCarrying.ItemCarryCharacter itemCarryCharacter in itemCarryingCharacter)
		{
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.InteractionSettingGUID == itemCarryCharacter.DefaultInteractionWhileUsing)
				{
					item.State = AssetCharacterDataInteractionState.ToBeDeleted;
					result = true;
				}
			}
		}
		if (character.Data.RestrictedOnItem.IsSome(out var value))
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
			if (itemByInstanceID != null)
			{
				character.Data.Position = itemByInstanceID.transform.position;
				Vector3 forward = character.Data.Position - itemByInstanceID.transform.position;
				forward.y = 0f;
				Quaternion rotation = Quaternion.LookRotation(forward);
				character.Data.Rotation = rotation;
				result = true;
			}
		}
		character.Data.CarriedState = CharacterCarriedStates.None;
		character.Data.RestrictedOnItem = ItemIDAndSlotOption.None;
		return result;
	}

	public void CheckForInteractionValidityWithNewLifestage(AssetCharacter character)
	{
		character.RefreshedCharacterRequirements = false;
		Interactions interactions = Settings.Get<Interactions>();
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID == null)
			{
				item.State = AssetCharacterDataInteractionState.ToBeDeleted;
				continue;
			}
			if (interactionByGUID.CharacterRequirement != 0L && !CharacterHasCharacterRequirement(character, interactionByGUID.CharacterRequirement))
			{
				Release(item);
			}
			if (interactionByGUID.OtherCharacterRequirement != 0L && !CharacterHasCharacterRequirement(character, interactionByGUID.OtherCharacterRequirement))
			{
				Release(item);
			}
		}
		void Release(AssetCharacterDataInteraction interaction)
		{
			ReleaseFromCarrying(character);
			ReleaseFromRestrictedItem(character);
			interaction.State = AssetCharacterDataInteractionState.ToBeDeleted;
			PathfindingManager.Instance.Unstuck(character);
			character.Data.Rotation = Quaternion.identity;
			SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(character.GUID);
			if (characterCurrentSocialGroup != null)
			{
				foreach (ulong item2 in characterCurrentSocialGroup.CharactersInGroup)
				{
					foreach (AssetCharacterDataInteraction item3 in GetCharacterByGUID(item2).Data.CurrentInteractionsInQueue)
					{
						item3.State = AssetCharacterDataInteractionState.ToBeDeleted;
					}
				}
			}
		}
	}

	public void ProcessOutcomes(AssetCharacter character, AssetCharacterDataInteraction interaction, CurrentAction currentAction, ActionUnit action, ActionTiming timing, Action<string> logAction = null)
	{
		if (action.Outcomes == null || action.Outcomes.Length == 0)
		{
			return;
		}
		Outcome[] outcomes = action.Outcomes;
		foreach (Outcome outcome in outcomes)
		{
			if (outcome.Timing == ActionTiming.EndOrCancel)
			{
				if (timing != ActionTiming.End && timing != ActionTiming.Cancel)
				{
					continue;
				}
			}
			else if (outcome.Timing != timing)
			{
				continue;
			}
			if ((!outcome.TargetsSpecificCharacter || outcome.CharacterIndex == interaction.CharacterAnimationIndex) && (!outcome.TargetsCharacterCarrying || character.Data.CarryingCharacterGUID != 0L) && (!outcome.TargetsCharacterBeingCarried || character.Data.CarriedByCharacterGUID != 0L))
			{
				if (timing != ActionTiming.During)
				{
					logAction?.Invoke($"Processing outcome {outcome.Type} at {timing}");
				}
				OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
				{
					CharacterGUID = character.GUID,
					OtherCharacterGUID = interaction.TargetCharacterGUID,
					Timing = timing,
					ItemInstanceID = interaction.ItemInstanceID,
					LotGUID = interaction.LotGUID,
					Interaction = interaction
				});
			}
		}
	}

	public void ResetCharacterInteractionsUncarryUnrestrict(AssetCharacter character)
	{
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			item.State = AssetCharacterDataInteractionState.ToBeDeleted;
		}
		character.Data.CarryingCharacterGUID = 0uL;
		character.Data.CarriedByCharacterGUID = 0uL;
		character.Data.CarriedState = CharacterCarriedStates.None;
		character.Data.CarriedItemInstanceID = -1;
		character.Data.ItemCarryingState = ItemCarryingStates.None;
		character.Data.CarriedLocatorStateStartTime = 0f;
		character.Data.RestrictedOnItem = ItemIDAndSlotOption.None;
	}

	public float GetCharacterTextureQuality()
	{
		if (_characterTextureQualityScale == -1f)
		{
			_characterTextureQualityScale = Settings.Get<Performance>().GetTextureQualityByGUID(Settings.Get<Video>().CharacterTextureQuality).TextureSizeRatio;
		}
		return _characterTextureQualityScale;
	}
}
