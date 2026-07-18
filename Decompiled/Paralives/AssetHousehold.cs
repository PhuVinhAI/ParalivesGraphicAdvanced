using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public class AssetHousehold : AssetPackage, IWorkshopAsset
{
	public const string HouseholdFileExtension = "household";

	public bool IsTemporaryHousehold;

	public bool IsPremade;

	private string _previewPath = "";

	private bool _isHouseholdDataLoaded;

	private AssetSavedGameStats _stats;

	private AssetHouseholdData _data;

	public override AssetType AssetType => AssetType.Household;

	public override bool LoadAtStart => true;

	public override bool IsPackageFolderAsset => true;

	public long LastUploadTime { get; set; }

	public bool IsFromWorkshop { get; set; }

	public ulong PublishedFileId { get; set; }

	public string CreatorId { get; set; }

	public ulong PremadeGUID { get; set; }

	public string WorkshopDescription { get; set; }

	public bool UserCreated { get; set; }

	public bool WorkshopOwnership { get; set; }

	public long LatestFileWriteTime { get; set; } = -1L;

	public string WorkshopTitle => Data.HouseholdName;

	public string WorkshopTag { get; set; } = "Household";

	public string[] WorkshopUserTags { get; set; }

	public bool IsTutorialHousehold { get; set; }

	public bool JustCameOutOfTheIntro { get; set; }

	public AssetSavedGameStats Stats
	{
		get
		{
			if (_stats == null)
			{
				_stats = AssetManager.Instance.GetAssetOfTypeInPackage<AssetSavedGameStats>(GUID);
				if (_stats == null)
				{
					_stats = (AssetSavedGameStats)AssetManager.Instance.CreateNewAssetFile(base.FilePath, "gamestats", GUID, "Stats", 0uL);
				}
			}
			return _stats;
		}
	}

	public AssetHouseholdData Data
	{
		get
		{
			if (!_isHouseholdDataLoaded)
			{
				if (!File.Exists(base.ImportFilePath))
				{
					File.Create(base.FilePath + "/" + base.FileNameNoExtension + ".household.import").Dispose();
					_data = new AssetHouseholdData();
					string contents = JsonUtility.ToJson(_data, prettyPrint: false);
					AssetManager.WriteAllText(base.ImportFilePath, contents);
				}
				else
				{
					string json = File.ReadAllText(base.ImportFilePath);
					_data = JsonUtility.FromJson<AssetHouseholdData>(json);
				}
				_isHouseholdDataLoaded = true;
				HouseholdManager.Instance.RegisterHousehold(this);
			}
			return _data;
		}
	}

	public override void TriggerSave()
	{
		base.TriggerSave();
		string contents = JsonUtility.ToJson(_data, prettyPrint: false);
		AssetManager.WriteAllText(base.ImportFilePath, contents);
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (IsTutorialHousehold)
		{
			textWriter.WriteLine("IsTutorialHousehold:{0}", IsTutorialHousehold.ToString(CultureInfo.InvariantCulture));
		}
		if (IsPremade)
		{
			textWriter.WriteLine("IsPremade:" + IsPremade);
		}
		if (PremadeGUID != 0L)
		{
			textWriter.WriteLine("PremadeGUID:{0}", PremadeGUID.ToString(CultureInfo.InvariantCulture));
		}
		textWriter.WriteLine("UserCreated:{0}", UserCreated);
		textWriter.WriteLine("LastUploadTime:{0}", LastUploadTime);
		textWriter.WriteLine("IsFromWorkshop:{0}", IsFromWorkshop);
		textWriter.WriteLine("PublishedFileId:{0}", PublishedFileId);
		textWriter.WriteLine("CreatorId:{0}", CreatorId);
		if (WorkshopUserTags != null && WorkshopUserTags.Length != 0)
		{
			string text = "";
			string[] workshopUserTags = WorkshopUserTags;
			foreach (string text2 in workshopUserTags)
			{
				text = text + text2 + ",";
			}
			text.Remove(text.Length - 1);
			textWriter.WriteLine("WorkshopUserTags:{0}", text);
		}
		textWriter.WriteLine("WorkshopDescription:{0}", WorkshopDescription);
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		switch (key)
		{
		case "IsTutorialHousehold":
			IsTutorialHousehold = bool.Parse(value.Trim());
			break;
		case "IsPremade":
			IsPremade = bool.Parse(value.Trim());
			break;
		case "WorkshopUserTags":
			WorkshopUserTags = value.Trim().Split(',');
			break;
		}
		if (key == "UserCreated")
		{
			UserCreated = bool.Parse(value.Trim());
		}
		if (key == "LastUploadTime")
		{
			LastUploadTime = long.Parse(value.Trim());
		}
		if (key == "IsFromWorkshop")
		{
			IsFromWorkshop = bool.Parse(value.Trim());
		}
		if (key == "PublishedFileId")
		{
			PublishedFileId = ulong.Parse(value.Trim());
		}
		if (key == "CreatorId")
		{
			CreatorId = value.Trim();
		}
		if (key == "PremadeGUID")
		{
			PremadeGUID = ulong.Parse(value.Trim());
		}
		if (key == "WorkshopDescription")
		{
			WorkshopDescription = value.Trim();
		}
	}

	public override void Unload()
	{
		HouseholdManager.Instance.UnregisterHousehold(this);
		base.Unload();
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		_ = Data;
	}

	public bool RefreshIfWorkshopFilesAreUpToDate()
	{
		FileInfo fileInfo = new FileInfo(base.FilePath);
		if (fileInfo == null)
		{
			Debug.LogWarning("AssetHousehold " + _data.HouseholdName + " not found at filepath " + base.FilePath);
			return false;
		}
		if (fileInfo.LastWriteTimeUtc.Ticks > LatestFileWriteTime)
		{
			LatestFileWriteTime = fileInfo.LastWriteTimeUtc.Ticks;
		}
		if (LatestFileWriteTime > LastUploadTime && LatestFileWriteTime - LastUploadTime > 50000000)
		{
			return false;
		}
		return true;
	}

	public bool SetNewPreviewFile(string filePath)
	{
		return ModManager.Instance.SetNewWorkshopAssetPreviewFile(this, filePath, base.ThumbnailFilePath);
	}

	public string GetPreviewFilePath()
	{
		if (_previewPath != "")
		{
			return _previewPath;
		}
		if (File.Exists(base.ThumbnailFilePath))
		{
			return base.ThumbnailFilePath;
		}
		return AssetManager.Instance.GetAsset(ModManager.Instance.DefaultWorkshopPreviewPicture).FilePath;
	}

	public void PreUploadFileManipulation(string workingUploadingDirectory)
	{
		try
		{
			AssetManager.CopyDirectory(base.FilePath, workingUploadingDirectory, recursive: true);
			_previewPath = workingUploadingDirectory + "/" + base.FileName + ".thumbnail";
			if (!File.Exists(_previewPath))
			{
				_previewPath = "";
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void PostUploadFileManipulation(string workingUploadingDirectory)
	{
		try
		{
			Directory.Delete(SteamworksService.Instance.TempUploadFolder, recursive: true);
			_previewPath = "";
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public (bool createdByUser, bool createdByParalivesTeam, bool fromWorkshop) GetCreatedByStatus()
	{
		(bool, bool, bool) result = (false, false, false);
		if (UserCreated)
		{
			switch (SteamworksService.GetAssetWorkshopStatus(this))
			{
			case SteamworksService.ModWorkshopStatus.Local:
				result.Item1 = true;
				break;
			case SteamworksService.ModWorkshopStatus.WorkshopLocal:
			case SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner:
				result.Item1 = true;
				if (!base.VisibilityStatusIsInitialized)
				{
					SteamworksService.Instance.QueryHouseholdVisibility(this);
				}
				break;
			case SteamworksService.ModWorkshopStatus.WorkshopSubscribed:
				result.Item3 = true;
				break;
			}
		}
		else
		{
			result.Item2 = true;
		}
		return result;
	}
}
