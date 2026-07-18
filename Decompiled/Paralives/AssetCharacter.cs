using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class AssetCharacter : AssetPackage
{
	public const string CharacterFileExtension = "character";

	public bool IsVisibleInWorld = true;

	public bool IsThumbnailDummy;

	public bool IsMannequinDummy;

	public bool DoNotLoadVisual;

	public ulong PremadeGUID;

	public string PatreonKey = "";

	public bool PrivatePatreonCharacter;

	public ulong[] PremadeTags;

	private Texture2D _previousTexture;

	private bool _thumbnailDirty;

	private bool _isCharacterVisualLoaded;

	private AssetCharacterVisual _assetCharacterVisual;

	private bool _isCharacterDataLoaded;

	private AssetCharacterData _data;

	private AssetCharacterVisual _fakePhotoModeVisual;

	public bool MustBeDeleted;

	public override AssetType AssetType => AssetType.Character;

	public override bool LoadAtStart => true;

	public override bool PackageCanBeEmpty => false;

	public bool IsDummy
	{
		get
		{
			if (!IsThumbnailDummy)
			{
				return IsMannequinDummy;
			}
			return true;
		}
	}

	public PremadeType PremadeType { get; set; }

	public bool IsVisualLoaded { get; set; }

	public bool IsPartOfTutorialHousehold { get; set; }

	public bool IsInHousehold { get; set; }

	public AssetHousehold Household { get; set; }

	public SocialGroup SocialGroup { get; set; }

	public bool RefreshedCharacterRequirements { get; set; }

	public List<ulong> CharacterRequirementsMet { get; set; } = new List<ulong>();

	public bool IsInImpostorLot { get; set; }

	public ulong WaitingToLoadInLot { get; set; }

	public bool WaitingToBeUsedByStoryboard { get; set; }

	public AssetCharacterData Data
	{
		get
		{
			if (!_isCharacterDataLoaded)
			{
				if (!File.Exists(base.ImportFilePath))
				{
					_data = new AssetCharacterData();
					string contents = JsonUtility.ToJson(_data, prettyPrint: false);
					AssetManager.WriteAllText(base.ImportFilePath, contents);
				}
				else
				{
					string json = File.ReadAllText(base.ImportFilePath);
					try
					{
						_data = JsonUtility.FromJson<AssetCharacterData>(json);
						CharacterManager.Instance.RegisterCharacter(this);
						AssetUpdaterService.Instance.UpdateAsset(this);
					}
					catch (Exception)
					{
						_data = new AssetCharacterData();
						json = JsonUtility.ToJson(_data, prettyPrint: false);
						AssetManager.WriteAllText(base.ImportFilePath, json);
						Debug.LogError("Corrupted Character JSON file at path: " + base.ImportFilePath);
					}
				}
				_isCharacterDataLoaded = true;
			}
			return _data;
		}
		set
		{
			_data = value;
			if (!_isCharacterDataLoaded)
			{
				_isCharacterDataLoaded = true;
				CharacterManager.Instance.RegisterCharacter(this);
			}
		}
	}

	public AssetCharacterVisual Visual
	{
		get
		{
			if (_fakePhotoModeVisual != null)
			{
				return _fakePhotoModeVisual;
			}
			if (!_isCharacterVisualLoaded)
			{
				if (AssetManager.Instance.GetAssetOfTypeInPackage<AssetCharacterVisual>(GUID) == null)
				{
					((AssetCharacterVisual)AssetManager.Instance.CreateNewAssetFile(base.FilePath, "charactervisual", GUID, "Character", 0uL)).Data = new AssetCharacterVisualData();
				}
				_assetCharacterVisual = AssetManager.Instance.GetAssetOfTypeInPackage<AssetCharacterVisual>(GUID);
				_isCharacterVisualLoaded = true;
			}
			return _assetCharacterVisual;
		}
		set
		{
			_fakePhotoModeVisual = value;
		}
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (MustBeDeleted)
		{
			textWriter.WriteLine("MustBeDeleted:{0}", MustBeDeleted.ToString(CultureInfo.InvariantCulture));
		}
		if (PremadeType != PremadeType.No)
		{
			textWriter.WriteLine("PremadeType:{0}", (int)PremadeType);
		}
		if (!IsVisibleInWorld)
		{
			textWriter.WriteLine("IsVisibleInWorld:{0}", IsVisibleInWorld.ToString(CultureInfo.InvariantCulture));
		}
		if (IsDummy)
		{
			textWriter.WriteLine("IsThumbnailDummy:{0}", IsDummy.ToString(CultureInfo.InvariantCulture));
		}
		if (IsMannequinDummy)
		{
			textWriter.WriteLine("IsMannequinDummy:{0}", IsMannequinDummy.ToString(CultureInfo.InvariantCulture));
		}
		if (DoNotLoadVisual)
		{
			textWriter.WriteLine("DoNotLoadVisual:{0}", DoNotLoadVisual.ToString(CultureInfo.InvariantCulture));
		}
		if (PremadeGUID != 0L)
		{
			textWriter.WriteLine("PremadeGUID:{0}", PremadeGUID.ToString(CultureInfo.InvariantCulture));
		}
		if (PatreonKey != null && PatreonKey != "")
		{
			textWriter.WriteLine("PatreonKey:{0}", PatreonKey);
		}
		if (PremadeTags != null && PremadeTags.Length != 0)
		{
			textWriter.WriteLine("PremadeTags:{0}", string.Join(",", PremadeTags));
		}
		if (PrivatePatreonCharacter)
		{
			textWriter.WriteLine("PrivatePatreonCharacter:{0}", PrivatePatreonCharacter.ToString(CultureInfo.InvariantCulture));
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key != null)
		{
			switch (key)
			{
			case "MustBeDeleted":
				MustBeDeleted = bool.Parse(value.Trim());
				break;
			case "PremadeType":
				PremadeType = EnumService.Parse<PremadeType>(value.Trim());
				break;
			case "IsVisibleInWorld":
				IsVisibleInWorld = bool.Parse(value.Trim());
				break;
			case "IsThumbnailDummy":
				IsThumbnailDummy = bool.Parse(value.Trim());
				break;
			case "IsMannequinDummy":
				IsMannequinDummy = bool.Parse(value.Trim());
				break;
			case "DoNotLoadVisual":
				DoNotLoadVisual = bool.Parse(value.Trim());
				break;
			case "PremadeGUID":
				PremadeGUID = ulong.Parse(value.Trim());
				break;
			case "PatreonKey":
				PatreonKey = value.Trim();
				break;
			case "PremadeTags":
				PremadeTags = ParseStringArray(value.Split(','));
				break;
			case "PrivatePatreonCharacter":
				PrivatePatreonCharacter = bool.Parse(value.Trim());
				break;
			}
		}
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		_ = Data;
	}

	public override void TriggerSave()
	{
		if (!Directory.Exists(base.FilePathNoName))
		{
			Debug.LogError("Tried to save character " + base.FilePath + " but path does not exist");
			return;
		}
		base.TriggerSave();
		if (HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(GUID))
		{
			_data.SerializedSelectedByPlayerAtIndexDoNotUseForGameplay = GetSelectingPlayer();
		}
		else
		{
			_data.SerializedSelectedByPlayerAtIndexDoNotUseForGameplay = -1;
		}
		string contents = JsonUtility.ToJson(_data, prettyPrint: false);
		AssetManager.WriteAllText(base.ImportFilePath, contents);
		if (Visual.IsSaveDirty)
		{
			Visual.TriggerSave();
		}
		if (_thumbnailTexture != null && _thumbnailDirty)
		{
			File.WriteAllBytes(base.ThumbnailFilePath, _thumbnailTexture.EncodeToPNG());
			_thumbnailDirty = false;
		}
	}

	public void SetPreviousThumbnail()
	{
		_previousTexture = _thumbnailTexture;
	}

	public override void SaveThumbnailTexture(Texture2D texture)
	{
		_thumbnailDirty = true;
		_thumbnailTexture = texture;
		_thumbnailSprite = null;
	}

	public override void Unload()
	{
		base.Unload();
		IsVisualLoaded = false;
		_isCharacterVisualLoaded = false;
		_assetCharacterVisual = null;
		_data = null;
		CharacterManager.Instance.UnregisterCharacter(this);
	}

	public void ResetThumbnail()
	{
		_thumbnailSprite = null;
		_thumbnailTexture = _previousTexture;
	}

	public void ReleaseVisual()
	{
		_isCharacterVisualLoaded = false;
	}

	public int GetSelectingPlayer()
	{
		foreach (Player player in PlayerManager.Instance.Players)
		{
			if (player.SelectedCharactersGUID.Contains(GUID))
			{
				return player.PlayerIndex;
			}
		}
		return -1;
	}

	private ulong[] ParseStringArray(string[] strings)
	{
		if (strings == null || strings.Length == 0)
		{
			return null;
		}
		ulong[] array = new ulong[strings.Length];
		for (int i = 0; i < strings.Length; i++)
		{
			array[i] = ulong.Parse(strings[i].Trim());
		}
		return array;
	}

	public SaveDataCharacterModel GetCurrentCharacterModel()
	{
		foreach (SaveDataCharacterModel characterModel in Visual.Data.CharacterModels)
		{
			if (characterModel.CharacterModelGUID == Data.CurrentCharacterModelGUID)
			{
				return characterModel;
			}
		}
		if (Data.CurrentSpeciesGUID != 0)
		{
			SaveDataCharacterModel saveDataCharacterModel = new SaveDataCharacterModel();
			saveDataCharacterModel.CharacterModelGUID = Data.CurrentCharacterModelGUID;
			Visual.Data.CharacterModels.Add(saveDataCharacterModel);
			return saveDataCharacterModel;
		}
		return null;
	}

	public SaveDataCharacterSpecies GetCurrentSpecies()
	{
		foreach (SaveDataCharacterSpecies characterSpecy in Visual.Data.CharacterSpecies)
		{
			if (characterSpecy.SpeciesGUID == Data.CurrentSpeciesGUID)
			{
				return characterSpecy;
			}
		}
		if (Data.CurrentSpeciesGUID != 0)
		{
			SaveDataCharacterSpecies saveDataCharacterSpecies = new SaveDataCharacterSpecies();
			saveDataCharacterSpecies.SpeciesGUID = Data.CurrentSpeciesGUID;
			saveDataCharacterSpecies.Genome = new Genome();
			Visual.Data.CharacterSpecies.Add(saveDataCharacterSpecies);
			return saveDataCharacterSpecies;
		}
		return null;
	}
}
