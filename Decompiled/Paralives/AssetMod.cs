using System;
using System.IO;
using System.Threading.Tasks;
using Steamworks;
using Steamworks.Ugc;
using UnityEngine;

public class AssetMod : AssetPackage, IWorkshopAsset
{
	public const string ModFileExtension = "mod";

	public override AssetType AssetType => AssetType.Mod;

	public string ModName { get; set; }

	public bool Enabled { get; set; }

	public bool IsSystemMod { get; set; }

	public long CreationTime { get; set; }

	public long LastEditTime { get; set; }

	public long LastUploadTime { get; set; }

	public bool IsFromWorkshop { get; set; }

	public ulong PublishedFileId { get; set; }

	public string CreatorId { get; set; }

	public string WorkshopDescription { get; set; }

	public bool UserCreated { get; set; }

	public bool WorkshopOwnership { get; set; }

	public long LatestFileWriteTime { get; set; } = -1L;

	public string WorkshopTitle => ModName;

	public string WorkshopTag { get; set; } = "Mod";

	public string[] WorkshopUserTags { get; set; }

	public bool StartedReadingWorkshopDescription { get; set; }

	public SteamworksService.ModWorkshopStatus WorkshopStatus { get; set; }

	public bool IsMainMod => GUID == ModManager.MainModGUID;

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		textWriter.WriteLine("ModName:{0}", ModName);
		textWriter.WriteLine("Enabled:{0}", Enabled);
		textWriter.WriteLine("IsSystemMod:{0}", IsSystemMod);
		textWriter.WriteLine("CreationTime:{0}", CreationTime);
		textWriter.WriteLine("LastEditTime:{0}", LastEditTime);
		textWriter.WriteLine("LastUploadTime:{0}", LastUploadTime);
		textWriter.WriteLine("IsFromWorkshop:{0}", IsFromWorkshop);
		textWriter.WriteLine("PublishedFileId:{0}", PublishedFileId);
		textWriter.WriteLine("CreatorId:{0}", CreatorId);
		string text = "";
		if (WorkshopUserTags != null && WorkshopUserTags.Length != 0)
		{
			string[] workshopUserTags = WorkshopUserTags;
			foreach (string text2 in workshopUserTags)
			{
				text = text + text2 + ",";
			}
			text = text.Remove(text.Length - 1);
		}
		textWriter.WriteLine("WorkshopUserTags:{0}", text);
		textWriter.WriteLine("WorkshopDescription:{0}", WorkshopDescription);
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key != null)
		{
			switch (key)
			{
			case "ModName":
				ModName = value.Trim();
				break;
			case "Enabled":
				Enabled = bool.Parse(value.Trim());
				break;
			case "IsSystemMod":
				IsSystemMod = bool.Parse(value.Trim());
				break;
			case "CreationTime":
				CreationTime = long.Parse(value.Trim());
				break;
			case "LastEditTime":
				LastEditTime = long.Parse(value.Trim());
				break;
			case "LastUploadTime":
				LastUploadTime = long.Parse(value.Trim());
				break;
			case "IsFromWorkshop":
				IsFromWorkshop = bool.Parse(value.Trim());
				break;
			case "PublishedFileId":
				PublishedFileId = ulong.Parse(value.Trim());
				break;
			case "CreatorId":
				CreatorId = value.Trim();
				break;
			case "WorkshopUserTags":
				WorkshopUserTags = value.Trim().Split(',');
				break;
			case "WorkshopDescription":
				StartedReadingWorkshopDescription = true;
				WorkshopDescription = value.Trim();
				break;
			}
		}
	}

	public override void ReadMetaData(string[] metaData)
	{
		foreach (string text in metaData)
		{
			int num = text.IndexOf(':');
			if (StartedReadingWorkshopDescription)
			{
				WorkshopDescription = WorkshopDescription + "\n" + text;
				continue;
			}
			if (num == -1)
			{
				Debug.LogError("Could not read meta file " + base.FileName + " at line: " + text);
				continue;
			}
			string key = text.Substring(0, num);
			string value = text.Substring(num + 1);
			ReadMetaFileLine(key, value);
		}
	}

	public bool RefreshIfWorkshopFilesAreUpToDate()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(base.FilePath);
		if (directoryInfo.LastWriteTimeUtc.Ticks > LatestFileWriteTime)
		{
			LatestFileWriteTime = directoryInfo.LastWriteTimeUtc.Ticks;
		}
		bool filesAreUpToDate = directoryInfo.LastWriteTimeUtc.Ticks <= LastUploadTime || directoryInfo.LastWriteTimeUtc.Ticks - LastUploadTime <= 50000000;
		CheckFiles("*.setting*");
		CheckFiles("*.meta");
		return filesAreUpToDate;
		void CheckFiles(string search)
		{
			string[] files = Directory.GetFiles(base.FilePath, search, SearchOption.AllDirectories);
			for (int i = 0; i < files.Length; i++)
			{
				FileInfo fileInfo = new FileInfo(files[i]);
				if (fileInfo.LastWriteTimeUtc.Ticks > LatestFileWriteTime)
				{
					LatestFileWriteTime = fileInfo.LastWriteTimeUtc.Ticks;
				}
				if (fileInfo.LastWriteTimeUtc.Ticks > LastUploadTime && fileInfo.LastWriteTimeUtc.Ticks - LastUploadTime > 50000000)
				{
					filesAreUpToDate = false;
				}
			}
		}
	}

	public bool SetNewPreviewFile(string filePath)
	{
		return ModManager.Instance.SetNewWorkshopAssetPreviewFile(this, filePath, base.ThumbnailFilePath);
	}

	public string GetPreviewFilePath()
	{
		if (File.Exists(base.ThumbnailFilePath))
		{
			return base.ThumbnailFilePath;
		}
		return AssetManager.Instance.GetAsset(ModManager.Instance.DefaultWorkshopPreviewPicture).FilePath;
	}

	public Sprite GetPreviewFileSprite()
	{
		if (File.Exists(base.ThumbnailFilePath))
		{
			byte[] data = File.ReadAllBytes(base.ThumbnailFilePath);
			Texture2D texture2D = new Texture2D(2, 2);
			if (texture2D.LoadImage(data))
			{
				return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f);
			}
			return AssetManager.Instance.GetSprite(ModManager.Instance.DefaultWorkshopPreviewPicture);
		}
		return AssetManager.Instance.GetSprite(ModManager.Instance.DefaultWorkshopPreviewPicture);
	}

	public void PreUploadFileManipulation(string workingUploadingDirectory)
	{
		try
		{
			AssetManager.CopyDirectory(base.FilePath, workingUploadingDirectory, recursive: true);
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
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void SetModWorkshopStatus()
	{
		WorkshopStatus = SteamworksService.ModWorkshopStatus.Undefined;
		if (IsMainMod)
		{
			WorkshopStatus = SteamworksService.ModWorkshopStatus.MainMod;
		}
		else if (PublishedFileId == 0L && !IsFromWorkshop)
		{
			WorkshopStatus = SteamworksService.ModWorkshopStatus.Local;
		}
		else if (PublishedFileId != 0 && !IsFromWorkshop)
		{
			if (!SteamworksService.Instance.IsPublishedByPlayer(PublishedFileId))
			{
				WorkshopStatus = SteamworksService.ModWorkshopStatus.Local;
			}
			else
			{
				WorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopLocal;
			}
		}
		else if (IsFromWorkshop)
		{
			WorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopSubscribed;
		}
		if (!SteamClient.IsValid || !SteamClient.IsLoggedOn || WorkshopStatus != SteamworksService.ModWorkshopStatus.WorkshopSubscribed)
		{
			return;
		}
		Task<Item?> item = SteamworksService.Instance.GetItemById(PublishedFileId);
		item.GetAwaiter().OnCompleted(delegate
		{
			if (item.Result.HasValue)
			{
				Item value = item.Result.Value;
				if ((ulong)SteamClient.SteamId == (ulong)value.Owner.Id)
				{
					WorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner;
				}
			}
		});
	}
}
