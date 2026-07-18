using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Setting;
using UnityEngine;

public class ModManager : MonoBehaviour
{
	public const string StartingModBeingEditedPlayerPrefKey = "StartingModBeingEdited";

	public const string MySavedGamesModName = "MySavedGames";

	public const string MyPremadeHouseholdModName = "MyPremadeHouseholds";

	public const string MyPremadeOutfitsModName = "MyPremadeOutfits";

	public const string MyPremadeLotsModName = "MyPremadeLot";

	public const string LocalModName = "Local";

	public const string UserOptionsModName = "MyOptions";

	public const string MetaCacheFolderName = "_Metacache";

	public const string EnableAllModsPlayerPrefKey = "EnableAllMods";

	private bool _isEnabledModsDirty = true;

	private bool _showLoadingScreen;

	private float _waitingForLoadingScreen;

	private bool _setMainModPathExists;

	private bool _persistentMainModPathExists;

	private List<ulong> _loadedLocalModWithPublishedFileId = new List<ulong>();

	public static CodeProfiler AwakeProfiler;

	public static CodeProfiler RegisterAssetProfiler;

	public AssetMod MySavedGamesMod => GetOrCreateSystemModByName("MySavedGames");

	public AssetMod MyPremadeHouseholdMod => GetOrCreateSystemModByName("MyPremadeHouseholds");

	public AssetMod MyPremadeOutfitsMod => GetOrCreateSystemModByName("MyPremadeOutfits");

	public AssetMod MyPremadeLotsMod => GetOrCreateSystemModByName("MyPremadeLot");

	public AssetMod LocalMod => GetOrCreateSystemModByName("Local");

	public AssetMod MyOptionsMod => GetOrCreateSystemModByName("MyOptions");

	public static ModManager Instance { get; private set; }

	public static ulong MainModGUID => 1uL;

	public List<ulong> Mods { get; private set; }

	public ulong ModBeingEdited { get; private set; }

	public bool IsMainModBeingEdited => ModBeingEdited == MainModGUID;

	public bool IsEditingOtherLanguageTranslationInMainMod { get; set; }

	public bool IsMainModBeingEditedConsideringLanguageTranslations
	{
		get
		{
			if (IsMainModBeingEdited)
			{
				return !IsEditingOtherLanguageTranslationInMainMod;
			}
			return false;
		}
	}

	public int LastChangedModEditedFrameCount { get; private set; }

	public string DataPath => Application.persistentDataPath;

	private string PlayerMainModPath
	{
		get
		{
			string text = "/../Main.mod";
			if (Application.platform == RuntimePlatform.OSXPlayer)
			{
				text = "/../../Main.mod";
			}
			return Application.dataPath + text;
		}
	}

	private string WorkshopContentPath
	{
		get
		{
			string text = "/../../../workshop/content/" + 1118520;
			if (Application.platform == RuntimePlatform.OSXPlayer)
			{
				text = "/../../../../workshop/content/" + 1118520;
			}
			return Application.dataPath + text;
		}
	}

	public bool IsMainModPackagedWithBuild
	{
		get
		{
			if (Application.isEditor)
			{
				return false;
			}
			return Directory.Exists(PlayerMainModPath + "/");
		}
	}

	public string MainModPath
	{
		get
		{
			if (IsMainModPackagedWithBuild)
			{
				return PlayerMainModPath;
			}
			return Application.persistentDataPath + "/Main.mod";
		}
	}

	public string SteamContentPath
	{
		get
		{
			string text = SteamworksService.Instance.GetAppFolder() + "/../../workshop/content/" + 1118520 + "/";
			if (SteamworksService.Instance.isActiveAndEnabled)
			{
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				return text;
			}
			string workshopContentPath = WorkshopContentPath;
			if (!Directory.Exists(workshopContentPath))
			{
				Directory.CreateDirectory(workshopContentPath);
			}
			return workshopContentPath;
		}
	}

	public ulong DefaultWorkshopPreviewPicture => 3203720527309893500uL;

	private void Awake()
	{
		Instance = this;
		if (!PlayerPrefs.HasKey("StartingModBeingEdited"))
		{
			PlayerPrefs.SetString("StartingModBeingEdited", "0");
		}
		if (!PlayerPrefs.HasKey("EnableAllMods"))
		{
			PlayerPrefs.SetInt("EnableAllMods", 1);
		}
		if (ulong.TryParse(PlayerPrefs.GetString("StartingModBeingEdited"), out var result))
		{
			ModBeingEdited = result;
		}
		else if (Application.isEditor)
		{
			ModBeingEdited = MainModGUID;
		}
		else
		{
			ModBeingEdited = 0uL;
		}
		AssetManager.Instance.ReadReimportInfoFile();
		AwakeProfiler?.Start("Total Awake Mod Loading Time", "Awake", 170, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		RegisterAssetProfiler?.Start("Total Awake AssetRegisters Loading Time", "Awake", 171, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		AssetManager.AssetLoadedProfiler?.Start("Total Awake Asset Loading Time", "Awake", 172, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		LoadAllMods();
		RefreshCurrentlyLoadedMods();
		MonoBehaviour.print("Mods loaded: " + Mods.Count);
		if (AwakeProfiler != null)
		{
			AwakeProfiler.StopOneLevel();
			AwakeProfiler.PrintAll();
		}
		if (RegisterAssetProfiler != null)
		{
			RegisterAssetProfiler.StopOneLevel();
			RegisterAssetProfiler.PrintAll(includeCallingFunctionNames: false, includeURLs: false);
		}
		if (AssetManager.AssetLoadedProfiler != null)
		{
			AssetManager.AssetLoadedProfiler.StopOneLevel();
			AssetManager.AssetLoadedProfiler.PrintAll(includeCallingFunctionNames: false, includeURLs: false);
		}
	}

	private void Update()
	{
		RefreshCurrentlyLoadedMods();
	}

	private void LoadAllMods()
	{
		AwakeProfiler?.Start("LoadAllMods", "LoadAllMods", 206, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		Mods = new List<ulong>();
		GetOrCreateSystemModByName("Local", refreshListImmediately: false);
		GetOrCreateSystemModByName("MyOptions", refreshListImmediately: false);
		AwakeProfiler?.Start("LoadMainMod", "LoadAllMods", 215, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		LoadExistingMod(MainModPath);
		AwakeProfiler?.StopOneLevel();
		foreach (string item in Directory.GetDirectories(DataPath, "*", SearchOption.TopDirectoryOnly).ToList())
		{
			if (item.CustomEndsWith("Main.mod") || item.CustomEndsWith("Local.mod") || item.CustomEndsWith("MyOptions.mod"))
			{
				continue;
			}
			string a = item.Substring(item.LastIndexOf("\\") + 1);
			AwakeProfiler?.Start("LoadOtherMods", "LoadAllMods", 228, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
			if (a.CustomEndsWith(".mod"))
			{
				AssetMod assetMod = LoadExistingMod(item);
				if (assetMod.PublishedFileId != 0)
				{
					_loadedLocalModWithPublishedFileId.Add(assetMod.PublishedFileId);
				}
			}
			AwakeProfiler?.StopOneLevel();
		}
		AwakeProfiler?.StopOneLevel();
	}

	public void RefreshCurrentlyLoadedMods()
	{
		if (SteamworksService.Instance.ModsCurrentlyBeingLoaded || !_isEnabledModsDirty)
		{
			return;
		}
		if (_showLoadingScreen)
		{
			UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UILoadingScreen_Loading"));
			_showLoadingScreen = false;
			_waitingForLoadingScreen = 0.5f;
			return;
		}
		if (_waitingForLoadingScreen > 0f)
		{
			_waitingForLoadingScreen -= Time.fixedDeltaTime;
			return;
		}
		AwakeProfiler?.Start("RefreshCurrentlyLoadedMods", "RefreshCurrentlyLoadedMods", 267, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		Debug.Log("Refreshing currently loaded mods");
		_isEnabledModsDirty = false;
		bool flag = false;
		for (int i = 0; i < Mods.Count; i++)
		{
			ulong num = Mods[i];
			AwakeProfiler?.Start("LoadAMod", "RefreshCurrentlyLoadedMods", 278, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
			AwakeProfiler?.Start("GetAsset", "RefreshCurrentlyLoadedMods", 279, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
			AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(num);
			AwakeProfiler?.StopOneLevel();
			bool flag2 = PlayerPrefs.GetInt("EnableAllMods") == 1;
			bool flag3 = assetMod.Enabled && (ModBeingEdited == num || IsBaseMod(num) || (ModBeingEdited == 0 && flag2));
			if (flag3 && !assetMod.IsLoaded)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				AssetManager.FullAssetLoadingProfiler?.Start("LoadAssetPackageRecursive", "RefreshCurrentlyLoadedMods", 290, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
				AwakeProfiler?.Start("LoadAssetPackageRecursive", "RefreshCurrentlyLoadedMods", 291, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
				AssetManager.MetacacheStatus metacacheStatus = AssetManager.Instance.LoadAssetPackage(num);
				AwakeProfiler?.StopOneLevel();
				MonoBehaviour.print(string.Format("Loaded asset database{0}of mod {1} in {2} seconds.", metacacheStatus switch
				{
					AssetManager.MetacacheStatus.ForceUseGlobalCache => " (From global metacache) ", 
					AssetManager.MetacacheStatus.RebuildCacheIfOld => " ", 
					AssetManager.MetacacheStatus.NoCache => " (No metacache) ", 
					_ => "", 
				}, assetMod.ModName, Time.realtimeSinceStartup - realtimeSinceStartup));
				AssetManager.FullAssetLoadingProfiler?.StopOneLevel();
				AssetManager.FullAssetLoadingProfiler?.PrintAll(includeCallingFunctionNames: true);
				AssetManager.FullAssetLoadingProfiler = null;
				flag = true;
			}
			else if (!flag3 && assetMod.IsLoaded)
			{
				assetMod.Unload();
				MonoBehaviour.print("Unloaded asset database of mod " + assetMod.ModName);
				ulong modBeingEdited = 0uL;
				flag = true;
				if (ModBeingEdited == num)
				{
					ModBeingEdited = modBeingEdited;
				}
			}
			AwakeProfiler?.StopOneLevel();
		}
		if (flag)
		{
			Settings.Instance.IsSettingsCompilationDirty = true;
			VoiceOverManager.Instance.RefreshVoiceOverAudioList();
			FootstepManager.Instance.RefreshFootstepAudioList();
		}
		AwakeProfiler?.Start("LoadLanguageModBasedOnCurrentLanguage", "RefreshCurrentlyLoadedMods", 337, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		LoadLanguageModBasedOnCurrentLanguage();
		AwakeProfiler?.StopOneLevel();
		AwakeProfiler?.StopOneLevel();
	}

	public void LoadLanguageModBasedOnCurrentLanguage()
	{
		ulong language = Settings.Get<GeneralOptions>().Language;
		bool flag = false;
		Language[] languages = Settings.Get<Translations>().Languages;
		foreach (Language obj in languages)
		{
			bool flag2 = obj.GUID == language;
			ulong languageModPackage = obj.LanguageModPackage;
			if (languageModPackage == 0L)
			{
				continue;
			}
			AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(languageModPackage);
			if (assetMod != null)
			{
				if (flag2 && !assetMod.IsLoaded)
				{
					AssetManager.Instance.LoadAssetPackage(languageModPackage);
					flag = true;
				}
				else if (!flag2 && assetMod.IsLoaded)
				{
					flag = true;
					assetMod.Unload();
				}
			}
		}
		if (flag)
		{
			Settings.Instance.ListOfDirtySettingTypesToCompile.Add(typeof(Translations));
			Settings.Instance.IsSettingsCompilationDirty = true;
			Settings.Instance.IsTranslationDirty = true;
		}
	}

	public void LoadSubscribedModById(ulong publishedModId, bool overwriteLastUploadTime = false)
	{
		string path = SteamContentPath + publishedModId;
		string[] directories = Directory.GetDirectories(path, "*.mod", SearchOption.TopDirectoryOnly);
		foreach (string modFolderPath in directories)
		{
			AssetMod assetMod = LoadExistingMod(modFolderPath);
			if (assetMod != null)
			{
				assetMod.IsFromWorkshop = true;
				if (overwriteLastUploadTime)
				{
					assetMod.LastUploadTime = DateTime.UtcNow.Ticks;
					assetMod.LatestFileWriteTime = DateTime.UtcNow.Ticks;
				}
				AssetManager.Instance.WriteMetaFile(assetMod);
			}
		}
		directories = Directory.GetFiles(path, "*.lot");
		foreach (string filePath in directories)
		{
			AssetData assetData = AssetManager.Instance.RegisterAsset(filePath, 0uL, autoLoad: true, 0uL);
			if (overwriteLastUploadTime && assetData != null)
			{
				AssetLot assetLot = assetData as AssetLot;
				assetLot.LastUploadTime = DateTime.UtcNow.Ticks;
				assetLot.LatestFileWriteTime = DateTime.UtcNow.Ticks;
				AssetManager.Instance.WriteMetaFile(assetLot);
			}
		}
		directories = Directory.GetDirectories(path, "*.household");
		foreach (string filePath2 in directories)
		{
			AssetData assetData2 = AssetManager.Instance.RegisterAsset(filePath2, 0uL, autoLoad: true, 0uL);
			if (overwriteLastUploadTime && assetData2 != null)
			{
				AssetHousehold assetHousehold = assetData2 as AssetHousehold;
				assetHousehold.LastUploadTime = DateTime.UtcNow.Ticks;
				assetHousehold.LatestFileWriteTime = DateTime.UtcNow.Ticks;
				AssetManager.Instance.WriteMetaFile(assetHousehold);
			}
		}
	}

	public AssetMod GetOrCreateSystemModByName(string modFolderName, bool refreshListImmediately = true)
	{
		string text = modFolderName + ".mod";
		foreach (ulong mod in Mods)
		{
			AssetData asset = AssetManager.Instance.GetAsset(mod);
			if (asset.FileName == text)
			{
				AssetMod assetMod = (AssetMod)asset;
				if (!assetMod.Enabled)
				{
					assetMod.Enabled = true;
					assetMod.IsSystemMod = true;
					assetMod.ModName = modFolderName;
					AssetManager.Instance.WriteMetaFile(assetMod);
				}
				return assetMod;
			}
		}
		string modFolderPath = DataPath + "/" + text;
		return CreateNewEmptyMod(text, isSystemMod: true, modFolderPath, userCreatedMod: false, refreshListImmediately);
	}

	public AssetMod CreateNewEmptyMod(string modName, bool isSystemMod, string modFolderPath = "", bool userCreatedMod = false, bool refreshListImmediately = true)
	{
		ulong newGUID = AssetManager.GetNewGUID();
		if (userCreatedMod)
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			string text = string.Join("", modName.Split(invalidFileNameChars, StringSplitOptions.RemoveEmptyEntries)).TrimEnd('.').Replace(" ", "") + "_" + newGUID + ".mod";
			modFolderPath = DataPath + "/" + text;
		}
		else if (modFolderPath == "")
		{
			modFolderPath = GetModFolderPath(newGUID);
		}
		Directory.CreateDirectory(modFolderPath);
		AssetMod assetMod = (AssetMod)AssetManager.Instance.RegisterAsset(modFolderPath, newGUID, autoLoad: true, 0uL);
		assetMod.ModName = modName;
		assetMod.CreationTime = DateTime.UtcNow.Ticks;
		assetMod.LastEditTime = DateTime.UtcNow.Ticks;
		assetMod.Enabled = true;
		assetMod.IsSystemMod = isSystemMod;
		AssetManager.Instance.WriteMetaFile(assetMod);
		MonoBehaviour.print("New mod created at " + modFolderPath);
		Mods.Add(newGUID);
		_isEnabledModsDirty = true;
		if (userCreatedMod)
		{
			_showLoadingScreen = true;
		}
		if (refreshListImmediately)
		{
			RefreshCurrentlyLoadedMods();
		}
		return assetMod;
	}

	public AssetMod LoadExistingMod(string modFolderPath)
	{
		AwakeProfiler?.Start("RegisterModAsset", "LoadExistingMod", 513, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Mods\\ModManager.cs");
		AssetData assetData = AssetManager.Instance.RegisterAsset(modFolderPath, 0uL, autoLoad: true, 0uL);
		AwakeProfiler?.StopOneLevel();
		AssetMod assetMod = (AssetMod)assetData;
		if (assetMod == null)
		{
			return null;
		}
		Mods.Add(assetMod.GUID);
		_isEnabledModsDirty = true;
		return assetMod;
	}

	public string GetModFolderPath(ulong guid)
	{
		AssetMod assetModByGUID = GetAssetModByGUID(guid);
		if (assetModByGUID != null)
		{
			return assetModByGUID.FilePath;
		}
		if (guid == 1)
		{
			return MainModPath;
		}
		return DataPath + "/" + guid + ".mod";
	}

	public AssetMod GetAssetModByGUID(ulong guid)
	{
		return (AssetMod)AssetManager.Instance.GetAsset(guid);
	}

	public void RenameModFile(AssetMod mod, string newModName)
	{
		string modName = newModName;
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		newModName = string.Join("", newModName.Split(invalidFileNameChars, StringSplitOptions.RemoveEmptyEntries)).TrimEnd('.');
		newModName = newModName.Replace(" ", "");
		string text = newModName + "_" + mod.GUID;
		string text2 = DataPath + "/" + text + ".mod";
		string modFolderPath = GetModFolderPath(mod.GUID);
		if (!(text2 == modFolderPath))
		{
			try
			{
				AssetManager.Instance.RenameAsset(mod.GUID, text);
			}
			catch (Exception ex)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex.Message, null, 0uL);
				return;
			}
			mod.FilePath = text2;
			mod.ModName = modName;
			AssetManager.Instance.WriteMetaFile(mod);
		}
	}

	public void DeleteMod(ulong guid)
	{
		AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(guid);
		DeleteMod(assetMod);
	}

	public void DeleteMod(AssetMod assetMod)
	{
		if (assetMod.Enabled)
		{
			assetMod.Enabled = false;
			_isEnabledModsDirty = true;
			_showLoadingScreen = true;
			RefreshCurrentlyLoadedMods();
		}
		assetMod.Unload();
		AssetManager.Instance.DeleteAsset(assetMod);
		Mods.Remove(assetMod.GUID);
		if (ModBeingEdited == assetMod.GUID)
		{
			if (Application.isEditor)
			{
				ModBeingEdited = MainModGUID;
			}
			else
			{
				ModBeingEdited = 0uL;
			}
		}
	}

	public void UnsubscribeToAllMods()
	{
		for (int num = Mods.Count - 1; num >= 0; num--)
		{
			AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(Mods[num]);
			if (!assetMod.IsMainMod && assetMod.IsFromWorkshop && assetMod.WorkshopStatus != SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner && assetMod.WorkshopStatus != SteamworksService.ModWorkshopStatus.Local && assetMod.WorkshopStatus != SteamworksService.ModWorkshopStatus.WorkshopLocal)
			{
				SteamworksService.Instance.Unsub(assetMod.PublishedFileId, assetMod.ModName);
				DeleteMod(assetMod);
			}
		}
	}

	public void SetIsModEnabled(ulong guid, bool isEnabled)
	{
		AssetMod assetMod = (AssetMod)AssetManager.Instance.GetAsset(guid);
		if (!assetMod.IsMainMod && assetMod.Enabled != isEnabled)
		{
			assetMod.Enabled = isEnabled;
			AssetManager.Instance.WriteMetaFile(assetMod);
			_isEnabledModsDirty = true;
			_showLoadingScreen = true;
		}
	}

	public void ToggleAllMods()
	{
		int num = PlayerPrefs.GetInt("EnableAllMods");
		PlayerPrefs.SetInt("EnableAllMods", (num != 1) ? 1 : 0);
		_isEnabledModsDirty = true;
		_showLoadingScreen = true;
	}

	public void SetEditedMod(ulong guid)
	{
		PlayerPrefs.SetString("StartingModBeingEdited", guid.ToString());
		ModBeingEdited = guid;
		_isEnabledModsDirty = true;
		_showLoadingScreen = true;
		LastChangedModEditedFrameCount = Time.frameCount;
	}

	public AssetData ImportAssetAtPath(string sourceFilePath, string subFolder = "")
	{
		string fileName = Path.GetFileName(sourceFilePath);
		MonoBehaviour.print("Import asset " + fileName);
		string text = GetModFolderPath(ModBeingEdited) + "/" + subFolder + fileName;
		File.Copy(sourceFilePath, text, overwrite: true);
		return AssetManager.Instance.RegisterAsset(text, 0uL, autoLoad: true, 0uL);
	}

	public AssetData ImportAssetAtPathInMod(string sourceFilePath, ulong modGUID, string subFolder = "")
	{
		string fileName = Path.GetFileName(sourceFilePath);
		MonoBehaviour.print("Import asset " + fileName);
		string text = GetModFolderPath(modGUID) + "/" + subFolder;
		string text2 = text + fileName;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		File.Copy(sourceFilePath, text2, overwrite: true);
		return AssetManager.Instance.RegisterAsset(text2, 0uL, autoLoad: true, 0uL);
	}

	public void AddAssetToPublishedFileId(ulong publishedFileId)
	{
		_loadedLocalModWithPublishedFileId.Add(publishedFileId);
	}

	public bool SubscribedModLoadedLocally(ulong publishedFileId)
	{
		return _loadedLocalModWithPublishedFileId.Contains(publishedFileId);
	}

	public bool IsBaseMod(ulong modGUID)
	{
		if (modGUID != MainModGUID && modGUID != MySavedGamesMod.GUID && modGUID != MyPremadeHouseholdMod.GUID && modGUID != MyPremadeLotsMod.GUID && modGUID != MyOptionsMod.GUID)
		{
			return modGUID == MyPremadeOutfitsMod.GUID;
		}
		return true;
	}

	public bool SetNewWorkshopAssetPreviewFile(IWorkshopAsset workshopAsset, string filePath, string thumbnailFilePath)
	{
		string extension = Path.GetExtension(filePath);
		FileInfo fileInfo = new FileInfo(filePath);
		if (extension != ".png" && extension != ".jpg")
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIMods_FormatRequiredPNGorJPG", null, 0uL);
			return false;
		}
		if (fileInfo.Length >= 1000000)
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIMods_ThumbnailTooLarge", null, 0uL);
			return false;
		}
		try
		{
			File.Delete(thumbnailFilePath);
			File.Copy(filePath, thumbnailFilePath);
		}
		catch (Exception ex)
		{
			UI.Get<UIPrompt>(0).ShowErrorOk(ex.ToString(), null, 0uL);
			return false;
		}
		workshopAsset.LatestFileWriteTime = DateTime.UtcNow.Ticks;
		return true;
	}
}
