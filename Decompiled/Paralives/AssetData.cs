using System.IO;
using UnityEngine;

[LimitedInspectorVisibility]
public class AssetData
{
	[VisibleInInspector]
	[DisableInspectorEdition]
	[InspectorOrder(-1)]
	public ulong GUID;

	public int UpdatedToGameVersion = -1;

	private bool _loadAtStart;

	private string _lastCheckSumImportFile;

	protected Texture2D _thumbnailTexture;

	protected Sprite _thumbnailSprite;

	public int TargetVisibility = -1;

	private int _workshopVisibility = -1;

	public string FilePath { get; set; }

	public ulong ParentPackageAssetGUID { get; set; }

	public virtual AssetType AssetType => AssetType.Unknown;

	public virtual bool IsPackageFolderAsset => false;

	public virtual bool PackageCanBeEmpty => true;

	public virtual bool LoadAtStart
	{
		get
		{
			if (!_loadAtStart)
			{
				return AlwaysLoadAtStart;
			}
			return true;
		}
	}

	protected virtual bool AlwaysLoadAtStart => false;

	public virtual AssetType[] CanConvertToAssetTypes => null;

	public string FileExtension => FilePath.Substring(FilePath.LastIndexOf(".") + 1).ToLower();

	public string FileName
	{
		get
		{
			if (AddressableCatalogGUID == 0)
			{
				return FilePath.Substring(FilePath.LastIndexOf("/") + 1);
			}
			return FilePath;
		}
	}

	public string FileNameNoExtension => FileName.Substring(0, FileName.LastIndexOf("."));

	public string FilePathNoExtension => FilePath.Substring(0, FilePath.LastIndexOf("."));

	public string FilePathNoName => FilePath.Substring(0, FilePath.LastIndexOf("/") + 1);

	public string MetaFilePath => GetPathForExtension("meta");

	public string MetaCacheFolderPath => GetPathForSubFolder("_Metacache");

	public string ImportFilePath => GetPathForExtension("import");

	public string ThumbnailFilePath => GetPathForExtension("thumbnail");

	public bool HasParentPackage => ParentPackageAssetGUID != 0;

	public bool IsLoaded { get; set; }

	public bool IsLoading { get; set; }

	public bool IsSaveDirty { get; set; }

	public bool IsUpdatedToGameVersionDirty { get; set; }

	public ulong AddressableCatalogGUID { get; set; }

	public bool IsAddressableAsset => AddressableCatalogGUID != 0;

	public bool IsResourceAsset { get; set; }

	public virtual bool IsReimportable => false;

	public virtual bool IsReimporting => false;

	public bool IsImportDirty { get; set; }

	public bool VisibilityStatusIsInitialized => TargetVisibility >= 0;

	public int WorkshopVisibility
	{
		get
		{
			return _workshopVisibility;
		}
		set
		{
			_workshopVisibility = value;
			if (!VisibilityStatusIsInitialized)
			{
				TargetVisibility = _workshopVisibility;
			}
		}
	}

	public bool SameTargetAndWorkshopVisibility => WorkshopVisibility == TargetVisibility;

	public Texture2D ThumbnailTexture
	{
		get
		{
			if (_thumbnailTexture == null && File.Exists(ThumbnailFilePath))
			{
				byte[] data = File.ReadAllBytes(ThumbnailFilePath);
				_thumbnailTexture = new Texture2D(2, 2, TextureFormat.ARGB32, mipChain: false);
				_thumbnailTexture.LoadImage(data);
			}
			return _thumbnailTexture;
		}
	}

	public Sprite ThumbnailSprite
	{
		get
		{
			if (_thumbnailSprite == null)
			{
				Texture2D thumbnailTexture = ThumbnailTexture;
				if (thumbnailTexture != null)
				{
					_thumbnailSprite = Sprite.Create(thumbnailTexture, new Rect(0f, 0f, thumbnailTexture.width, thumbnailTexture.height), new Vector2(0.5f, 0.5f), 100f);
				}
			}
			return _thumbnailSprite;
		}
	}

	public string GetPathForExtension(string extension)
	{
		if (IsPackageFolderAsset)
		{
			return FilePath + "/" + FileName + "." + extension;
		}
		if (IsAddressableAsset)
		{
			return AssetManager.Instance.GetAsset(AddressableCatalogGUID).FilePath + "_" + FileName + "." + extension;
		}
		return FilePath + "." + extension;
	}

	public string GetPathForSubFolder(string subFolder)
	{
		if (IsPackageFolderAsset)
		{
			return FilePath + "/" + subFolder;
		}
		if (IsAddressableAsset)
		{
			return AssetManager.Instance.GetAsset(AddressableCatalogGUID).FilePath + "_" + subFolder;
		}
		return FilePathNoName + subFolder;
	}

	public virtual void ReadMetaData(string[] metaData)
	{
		foreach (string text in metaData)
		{
			int num = text.IndexOf(':');
			if (num == -1)
			{
				Debug.LogError("Could not read meta file " + FileName + " at line: " + text);
				continue;
			}
			string key = text.Substring(0, num);
			string value = text.Substring(num + 1);
			ReadMetaFileLine(key, value);
		}
	}

	public virtual void ReadMetaFileLine(string key, string value)
	{
		switch (key)
		{
		case "GUID":
			GUID = ulong.Parse(value.Trim());
			break;
		case "LoadAtStart":
			_loadAtStart = bool.Parse(value.Trim());
			break;
		case "ImportFileCheckSum":
			_lastCheckSumImportFile = value.Trim();
			break;
		case "UpdatedToGameVersion":
			UpdatedToGameVersion = int.Parse(value.Trim());
			break;
		}
	}

	public virtual void WriteMetaFileData(TextWriter textWriter)
	{
		textWriter.WriteLine("GUID:{0}", GUID);
		textWriter.WriteLine("Type:{0}", (int)AssetType);
		if (UpdatedToGameVersion > 0)
		{
			textWriter.WriteLine("UpdatedToGameVersion:{0}", UpdatedToGameVersion);
		}
		if (_loadAtStart)
		{
			textWriter.WriteLine("LoadAtStart:{0}", _loadAtStart);
		}
		if (_lastCheckSumImportFile != null && _lastCheckSumImportFile.Length > 0)
		{
			textWriter.WriteLine("ImportFileCheckSum:{0}", _lastCheckSumImportFile);
		}
	}

	public virtual void TriggerLoadProcess()
	{
	}

	public virtual void TriggerSave()
	{
		IsSaveDirty = false;
		if (IsUpdatedToGameVersionDirty)
		{
			UpdatedToGameVersion = AssetManager.GameVersion;
			AssetManager.Instance.WriteMetaFile(this);
			IsUpdatedToGameVersionDirty = false;
		}
	}

	public virtual void Unload()
	{
		IsLoaded = false;
	}

	public virtual void UpdateAsset()
	{
	}

	public virtual void InitNewAsset()
	{
	}

	public virtual void SaveThumbnailTexture(Texture2D texture)
	{
		_thumbnailTexture = texture;
		_thumbnailSprite = null;
		File.WriteAllBytes(ThumbnailFilePath, _thumbnailTexture.EncodeToPNG());
	}

	public void ClearSpriteAndTexture()
	{
		_thumbnailSprite = null;
		_thumbnailTexture = null;
	}

	public virtual bool IsReimportNeeded()
	{
		if (!IsReimportable)
		{
			return false;
		}
		if (!File.Exists(ImportFilePath))
		{
			return true;
		}
		return DidSourceFileChange();
	}

	public bool DidSourceFileChange()
	{
		long ticks = File.GetLastWriteTimeUtc(FilePath).Ticks;
		long reimportAssetTime = AssetManager.Instance.GetReimportAssetTime(GUID);
		if (ticks != reimportAssetTime)
		{
			string fileHash = AssetManager.Instance.GetFileHash(FilePath);
			if (!(_lastCheckSumImportFile == fileHash))
			{
				return true;
			}
			AssetManager.Instance.SetReimportAssetTime(GUID, File.GetLastWriteTimeUtc(FilePath).Ticks);
		}
		return false;
	}

	public virtual void Reimport()
	{
	}

	protected void ReimportCompleted()
	{
		IsImportDirty = false;
		AssetManager.Instance.SetReimportAssetTime(GUID, File.GetLastWriteTimeUtc(FilePath).Ticks);
		_lastCheckSumImportFile = AssetManager.Instance.GetFileHash(FilePath);
		AssetManager.Instance.WriteMetaFile(this);
	}

	public float GetFileSize(bool checkImportFile = true)
	{
		if (!File.Exists(FilePath))
		{
			return 0f;
		}
		long length = new FileInfo(FilePath).Length;
		if (IsReimportable && File.Exists(ImportFilePath))
		{
			length = new FileInfo(ImportFilePath).Length;
		}
		return length;
	}
}
