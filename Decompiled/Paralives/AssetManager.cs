using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Setting;
using UnityEngine;

public class AssetManager : MonoBehaviour
{
	public enum MetacacheStatus
	{
		NoCache,
		RebuildCacheIfOld,
		ForceUseGlobalCache
	}

	public enum LoadAssetPackageRecursiveResult
	{
		DirtyCache,
		LoadedFromCache,
		NoCache
	}

	public Sprite SpriteIconFolder;

	public Sprite DefaultFileSprite;

	public List<IconDefinition> SpriteIconFiles;

	private static System.Random _randomGuidGeneration = new System.Random();

	private Dictionary<ulong, AssetData> _assets = new Dictionary<ulong, AssetData>();

	private Dictionary<ulong, long> _assetsLastReimportTimeInfo = new Dictionary<ulong, long>();

	private float _lastTimeCheckReimportTimeInfoFileIsDirty;

	private List<string> _resourceFolders = new List<string> { "Animations", "Rigs" };

	public static string[] LineIndentations = new string[25];

	public static StringBuilder StringBuilder;

	public static string NewLine;

	public static List<AssetSetting> DirtyAssetSettings = new List<AssetSetting>();

	public static CodeProfiler FullAssetLoadingProfiler;

	public static CodeProfiler AssetLoadedProfiler;

	private AssetData[] _assetQueryResultBuffer = new AssetData[0];

	private string _resourceManifestFileName => "ResourceManifest";

	private string _resourceManifestFileNameWithExtension => _resourceManifestFileName + ".txt";

	public static AssetManager Instance { get; private set; }

	public bool ReimportNeeded { get; set; } = true;

	public bool IsReimporting { get; private set; }

	public bool ReimportTimeInfoFileIsDirty { get; set; }

	public int AssetCount => _assets.Count;

	public string ReimportInfoFilePath => ModManager.Instance.DataPath + "/AssetReimportInfo.txt";

	public static int GameVersion => GitService.GameVersion;

	public static string GameVersionHash => GitService.GameVersionHash;

	private void Awake()
	{
		Instance = this;
		for (int i = 0; i < 25; i++)
		{
			LineIndentations[i] = new string(' ', i);
		}
		StringBuilder = new StringBuilder();
		NewLine = Environment.NewLine;
		RegisterAssetsFromResourceManifest();
	}

	private void CreateResourceManifest()
	{
	}

	private void RegisterAssetsFromResourceManifest()
	{
		TextAsset textAsset = Resources.Load<TextAsset>(_resourceManifestFileName);
		if (textAsset != null)
		{
			string[] array = textAsset.text.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(' ');
				if (array2.Length == 2)
				{
					RegisterResourceAsset(array2[0], ulong.Parse(array2[1]));
				}
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Resource manifest missing?");
		}
	}

	private void Update()
	{
		UpdateAssetReimporting();
		UpdateReimportFileDirtyWrite();
		WriteDirtyAssetSettings();
	}

	private void WriteDirtyAssetSettings()
	{
		if (DirtyAssetSettings.Count == 0)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		int count = DirtyAssetSettings.Count;
		StringBuilder stringBuilder = new StringBuilder($"Writing {count} asset settings...");
		foreach (AssetSetting dirtyAssetSetting in DirtyAssetSettings)
		{
			stringBuilder.AppendLine("Writing " + dirtyAssetSetting.FileName + " (" + dirtyAssetSetting.GetType().Name + ")");
			dirtyAssetSetting.WriteSettingFile();
		}
		DirtyAssetSettings.Clear();
		stopwatch.Stop();
	}

	public virtual AssetPackage CreateNewAssetPackage(string folderPath, string fileExtension, ulong parentPackageGUID, string fileName = "")
	{
		if (fileExtension == "")
		{
			UnityEngine.Debug.LogError("Could not create asset package. Asset has no defined extension.");
		}
		ulong newGUID = GetNewGUID();
		if (fileName == "")
		{
			fileName = newGUID.ToString();
		}
		string text = folderPath + "/" + fileName + "." + fileExtension;
		Directory.CreateDirectory(text);
		AssetPackage assetPackage = (AssetPackage)RegisterAsset(text, newGUID, autoLoad: true, 0uL);
		assetPackage.ParentPackageAssetGUID = parentPackageGUID;
		assetPackage.InitNewAsset();
		WriteMetaFile(assetPackage);
		return assetPackage;
	}

	public virtual AssetData CreateNewAssetFile(string folderPath, string fileExtension, ulong parentPackageGUID, string fileName = "", ulong GUID = 0uL)
	{
		if (fileExtension == "")
		{
			UnityEngine.Debug.LogError("Could not create asset. Asset has no defined extension.");
		}
		ulong num = GUID;
		if (num == 0L)
		{
			num = GetNewGUID();
		}
		if (fileName == "")
		{
			fileName = num.ToString();
		}
		string text = folderPath + "/" + fileName + "." + fileExtension;
		Directory.CreateDirectory(folderPath);
		File.Create(text).Dispose();
		AssetData assetData = RegisterAsset(text, num, autoLoad: true, 0uL);
		assetData.ParentPackageAssetGUID = parentPackageGUID;
		assetData.InitNewAsset();
		WriteMetaFile(assetData);
		return assetData;
	}

	public AssetData RegisterAssetFromMetaData(string filePath, string[] metaData, bool shouldTryToReimport)
	{
		if (AssetLoadedProfiler != null)
		{
			string directoryName = Path.GetDirectoryName(filePath);
			directoryName = directoryName.Substring(ModManager.Instance.DataPath.Length + 1);
			string[] array = directoryName.Split(Path.DirectorySeparatorChar);
			if (array.Length >= 2)
			{
				directoryName = string.Join(Path.DirectorySeparatorChar.ToString(), array[0], array[1]);
			}
			AssetLoadedProfiler.Start(directoryName, "RegisterAssetFromMetaData", 210, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		}
		ModManager.AwakeProfiler?.Start("1.RegisterAssetFromMetaData", "RegisterAssetFromMetaData", 212, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		FullAssetLoadingProfiler?.Start("1.CreateAssetDataByExtension", "RegisterAssetFromMetaData", 213, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		AssetData assetData = CreateAssetDataByExtension(filePath);
		FullAssetLoadingProfiler?.StopOneLevel();
		ModManager.AwakeProfiler?.StopOneLevel();
		if (assetData == null)
		{
			UnityEngine.Debug.LogError("Could not register asset " + filePath + ". AssetData is null.");
			AssetLoadedProfiler?.StopOneLevel();
			return null;
		}
		ModManager.AwakeProfiler?.Start("2.LoadMetaData", "RegisterAssetFromMetaData", 225, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		FullAssetLoadingProfiler?.Start("2.LoadMetaData", "RegisterAssetFromMetaData", 226, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		if (metaData.Length != 0)
		{
			LoadMetaData(assetData, metaData);
		}
		FullAssetLoadingProfiler?.StopOneLevel();
		ModManager.AwakeProfiler?.StopOneLevel();
		if (_assets.ContainsKey(assetData.GUID))
		{
			UnityEngine.Debug.LogError($"Could not register {assetData.FileName}. An asset already exists with GUID {assetData.GUID} and type {_assets[assetData.GUID].GetType().ToString()}");
			AssetLoadedProfiler?.StopOneLevel();
			return null;
		}
		ModManager.AwakeProfiler?.Start("3.Check if GUID already exists in _assets", "RegisterAssetFromMetaData", 239, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		FullAssetLoadingProfiler?.Start("3. _assets[assetData.GUID] = assetData;", "RegisterAssetFromMetaData", 240, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		_assets[assetData.GUID] = assetData;
		FullAssetLoadingProfiler?.StopOneLevel();
		ModManager.AwakeProfiler?.StopOneLevel();
		if (shouldTryToReimport)
		{
			ModManager.AwakeProfiler?.Start("4.assetData.IsReimportNeeded(); ", "RegisterAssetFromMetaData", 248, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			FullAssetLoadingProfiler?.Start("4.assetData.IsReimportNeeded(); ", "RegisterAssetFromMetaData", 249, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			assetData.IsImportDirty = assetData.IsReimportNeeded();
			ReimportNeeded = ReimportNeeded || assetData.IsImportDirty;
			FullAssetLoadingProfiler?.StopOneLevel();
			ModManager.AwakeProfiler?.StopOneLevel();
		}
		ModManager.AwakeProfiler?.Start("5.assetData.TriggerLoadProcess(); if needed", "RegisterAssetFromMetaData", 256, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		FullAssetLoadingProfiler?.Start("5.assetData.TriggerLoadProcess(); if needed", "RegisterAssetFromMetaData", 257, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		if (assetData.LoadAtStart)
		{
			assetData.TriggerLoadProcess();
		}
		FullAssetLoadingProfiler?.StopOneLevel();
		ModManager.AwakeProfiler?.StopOneLevel();
		AssetLoadedProfiler?.StopOneLevel();
		return assetData;
	}

	public AssetData RegisterAssetPart1(string filePath, ulong guid = 0uL, ulong addressableCatalogGUID = 0uL, StringBuilder metaCacheBuilder = null, string assetPackagePath = "")
	{
		AssetData assetData = ((addressableCatalogGUID != 0L) ? CreateAddressableAssetDataByExtension(filePath) : CreateAssetDataByExtension(filePath));
		if (assetData == null)
		{
			return null;
		}
		if (addressableCatalogGUID != 0)
		{
			assetData.AddressableCatalogGUID = addressableCatalogGUID;
		}
		if (File.Exists(assetData.MetaFilePath))
		{
			string[] array = File.ReadAllLines(assetData.MetaFilePath);
			LoadMetaData(assetData, array);
			if (metaCacheBuilder != null)
			{
				string value = assetData.FilePath.Substring(assetPackagePath.Length + 1).Replace("\\", "/");
				metaCacheBuilder.AppendLine(value);
				metaCacheBuilder.AppendLine(string.Join("\n", array));
				metaCacheBuilder.AppendLine();
			}
			if (guid != 0)
			{
				assetData.GUID = guid;
			}
		}
		else
		{
			if (addressableCatalogGUID == 0L)
			{
				UnityEngine.Debug.Log("<color=green>New asset detected: </color>" + filePath);
			}
			else
			{
				UnityEngine.Debug.Log("<color=cyan>New addressable asset detected: </color>" + filePath);
			}
			if (guid == 0L)
			{
				assetData.GUID = GetNewGUID();
				assetData.UpdatedToGameVersion = GameVersion;
			}
			else
			{
				assetData.GUID = guid;
			}
			WriteMetaFile(assetData);
			if (metaCacheBuilder != null)
			{
				string[] value2 = File.ReadAllLines(assetData.MetaFilePath);
				string value3 = assetData.FilePath.Substring(assetPackagePath.Length + 1).Replace("\\", "/");
				metaCacheBuilder.AppendLine(value3);
				metaCacheBuilder.AppendLine(string.Join("\n", value2));
				metaCacheBuilder.AppendLine();
			}
		}
		return assetData;
	}

	public AssetData RegisterAssetPart2(AssetData assetData, bool autoLoad = true)
	{
		if (_assets.ContainsKey(assetData.GUID))
		{
			UnityEngine.Debug.LogError($"Could not register {assetData.FileName}. An asset already exists with GUID {assetData.GUID} and type {_assets[assetData.GUID].GetType().ToString()} at path {_assets[assetData.GUID].FilePath}");
			return null;
		}
		_assets[assetData.GUID] = assetData;
		assetData.IsImportDirty = assetData.IsReimportNeeded();
		ReimportNeeded = ReimportNeeded || assetData.IsImportDirty;
		if (autoLoad && assetData.LoadAtStart)
		{
			assetData.TriggerLoadProcess();
		}
		return assetData;
	}

	public AssetData RegisterAsset(string filePath, ulong guid = 0uL, bool autoLoad = true, ulong addressableCatalogGUID = 0uL, StringBuilder metaCacheBuilder = null, string assetPackagePath = "")
	{
		ModManager.AwakeProfiler?.Start("CreateAssetDataByExtension", "RegisterAsset", 362, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		AssetData assetData = ((addressableCatalogGUID != 0L) ? CreateAddressableAssetDataByExtension(filePath) : CreateAssetDataByExtension(filePath));
		ModManager.AwakeProfiler?.StopOneLevel();
		if (assetData == null)
		{
			return null;
		}
		if (addressableCatalogGUID != 0)
		{
			assetData.AddressableCatalogGUID = addressableCatalogGUID;
		}
		ModManager.AwakeProfiler?.Start("Check if meta file exists", "RegisterAsset", 376, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		bool num = File.Exists(assetData.MetaFilePath);
		ModManager.AwakeProfiler?.StopOneLevel();
		if (num)
		{
			ModManager.AwakeProfiler?.Start("LoadingMetaFile", "RegisterAsset", 382, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			ModManager.AwakeProfiler?.Start("ReadAllLines", "RegisterAsset", 383, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			ModManager.RegisterAssetProfiler?.Start(filePath, "RegisterAsset", 384, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			string[] array = File.ReadAllLines(assetData.MetaFilePath);
			ModManager.RegisterAssetProfiler?.StopOneLevel();
			ModManager.AwakeProfiler?.StopOneLevel();
			ModManager.AwakeProfiler?.Start("LoadMetaData", "RegisterAsset", 389, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			LoadMetaData(assetData, array);
			ModManager.AwakeProfiler?.StopOneLevel();
			if (metaCacheBuilder != null)
			{
				ModManager.AwakeProfiler?.Start("AppendLine to metaCacheBuilder", "RegisterAsset", 394, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
				string value = assetData.FilePath.Substring(assetPackagePath.Length + 1).Replace("\\", "/");
				metaCacheBuilder.AppendLine(value);
				metaCacheBuilder.AppendLine(string.Join("\n", array));
				metaCacheBuilder.AppendLine();
				ModManager.AwakeProfiler?.StopOneLevel();
			}
			if (guid != 0)
			{
				assetData.GUID = guid;
			}
			ModManager.AwakeProfiler?.StopOneLevel();
		}
		else
		{
			ModManager.AwakeProfiler?.Start("NoMetaFileProcess", "RegisterAsset", 407, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			if (addressableCatalogGUID == 0L)
			{
				UnityEngine.Debug.Log("<color=green>New asset detected: </color>" + filePath);
			}
			else
			{
				UnityEngine.Debug.Log("<color=cyan>New addressable asset detected: </color>" + filePath);
			}
			if (guid == 0L)
			{
				assetData.GUID = GetNewGUID();
				assetData.UpdatedToGameVersion = GameVersion;
			}
			else
			{
				assetData.GUID = guid;
			}
			WriteMetaFile(assetData);
			if (metaCacheBuilder != null)
			{
				string[] value2 = File.ReadAllLines(assetData.MetaFilePath);
				string value3 = assetData.FilePath.Substring(assetPackagePath.Length + 1).Replace("\\", "/");
				metaCacheBuilder.AppendLine(value3);
				metaCacheBuilder.AppendLine(string.Join("\n", value2));
				metaCacheBuilder.AppendLine();
			}
			ModManager.AwakeProfiler?.StopOneLevel();
		}
		ModManager.AwakeProfiler?.Start("Check if GUID already exists in _assets", "RegisterAsset", 438, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		if (_assets.ContainsKey(assetData.GUID))
		{
			UnityEngine.Debug.LogError($"Could not register {assetData.FileName}. An asset already exists with GUID {assetData.GUID} and type {_assets[assetData.GUID].GetType().ToString()} at path {_assets[assetData.GUID].FilePath}");
			return null;
		}
		ModManager.AwakeProfiler?.StopOneLevel();
		ModManager.AwakeProfiler?.Start("RegisterAsset", "RegisterAsset", 447, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		_assets[assetData.GUID] = assetData;
		assetData.IsImportDirty = assetData.IsReimportNeeded();
		ModManager.AwakeProfiler?.StopOneLevel();
		ReimportNeeded = ReimportNeeded || assetData.IsImportDirty;
		ModManager.AwakeProfiler?.Start("TriggerLoadProcess if needed", "RegisterAsset", 454, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		if (autoLoad && assetData.LoadAtStart)
		{
			assetData.TriggerLoadProcess();
		}
		ModManager.AwakeProfiler?.StopOneLevel();
		return assetData;
	}

	private void LoadMetaData(AssetData assetData, string[] metaData)
	{
		assetData.ReadMetaData(metaData);
		if (assetData is IWorkshopAsset)
		{
			IWorkshopAsset workshopAsset = assetData as IWorkshopAsset;
			if (workshopAsset.UserCreated && workshopAsset.PublishedFileId != 0)
			{
				ModManager.Instance.AddAssetToPublishedFileId(workshopAsset.PublishedFileId);
			}
		}
	}

	public void WriteMetaFile(AssetData assetData)
	{
		string metaFilePath = assetData.MetaFilePath;
		string text = metaFilePath + ".tmp";
		using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			using StreamWriter streamWriter = new StreamWriter(fileStream);
			assetData.WriteMetaFileData(streamWriter);
			streamWriter.Flush();
			fileStream.Flush(flushToDisk: true);
		}
		if (File.Exists(metaFilePath))
		{
			File.Delete(metaFilePath);
			File.Move(text, metaFilePath);
		}
		else
		{
			File.Move(text, metaFilePath);
		}
	}

	private void UpdateReimportFileDirtyWrite()
	{
		if (ReimportTimeInfoFileIsDirty && Time.unscaledTime - _lastTimeCheckReimportTimeInfoFileIsDirty > 1f)
		{
			_lastTimeCheckReimportTimeInfoFileIsDirty = Time.unscaledTime;
			WriteReimportInfoFile();
		}
	}

	public long GetReimportAssetTime(ulong assetGUID)
	{
		if (_assetsLastReimportTimeInfo.ContainsKey(assetGUID))
		{
			return _assetsLastReimportTimeInfo[assetGUID];
		}
		return 0L;
	}

	public void SetReimportAssetTime(ulong assetGUID, long time)
	{
		_assetsLastReimportTimeInfo[assetGUID] = time;
		ReimportTimeInfoFileIsDirty = true;
	}

	public void ReadReimportInfoFile()
	{
		if (File.Exists(ReimportInfoFilePath))
		{
			string[] array = File.ReadAllLines(ReimportInfoFilePath);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				_assetsLastReimportTimeInfo[ulong.Parse(array2[0])] = long.Parse(array2[1]);
			}
		}
	}

	public void WriteReimportInfoFile()
	{
		string text = "";
		foreach (KeyValuePair<ulong, long> item in _assetsLastReimportTimeInfo)
		{
			text = text + item.Key + "|" + item.Value + Environment.NewLine;
		}
		WriteAllText(ReimportInfoFilePath, text);
		ReimportTimeInfoFileIsDirty = false;
	}

	public void ShowAssetSelectionUI(RectTransform rectTransformToPanelPlaceBeside, int playerIndex, ulong currentlySelectedAssetGUID, AssetType assetType, UIContextMenuWidget.UserSelectedItems actionCallback)
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = "None",
			IsOn = (currentlySelectedAssetGUID == 0),
			AlwaysVisibleNoMatterTheSearchFilter = true
		});
		foreach (KeyValuePair<ulong, AssetData> item in GetAssetDictionary())
		{
			AssetData value = item.Value;
			_ = value.FileName;
			if (assetType == AssetType.Unknown || assetType == value.AssetType)
			{
				list.Add(new UIContextMenuItemData
				{
					ItemName = value.FileNameNoExtension,
					ItemDescriptionToDisplayInFooterAndTooltip = value.FilePathNoName,
					ItemGUID = value.GUID,
					IsOn = (value.GUID == currentlySelectedAssetGUID)
				});
			}
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(playerIndex);
		uIContextMenuWidget.Show(rectTransformToPanelPlaceBeside, showSearchBox: true, assetType.ToString(), list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += actionCallback;
	}

	public void RenameAsset(ulong guid, string newNameNoExtension)
	{
		AssetData asset = GetAsset(guid);
		string fileName = asset.FileName;
		string text = newNameNoExtension + "." + asset.FileExtension;
		string filePath = asset.FilePath;
		string text2 = asset.FilePathNoName + text;
		if (asset.IsPackageFolderAsset)
		{
			asset.FilePath = text2;
			Directory.Move(filePath, text2);
			string text3 = asset.MetaFilePath.ReplaceLast(text, fileName);
			if (File.Exists(text3))
			{
				File.Move(text3, asset.MetaFilePath);
			}
			string text4 = asset.ImportFilePath.ReplaceLast(text, fileName);
			if (File.Exists(text4))
			{
				File.Move(text4, asset.ImportFilePath);
			}
			string text5 = asset.ThumbnailFilePath.ReplaceLast(text, fileName);
			if (File.Exists(text5))
			{
				File.Move(text5, asset.ThumbnailFilePath);
			}
			(AssetData[], int) assetsInPackage = GetAssetsInPackage(guid);
			for (int i = 0; i < assetsInPackage.Item2; i++)
			{
				AssetData obj = assetsInPackage.Item1[i];
				obj.FilePath = obj.FilePath.Replace(filePath, text2);
			}
		}
		else
		{
			asset.FilePath = asset.FilePath.Replace(filePath, text2);
		}
	}

	public void DeleteAssetAtPath(string path)
	{
		for (int i = 0; i < _assets.Count; i++)
		{
			KeyValuePair<ulong, AssetData> keyValuePair = _assets.ElementAt(i);
			if (keyValuePair.Value.FilePath == path)
			{
				DeleteAsset(keyValuePair.Value);
			}
		}
	}

	public void DeleteAsset(ulong guid)
	{
		if (_assets.ContainsKey(guid))
		{
			DeleteAsset(_assets[guid]);
		}
	}

	public void RemoveAsset(ulong guid)
	{
		_assets.Remove(guid);
	}

	public void DeleteAsset(AssetData asset)
	{
		if (_assets.ContainsKey(asset.GUID))
		{
			_assets.Remove(asset.GUID);
			if (asset.IsPackageFolderAsset)
			{
				Directory.Delete(asset.FilePath, recursive: true);
				return;
			}
			File.Delete(asset.FilePath);
			File.Delete(asset.FilePath + ".meta");
			File.Delete(asset.FilePath + ".import");
			File.Delete(asset.FilePath + ".thumbnail");
		}
	}

	public AssetData CopyAsset(string sourcePath, string destinationPath, ulong newGUID = 0uL)
	{
		File.Copy(sourcePath, destinationPath, overwrite: true);
		if (newGUID == 0L)
		{
			newGUID = GetNewGUID();
		}
		AssetData assetData = RegisterAsset(destinationPath, newGUID, autoLoad: true, 0uL);
		WriteMetaFile(assetData);
		return assetData;
	}

	public AssetData CopyAssetPackage(string sourcePath, string destinationPath, ulong parentPackageGUID, bool autoLoad, bool changeChildAssetGUIDs, ulong newGUID = 0uL)
	{
		Directory.CreateDirectory(destinationPath);
		string[] directories = Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories);
		for (int i = 0; i < directories.Length; i++)
		{
			Directory.CreateDirectory(directories[i].Replace(sourcePath, destinationPath));
		}
		directories = Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories);
		foreach (string obj in directories)
		{
			File.Copy(obj, obj.Replace(sourcePath, destinationPath), overwrite: true);
		}
		if (changeChildAssetGUIDs)
		{
			SetNewGUIDsForCopiedAssetPackageRecursive(destinationPath);
		}
		string text = sourcePath.Substring(sourcePath.LastIndexOf("/"));
		string text2 = destinationPath.Substring(destinationPath.LastIndexOf("/"));
		if (text2 != text)
		{
			string text3 = destinationPath + "/" + text + ".meta";
			string destFileName = destinationPath + "/" + text2 + ".meta";
			if (File.Exists(text3))
			{
				File.Move(text3, destFileName);
			}
			string text4 = destinationPath + "/" + text + ".import";
			string destFileName2 = destinationPath + "/" + text2 + ".import";
			if (File.Exists(text4))
			{
				File.Move(text4, destFileName2);
			}
			string text5 = destinationPath + "/" + text + ".thumbnail";
			string destFileName3 = destinationPath + "/" + text2 + ".thumbnail";
			if (File.Exists(text5))
			{
				File.Move(text5, destFileName3);
			}
		}
		if (newGUID == 0L)
		{
			newGUID = GetNewGUID();
		}
		AssetData assetData = RegisterAsset(destinationPath, newGUID, autoLoad, 0uL);
		WriteMetaFile(assetData);
		assetData.ParentPackageAssetGUID = parentPackageGUID;
		return assetData;
	}

	private void SetNewGUIDsForCopiedAssetPackageRecursive(string folderPath)
	{
		string[] files = Directory.GetFiles(folderPath);
		foreach (string newGUIDsForCopiedAssetPackage in files)
		{
			SetNewGUIDsForCopiedAssetPackage(newGUIDsForCopiedAssetPackage);
		}
		files = Directory.GetDirectories(folderPath);
		foreach (string text in files)
		{
			SetNewGUIDsForCopiedAssetPackage(text);
			SetNewGUIDsForCopiedAssetPackageRecursive(text);
		}
	}

	private void SetNewGUIDsForCopiedAssetPackage(string path)
	{
		AssetData assetData = CreateAssetDataByExtension(path);
		if (assetData != null && File.Exists(assetData.MetaFilePath))
		{
			string[] metaData = File.ReadAllLines(assetData.MetaFilePath);
			LoadMetaData(assetData, metaData);
			assetData.GUID = GetNewGUID();
			WriteMetaFile(assetData);
		}
	}

	public MetacacheStatus LoadAssetPackage(ulong assetGUID)
	{
		AssetData assetData = _assets[assetGUID];
		assetData.IsLoaded = true;
		bool num = AssetPackageCanUseCache(assetData);
		if (num && !Directory.Exists(assetData.MetaCacheFolderPath))
		{
			Directory.CreateDirectory(assetData.MetaCacheFolderPath);
		}
		MetacacheStatus metacacheStatus = (num ? MetacacheStatus.RebuildCacheIfOld : MetacacheStatus.NoCache);
		if (num && assetGUID == ModManager.MainModGUID && !assetData.FilePath.StartsWith(Application.persistentDataPath))
		{
			metacacheStatus = MetacacheStatus.ForceUseGlobalCache;
		}
		switch (metacacheStatus)
		{
		case MetacacheStatus.ForceUseGlobalCache:
			ModManager.AwakeProfiler?.Start("ForceUseGlobalCache", "LoadAssetPackage", 758, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			LoadAssetPackageFromGlobalCache(assetGUID, assetData.FilePath);
			break;
		case MetacacheStatus.RebuildCacheIfOld:
		{
			ModManager.AwakeProfiler?.Start("RebuildCacheIfOld", "LoadAssetPackage", 763, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			bool flag = LoadAssetPackageRecursiveWithCacheIfValid(assetGUID, assetData.FilePath, assetData.FilePath);
			string text = Path.Combine(assetData.FilePath, "_Metacache", "_Global.Metacache");
			if (assetGUID == ModManager.MainModGUID && (!flag || !File.Exists(text)))
			{
				CreateGlobalCache(assetData, text);
			}
			break;
		}
		case MetacacheStatus.NoCache:
			ModManager.AwakeProfiler?.Start("NoCache", "LoadAssetPackage", 772, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			LoadAssetPackageRecursiveWithoutCache(assetGUID, assetData.FilePath, assetData.FilePath);
			break;
		}
		ModManager.AwakeProfiler?.StopOneLevel();
		return metacacheStatus;
	}

	private void CreateGlobalCache(AssetData assetPackage, string metaCacheFilePath)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (!Directory.Exists(assetPackage.MetaCacheFolderPath))
		{
			Directory.CreateDirectory(assetPackage.MetaCacheFolderPath);
		}
		if (File.Exists(metaCacheFilePath))
		{
			File.Delete(metaCacheFilePath);
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] files = Directory.GetFiles(assetPackage.MetaCacheFolderPath);
		foreach (string text in files)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			fileNameWithoutExtension = fileNameWithoutExtension.Replace(';', Path.DirectorySeparatorChar);
			fileNameWithoutExtension = Path.Combine(assetPackage.FilePath, fileNameWithoutExtension);
			if (!Directory.Exists(fileNameWithoutExtension))
			{
				UnityEngine.Debug.Log("Deleting old meta cache file " + text + " because the path " + fileNameWithoutExtension + " does not exist anymore.");
				File.Delete(text);
			}
			else
			{
				string value = File.ReadAllText(text);
				stringBuilder.Append(value);
			}
		}
		WriteAllText(metaCacheFilePath, stringBuilder.ToString());
		stopwatch.Stop();
		UnityEngine.Debug.Log($"Refreshing global meta cache for {assetPackage.FileName} in {stopwatch.ElapsedMilliseconds}ms.");
	}

	private bool AssetPackageCanUseCache(AssetData assetPackage)
	{
		switch (Path.GetFileNameWithoutExtension(assetPackage.FileName))
		{
		case "MySavedGames":
		case "MyPremadeHouseholds":
		case "MyOptions":
		case "Local":
			return false;
		default:
			return assetPackage.AssetType == AssetType.Mod;
		}
	}

	private void LoadAssetPackageFromGlobalCache(ulong assetPackageGUID, string rootPath)
	{
		string metaCacheFilePath = Path.Combine(rootPath, "_Metacache", "_Global.Metacache");
		FullAssetLoadingProfiler?.Start("LoadFilesFromCache", "LoadAssetPackageFromGlobalCache", 830, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		LoadFilesFromCache(rootPath, metaCacheFilePath, assetPackageGUID);
		FullAssetLoadingProfiler?.StopOneLevel();
	}

	private void LoadAssetPackageRecursiveFromCache(ulong assetPackageGUID, string rootPath, string folderPath)
	{
		FullAssetLoadingProfiler?.Start("Get Directories list", "LoadAssetPackageRecursiveFromCache", 837, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		string[] directories = Directory.GetDirectories(folderPath);
		FullAssetLoadingProfiler?.StopOneLevel();
		string metaCacheFilePath = GetMetaCacheFilePath(rootPath, folderPath);
		FullAssetLoadingProfiler?.Start("LoadFilesFromCache", "LoadAssetPackageRecursiveFromCache", 844, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		LoadFilesFromCache(rootPath, metaCacheFilePath, assetPackageGUID);
		FullAssetLoadingProfiler?.StopOneLevel();
		string[] array = directories;
		foreach (string text in array)
		{
			CreateAssetDataByExtension(text);
			if (IsMetaDirectoryToLoad(Path.GetFileName(text)))
			{
				AssetData assetData = RegisterAsset(text, 0uL, autoLoad: true, 0uL, null, rootPath);
				if (assetData != null)
				{
					assetData.ParentPackageAssetGUID = assetPackageGUID;
				}
				if (assetData == null)
				{
					LoadAssetPackageRecursiveFromCache(assetPackageGUID, rootPath, text);
				}
			}
		}
	}

	private static bool IsMetaDirectoryToLoad(string directoryname)
	{
		if (!directoryname.StartsWith("_"))
		{
			return !directoryname.StartsWith(".git");
		}
		return false;
	}

	private void LoadAssetPackageRecursiveWithoutCache(ulong assetPackageGUID, string rootPath, string folderPath)
	{
		FullAssetLoadingProfiler?.Start("Get Directories list", "LoadAssetPackageRecursiveWithoutCache", 874, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		string[] files = Directory.GetFiles(folderPath);
		string[] directories = Directory.GetDirectories(folderPath);
		FullAssetLoadingProfiler?.StopOneLevel();
		string[] array = files;
		foreach (string filePath in array)
		{
			AssetData assetData = RegisterAsset(filePath, 0uL, autoLoad: true, 0uL, null, rootPath);
			if (assetData != null)
			{
				assetData.ParentPackageAssetGUID = assetPackageGUID;
			}
		}
		array = directories;
		foreach (string text in array)
		{
			if ((CreateAssetDataByExtension(text) != null || !text.CustomEndsWith(".character")) && IsMetaDirectoryToLoad(Path.GetFileName(text)))
			{
				AssetData assetData2 = RegisterAsset(text, 0uL, autoLoad: true, 0uL, null, rootPath);
				if (assetData2 != null)
				{
					assetData2.ParentPackageAssetGUID = assetPackageGUID;
				}
				if (assetData2 == null && !text.Contains(".saved"))
				{
					LoadAssetPackageRecursiveWithoutCache(assetPackageGUID, rootPath, text);
				}
			}
		}
	}

	private bool LoadAssetPackageRecursiveWithCacheIfValid(ulong assetPackageGUID, string rootPath, string folderPath)
	{
		FullAssetLoadingProfiler?.Start("Get Directories list", "LoadAssetPackageRecursiveWithCacheIfValid", 922, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		string[] files = Directory.GetFiles(folderPath);
		string[] directories = Directory.GetDirectories(folderPath);
		FullAssetLoadingProfiler?.StopOneLevel();
		string metaCacheFilePath = GetMetaCacheFilePath(rootPath, folderPath);
		FullAssetLoadingProfiler?.Start("IsMetaCacheValid", "LoadAssetPackageRecursiveWithCacheIfValid", 937, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		bool flag = IsMetaCacheValid(metaCacheFilePath, folderPath, files);
		FullAssetLoadingProfiler?.StopOneLevel();
		StringBuilder stringBuilder = null;
		string[] array;
		if (flag)
		{
			FullAssetLoadingProfiler?.Start("LoadFilesFromCache", "LoadAssetPackageRecursiveWithCacheIfValid", 944, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			LoadFilesFromCache(rootPath, metaCacheFilePath, assetPackageGUID);
			FullAssetLoadingProfiler?.StopOneLevel();
		}
		else
		{
			stringBuilder = new StringBuilder();
			array = files;
			foreach (string filePath in array)
			{
				long guid = 0L;
				long addressableCatalogGUID = 0L;
				string assetPackagePath = rootPath;
				AssetData assetData = RegisterAsset(filePath, (ulong)guid, autoLoad: true, (ulong)addressableCatalogGUID, stringBuilder, assetPackagePath);
				if (assetData != null)
				{
					assetData.ParentPackageAssetGUID = assetPackageGUID;
				}
			}
		}
		FullAssetLoadingProfiler?.Start("Process Directories", "LoadAssetPackageRecursiveWithCacheIfValid", 959, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		array = directories;
		foreach (string text in array)
		{
			if (IsMetaDirectoryToLoad(Path.GetFileName(text)))
			{
				FullAssetLoadingProfiler?.Start("RegisterAssetPart1 for directory", "LoadAssetPackageRecursiveWithCacheIfValid", 967, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
				long guid2 = 0L;
				long addressableCatalogGUID2 = 0L;
				string assetPackagePath = rootPath;
				AssetData assetData2 = RegisterAssetPart1(text, (ulong)guid2, (ulong)addressableCatalogGUID2, stringBuilder, assetPackagePath);
				if (assetData2 != null)
				{
					assetData2.ParentPackageAssetGUID = assetPackageGUID;
				}
				FullAssetLoadingProfiler?.StopOneLevel();
				FullAssetLoadingProfiler?.Start("RegisterAssetPart2 for directory if needed", "LoadAssetPackageRecursiveWithCacheIfValid", 976, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
				if (assetData2 != null && !flag)
				{
					RegisterAssetPart2(assetData2);
				}
				FullAssetLoadingProfiler?.StopOneLevel();
				FullAssetLoadingProfiler?.Start("Decide to recurse or not", "LoadAssetPackageRecursiveWithCacheIfValid", 981, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
				if (assetData2 == null || !assetData2.IsPackageFolderAsset)
				{
					flag &= LoadAssetPackageRecursiveWithCacheIfValid(assetPackageGUID, rootPath, text);
				}
				FullAssetLoadingProfiler?.StopOneLevel();
				FullAssetLoadingProfiler?.StopOneLevel();
			}
		}
		if (stringBuilder != null)
		{
			string text2 = stringBuilder.ToString();
			text2 = text2.Replace("\r\n", "\n").Replace("\r", "\n");
			WriteAllText(metaCacheFilePath, text2);
		}
		return flag;
	}

	private void LoadFilesFromCache(string root, string metaCacheFilePath, ulong parentPackageAssetGUID)
	{
		ModManager.AwakeProfiler?.Start("File.ReadAllText", "LoadFilesFromCache", 1004, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		FullAssetLoadingProfiler?.Start("File.ReadAllText", "LoadFilesFromCache", 1005, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
		string text = File.ReadAllText(metaCacheFilePath);
		FullAssetLoadingProfiler?.StopOneLevel();
		ModManager.AwakeProfiler?.StopOneLevel();
		string[] array = text.Replace("\r\n", "\n").Replace("\r", "\n").Split(new string[1] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
		bool shouldTryToReimport = parentPackageAssetGUID != ModManager.MainModGUID && !ModManager.Instance.IsMainModPackagedWithBuild;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split('\n');
			string filePath = root + "/" + array3[0];
			string[] metaData = array3.Skip(1).ToArray();
			ModManager.AwakeProfiler?.Start("RegisterAssetFromMetaData", "LoadFilesFromCache", 1019, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			FullAssetLoadingProfiler?.Start("RegisterAsset", "LoadFilesFromCache", 1020, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\AssetManager.cs");
			AssetData assetData = RegisterAssetFromMetaData(filePath, metaData, shouldTryToReimport);
			FullAssetLoadingProfiler?.StopOneLevel();
			ModManager.AwakeProfiler?.StopOneLevel();
			if (assetData != null)
			{
				assetData.ParentPackageAssetGUID = parentPackageAssetGUID;
			}
		}
	}

	private bool IsMetaCacheValid(string metaCacheFilePath, string directoryPath, string[] files)
	{
		if (!File.Exists(metaCacheFilePath))
		{
			UnityEngine.Debug.Log("Meta cache file does not exist: " + metaCacheFilePath);
			return false;
		}
		long ticks = File.GetLastWriteTime(metaCacheFilePath).Ticks;
		long ticks2 = Directory.GetLastWriteTime(directoryPath).Ticks;
		if (ticks2 > ticks)
		{
			UnityEngine.Debug.Log($"Meta cache file is outdated for {directoryPath}. Cache last write time: {new DateTime(ticks)} > Directory last write time: {new DateTime(ticks2)}");
			return false;
		}
		foreach (string text in files)
		{
			long ticks3 = File.GetLastWriteTime(text).Ticks;
			if (ticks3 > ticks)
			{
				UnityEngine.Debug.Log($"Meta cache file is outdated for {text}. Cache last write time: {new DateTime(ticks)} > File last write time: {new DateTime(ticks3)}");
				return false;
			}
		}
		return true;
	}

	private string GetMetaCacheFilePath(string rootPath, string folderPath)
	{
		string text = folderPath.Substring(rootPath.Length);
		if (text.Length > 0 && text[0] == Path.DirectorySeparatorChar)
		{
			text = text.Substring(1);
		}
		string path = text.Replace(Path.DirectorySeparatorChar, ';') + ".Metacache";
		return Path.Combine(rootPath, "_Metacache", path);
	}

	public void UnloadAssetPackage(ulong assetGUID)
	{
		if (!_assets.ContainsKey(assetGUID))
		{
			return;
		}
		AssetData assetData = _assets[assetGUID];
		if (!assetData.IsPackageFolderAsset)
		{
			UnityEngine.Debug.LogError("Do not call UnloadAssetPackage on assets that are no packages.");
			return;
		}
		assetData.IsLoaded = false;
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value.ParentPackageAssetGUID == assetGUID)
			{
				list.Add(asset.Key);
			}
		}
		foreach (ulong item in list)
		{
			_assets[item].Unload();
		}
		foreach (ulong item2 in list)
		{
			_assets.Remove(item2);
		}
	}

	private void UpdateAssetReimporting()
	{
		if (ReimportNeeded && !IsReimporting)
		{
			StartCoroutine(AssetReimportingRoutine());
		}
	}

	private IEnumerator AssetReimportingRoutine()
	{
		ReimportNeeded = false;
		IsReimporting = true;
		List<ulong> assetsToReimport = new List<ulong>();
		foreach (KeyValuePair<ulong, AssetData> asset2 in _assets)
		{
			if (asset2.Value.IsImportDirty)
			{
				assetsToReimport.Add(asset2.Key);
			}
		}
		if (assetsToReimport.Count == 0)
		{
			IsReimporting = false;
			yield break;
		}
		UIFloatingText uiFloatingText = UI.Get<UIFloatingText>();
		ulong floatingTextProfile = Settings.Get<FloatingText>().ProfileReimportingAssets;
		uiFloatingText.ShowAtCenterOfScreen(floatingTextProfile, TranslationManager.Get("UIPrompt_ReimportingAssets"));
		yield return null;
		yield return null;
		for (int i = 0; i < assetsToReimport.Count; i++)
		{
			AssetData asset = _assets[assetsToReimport[i]];
			string text = TranslationManager.Get("AssetManager_ReimportingProgress") + " " + (i + 1) + " / " + assetsToReimport.Count + "\n" + asset.FileNameNoExtension + " (" + asset.AssetType.ToString() + ")";
			uiFloatingText.ShowAtCenterOfScreen(floatingTextProfile, text);
			asset.Reimport();
			while (asset.IsReimporting)
			{
				yield return null;
			}
		}
		yield return null;
		uiFloatingText.ShowAtCenterOfScreen(floatingTextProfile, TranslationManager.Get("AssetManager_ReimportedAssetCount", assetsToReimport.Count.ToString()));
		yield return new WaitForSecondsRealtime(1.25f);
		uiFloatingText.HideAllItemsWithProfile(floatingTextProfile);
		IsReimporting = false;
	}

	public string GetFileHash(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return "";
		}
		FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
		byte[] array = new byte[fileStream.Length];
		int num = 10;
		int num2 = 13;
		int count = 0;
		int num3;
		while ((num3 = fileStream.ReadByte()) != -1)
		{
			if (num3 != num && num3 != num2)
			{
				array[count++] = Convert.ToByte(num3);
			}
		}
		fileStream.Close();
		byte[] array2 = HashAlgorithm.Create().ComputeHash(array, 0, count);
		StringBuilder stringBuilder = new StringBuilder(array2.Length * 2);
		string text = "0123456789ABCDEF";
		byte[] array3 = array2;
		foreach (byte b in array3)
		{
			stringBuilder.Append(text[b >> 4]);
			stringBuilder.Append(text[b & 0xF]);
		}
		return stringBuilder.ToString();
	}

	public static ulong GetNewGUID()
	{
		ulong num = 1uL;
		ulong num2 = 9200000000000000000uL;
		byte[] array = new byte[8];
		_randomGuidGeneration.NextBytes(array);
		ulong num3 = BitConverter.ToUInt64(array, 0);
		return num + num3 % (num2 - num);
	}

	public Sprite GetIconAssociatedWithAssetFileType(string path)
	{
		foreach (IconDefinition spriteIconFile in SpriteIconFiles)
		{
			if (path.CustomEndsWith("." + spriteIconFile.Extension))
			{
				return spriteIconFile.Icon;
			}
		}
		return DefaultFileSprite;
	}

	private AssetData CreateAddressableAssetDataByExtension(string fileName)
	{
		switch (fileName.Substring(fileName.LastIndexOf(".") + 1).ToLower())
		{
		case "fbx":
			if (fileName.Contains("Animation"))
			{
				return new AssetAnimation
				{
					FilePath = fileName
				};
			}
			if (fileName.CustomEndsWith("Rig.fbx"))
			{
				return new AssetRig
				{
					FilePath = fileName
				};
			}
			return new AssetMesh
			{
				FilePath = fileName
			};
		case "anim":
			return new AssetAnimation
			{
				FilePath = fileName
			};
		case "prefab":
			if (fileName.Contains("Rig"))
			{
				return new AssetRig
				{
					FilePath = fileName
				};
			}
			return new AssetMesh
			{
				FilePath = fileName
			};
		case "png":
			return new AssetTexture
			{
				FilePath = fileName
			};
		default:
			return null;
		}
	}

	private AssetData CreateAssetDataByExtension(string filePath)
	{
		filePath = filePath.Replace('\\', '/').Trim();
		string text = filePath.Substring(filePath.LastIndexOf(".") + 1).ToLower().Trim();
		switch (text)
		{
		case "meta":
		case "import":
		case "thumbnail":
		case "md":
		case "bundle":
			return null;
		case "obj":
		case "fbx":
			if (filePath.CustomEndsWith("Deformation.fbx") || filePath.CustomEndsWith("Deformation.obj"))
			{
				return new AssetMeshDeformationTarget
				{
					FilePath = filePath
				};
			}
			if (filePath.CustomEndsWith("Rig.fbx"))
			{
				return new AssetRig
				{
					FilePath = filePath
				};
			}
			if (filePath.Contains("Animation.fbx"))
			{
				return new AssetAnimation
				{
					FilePath = filePath
				};
			}
			return new AssetMesh
			{
				FilePath = filePath
			};
		default:
			switch (text)
			{
			case "anim":
				return new AssetAnimation
				{
					FilePath = filePath
				};
			case "png":
			case "jpg":
			case "jpeg":
				if (filePath.Contains("TextureMap"))
				{
					return new AssetTextureMap
					{
						FilePath = filePath
					};
				}
				return new AssetTexture
				{
					FilePath = filePath
				};
			case "txt":
				return new AssetText
				{
					FilePath = filePath
				};
			case "setting":
				return new AssetSetting(filePath);
			case "prefab":
				return new AssetPrefab
				{
					FilePath = filePath
				};
			case "saved":
				return new AssetSavedGame
				{
					FilePath = filePath
				};
			case "gamestats":
				return new AssetSavedGameStats
				{
					FilePath = filePath
				};
			case "mod":
				return new AssetMod
				{
					FilePath = filePath
				};
			case "character":
				if (Directory.Exists(filePath) && Directory.GetFiles(filePath).Length == 0)
				{
					Directory.Delete(filePath);
					return null;
				}
				return new AssetCharacter
				{
					FilePath = filePath
				};
			case "charactervisual":
				return new AssetCharacterVisual
				{
					FilePath = filePath
				};
			case "household":
				return new AssetHousehold
				{
					FilePath = filePath
				};
			case "outfit":
				return new AssetOutfit
				{
					FilePath = filePath
				};
			case "terrain":
				return new AssetTerrain
				{
					FilePath = filePath
				};
			case "lotperimeters":
				return new AssetLotPerimeters
				{
					FilePath = filePath
				};
			case "lot":
				return new AssetLot
				{
					FilePath = filePath
				};
			case "roads":
				return new AssetRoads
				{
					FilePath = filePath
				};
			case "town":
				return new AssetTown
				{
					FilePath = filePath
				};
			case "ogg":
			case "mp3":
			case "wav":
				return new AssetAudio
				{
					FilePath = filePath
				};
			case "ttf":
				return new AssetFont
				{
					FilePath = filePath
				};
			case "catalog":
				return new AssetAddressableCatalog
				{
					FilePath = filePath
				};
			}
			break;
		case null:
			break;
		}
		return null;
	}

	public string GetAddressableCatalogPathByBundleName(string catalogGUID)
	{
		return GetAsset(ulong.Parse(catalogGUID)).FilePath.Replace("catalog", "bundle");
	}

	private AssetData RegisterResourceAsset(string filePath, ulong GUID)
	{
		AssetData assetData = CreateResourceAssetFromPath(filePath);
		if (assetData == null)
		{
			UnityEngine.Debug.LogError("Could not register " + filePath);
			return null;
		}
		assetData.IsResourceAsset = true;
		assetData.GUID = GUID;
		if (_assets.ContainsKey(assetData.GUID))
		{
			UnityEngine.Debug.LogError($"Could not register {assetData.FileName}. An asset already exists with GUID {assetData.GUID} and type {_assets[assetData.GUID].GetType()}");
			return null;
		}
		_assets[assetData.GUID] = assetData;
		if (assetData.LoadAtStart)
		{
			assetData.TriggerLoadProcess();
		}
		return assetData;
	}

	private AssetData CreateResourceAssetFromPath(string filePath)
	{
		string text = filePath.Substring(filePath.LastIndexOf(".") + 1).ToLower();
		if (text == "fbx")
		{
			if (filePath.Contains("Animation"))
			{
				return new AssetAnimation
				{
					FilePath = filePath
				};
			}
			if (filePath.Contains("Rig"))
			{
				return new AssetRig
				{
					FilePath = filePath
				};
			}
		}
		else if (text == "anim")
		{
			return new AssetAnimation
			{
				FilePath = filePath
			};
		}
		return null;
	}

	private ulong GetNewResourceGUIDFromUnityGUID(string GUID)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] bytes = sHA.ComputeHash(Encoding.Default.GetBytes(GUID));
		Array.Resize(ref bytes, bytes.Length + bytes.Length % 8);
		return (from i in Enumerable.Range(0, bytes.Length / 8)
			select BitConverter.ToUInt64(bytes, i * 8)).Aggregate((ulong x, ulong y) => x ^ y);
	}

	public static string GetGameVersionNameAndNumericalPrefix()
	{
		GameVersion gameVersion = Settings.Get<GameVersion>();
		int gameVersion2 = GameVersion;
		GameVersionData gameVersionData = null;
		if (gameVersion.GameVersionData != null)
		{
			GameVersionData[] gameVersionData2 = gameVersion.GameVersionData;
			foreach (GameVersionData gameVersionData3 in gameVersionData2)
			{
				if (gameVersion2 >= gameVersionData3.StartsAtVersion)
				{
					gameVersionData = gameVersionData3;
				}
			}
		}
		string text = "";
		if (gameVersionData != null)
		{
			if (gameVersionData.AppendDisplayNameToVersionPrefix && gameVersionData.DisplayName != null && gameVersionData.DisplayName.Length > 0)
			{
				text = text + TranslationManager.Get("GameVersion_" + gameVersionData.DisplayName) + " ";
			}
			text += gameVersionData.VersionPrefix;
		}
		return text;
	}

	public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourceDir);
		if (!directoryInfo.Exists)
		{
			return;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		Directory.CreateDirectory(destinationDir);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string destFileName = Path.Combine(destinationDir, fileInfo.Name);
			fileInfo.CopyTo(destFileName);
		}
		if (recursive)
		{
			DirectoryInfo[] array = directories;
			foreach (DirectoryInfo directoryInfo2 in array)
			{
				string destinationDir2 = Path.Combine(destinationDir, directoryInfo2.Name);
				CopyDirectory(directoryInfo2.FullName, destinationDir2, recursive: true);
			}
		}
	}

	public static void WriteAllText(string path, string contents)
	{
		string text = path + ".tmp";
		using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			using StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.Write(contents);
			streamWriter.Flush();
			fileStream.Flush(flushToDisk: true);
		}
		if (File.Exists(path))
		{
			File.Delete(path);
			File.Move(text, path);
		}
		else
		{
			File.Move(text, path);
		}
	}

	public Dictionary<ulong, AssetData> GetAssetDictionary()
	{
		return _assets;
	}

	public string GetAssetName(ulong assetGuid)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return "Asset not found";
		}
		return _assets[assetGuid].FileName;
	}

	public bool HasAsset(ulong assetGuid)
	{
		return _assets.ContainsKey(assetGuid);
	}

	public AssetData GetAsset(ulong assetGuid)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		return _assets[assetGuid];
	}

	public T GetAssetOfTypeInPackage<T>(ulong parentPackageGUID) where T : class
	{
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value.ParentPackageAssetGUID == parentPackageGUID && asset.Value is T)
			{
				return asset.Value as T;
			}
		}
		return null;
	}

	public T GetAssetOfType<T>() where T : class
	{
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value is T)
			{
				return asset.Value as T;
			}
		}
		return null;
	}

	public T GetAssetOfType<T>(ulong assetGUID) where T : class
	{
		if (!_assets.ContainsKey(assetGUID))
		{
			return null;
		}
		return _assets[assetGUID] as T;
	}

	public (AssetData[] assets, int count) GetAssets()
	{
		int num = 0;
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (_assetQueryResultBuffer.Length <= num)
			{
				Array.Resize(ref _assetQueryResultBuffer, _assetQueryResultBuffer.Length + 10);
			}
			_assetQueryResultBuffer[num++] = asset.Value;
		}
		return (assets: _assetQueryResultBuffer, count: num);
	}

	public (AssetData[] assets, int count) GetAssetsInPackage(ulong parentPackageGUID)
	{
		int num = 0;
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value.ParentPackageAssetGUID == parentPackageGUID)
			{
				if (_assetQueryResultBuffer.Length <= num)
				{
					Array.Resize(ref _assetQueryResultBuffer, _assetQueryResultBuffer.Length + 10);
				}
				_assetQueryResultBuffer[num++] = asset.Value;
			}
		}
		return (assets: _assetQueryResultBuffer, count: num);
	}

	public (AssetData[] assets, int count) GetAssetsOfTypeInPackage<T>(ulong parentPackageGUID)
	{
		int num = 0;
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value.ParentPackageAssetGUID == parentPackageGUID && asset.Value is T)
			{
				if (_assetQueryResultBuffer.Length <= num)
				{
					Array.Resize(ref _assetQueryResultBuffer, _assetQueryResultBuffer.Length + 10);
				}
				_assetQueryResultBuffer[num++] = asset.Value;
			}
		}
		return (assets: _assetQueryResultBuffer, count: num);
	}

	public (AssetData[] assets, int count) GetAssetsOfType<T>()
	{
		int num = 0;
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value is T)
			{
				if (_assetQueryResultBuffer.Length <= num)
				{
					Array.Resize(ref _assetQueryResultBuffer, _assetQueryResultBuffer.Length + 10);
				}
				_assetQueryResultBuffer[num++] = asset.Value;
			}
		}
		return (assets: _assetQueryResultBuffer, count: num);
	}

	public List<AssetSetting> GetOrderedTypeSettings(Type type)
	{
		List<AssetSetting> list = new List<AssetSetting>();
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (!(asset.Value is AssetSetting))
			{
				continue;
			}
			AssetSetting assetSetting = asset.Value as AssetSetting;
			if (assetSetting.IsSettingType && !(assetSetting.SettingType != type))
			{
				if (assetSetting.ParentPackageAssetGUID == ModManager.MainModGUID)
				{
					list.Insert(0, assetSetting);
				}
				else
				{
					list.Add(assetSetting);
				}
			}
		}
		return list;
	}

	public AssetSetting GetOrCreateSettingOfTypeInMod(Type type, ulong modGUID)
	{
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			AssetData value = asset.Value;
			if (value.ParentPackageAssetGUID == modGUID && value is AssetSetting)
			{
				AssetSetting assetSetting = asset.Value as AssetSetting;
				if (assetSetting.IsSettingType && !(assetSetting.SettingType != type))
				{
					return assetSetting;
				}
			}
		}
		string fileName = type.ToString().Split('.')[^1];
		string text = GetAsset(modGUID).FilePath + "/Settings";
		Directory.CreateDirectory(text);
		AssetSetting assetSetting2 = (AssetSetting)CreateNewAssetFile(text, "setting", modGUID, fileName, 0uL);
		assetSetting2.IsSettingType = true;
		assetSetting2.SettingType = type;
		WriteMetaFile(assetSetting2);
		ManifestItem manifestItem = new ManifestItem(ManifestOperation.Object, 0, null, type.ToString());
		WriteAllText(assetSetting2.FilePath, manifestItem.ToString(0));
		return assetSetting2;
	}

	public Type DeleteSettingOfTypeInMod(string settingTypeName, ulong modGUID)
	{
		Type result = null;
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			AssetData value = asset.Value;
			if (value.ParentPackageAssetGUID == modGUID && value is AssetSetting)
			{
				AssetSetting assetSetting = asset.Value as AssetSetting;
				if (assetSetting.IsSettingType && !(assetSetting.SettingType.ToString() != settingTypeName))
				{
					list.Add(value.GUID);
					result = assetSetting.SettingType;
				}
			}
		}
		foreach (ulong item in list)
		{
			DeleteAsset(item);
		}
		return result;
	}

	public AssetPrefab CreateAssetPrefabInMod(ulong modGUID, string directory, string fileName)
	{
		AssetPrefab assetPrefab = (AssetPrefab)CreateNewAssetFile(directory, "prefab", modGUID, fileName, 0uL);
		assetPrefab.CreateNewDefault();
		WriteMetaFile(assetPrefab);
		return assetPrefab;
	}

	public AssetData GetAssetAtPath(string path)
	{
		foreach (KeyValuePair<ulong, AssetData> asset in _assets)
		{
			if (asset.Value.FilePath == path)
			{
				return asset.Value;
			}
		}
		return null;
	}

	public Texture2D GetTexture(ulong assetGuid)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		return ((AssetTexture)_assets[assetGuid]).Texture;
	}

	public Sprite GetSprite(ulong assetGuid)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		return ((AssetTexture)_assets[assetGuid]).Sprite;
	}

	public Mesh GetMesh(ulong assetGuid, bool async = false)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		AssetMesh obj = (AssetMesh)_assets[assetGuid];
		obj.AsyncLoad = async;
		return obj.Mesh;
	}

	public GameObject GetRig(ulong assetGuid, bool async = false)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		AssetRig obj = (AssetRig)_assets[assetGuid];
		obj.AsyncLoad = async;
		return obj.Rig;
	}

	public AnimationClip GetAnimation(ulong assetGuid, bool async = false)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		AssetAnimation obj = (AssetAnimation)_assets[assetGuid];
		obj.AsyncLoad = async;
		return obj.Animation;
	}

	public AudioClip GetAudio(ulong assetGuid, bool async = false)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		AssetAudio obj = (AssetAudio)_assets[assetGuid];
		obj.AsyncLoad = async;
		return obj.AudioClip;
	}

	public AssetPrefab GetPrefab(ulong assetGuid)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		return (AssetPrefab)_assets[assetGuid];
	}

	public AssetCharacter GetCharacter(ulong assetGuid)
	{
		if (!_assets.ContainsKey(assetGuid))
		{
			return null;
		}
		return (AssetCharacter)_assets[assetGuid];
	}
}
