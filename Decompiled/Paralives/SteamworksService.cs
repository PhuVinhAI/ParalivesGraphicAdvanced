using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Setting;
using Steamworks;
using Steamworks.Data;
using Steamworks.Ugc;
using UnityEngine;

public class SteamworksService : MonoBehaviour
{
	public enum ModWorkshopStatus
	{
		Undefined,
		Local,
		WorkshopLocal,
		WorkshopSubscribed,
		WorkshopSubscribedAndOwner,
		MainMod
	}

	public enum VisibilityStatus
	{
		Undefined,
		Public,
		FriendsOnly,
		Private
	}

	public class SteamWorkshopTag
	{
		public string DisplayName;

		public string EnglishName;

		public string TranslationKey => "SteamWorkshopTag_" + DisplayName;
	}

	private class ProgressClass : IProgress<float>
	{
		private float lastvalue;

		public void Report(float value)
		{
			if (!(lastvalue >= value))
			{
				lastvalue = value;
				if (value != 1f)
				{
					UI.Get<UISteamUpload>(0).UpdateProgress(value * 100f);
				}
			}
		}
	}

	public const int APP_ID = 1118520;

	public const long UploadTimeDeltaTolerance = 50000000L;

	private List<PublishedFileId> _playerWorkshopMods = new List<PublishedFileId>();

	private List<ulong> _modsWaitingToBeLoaded = new List<ulong>();

	public readonly SteamWorkshopTag[] AllSteamWorkshopTags = new SteamWorkshopTag[72]
	{
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Mod",
			EnglishName = "Mod"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_BuildMode",
			EnglishName = "Build Mode"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Furniture",
			EnglishName = "Furniture"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Table",
			EnglishName = "Table"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Seating",
			EnglishName = "Seating"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Beds",
			EnglishName = "Bed"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Appliance",
			EnglishName = "Appliance"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Electronic",
			EnglishName = "Electronic"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Lighting",
			EnglishName = "Lighting"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Hobby",
			EnglishName = "Hobby"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Baby",
			EnglishName = "Baby/Toddler"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Kid",
			EnglishName = "Kid"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Decor",
			EnglishName = "Decor"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Clutter",
			EnglishName = "Clutter"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Door",
			EnglishName = "Door"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Window",
			EnglishName = "Window"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Architectural",
			EnglishName = "Architectural"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_Nature",
			EnglishName = "Nature"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_BuildMode_WallFlooring",
			EnglishName = "Wall/Flooring"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Paramaker",
			EnglishName = "Paramaker"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Hairstyle",
			EnglishName = "Hairstyle"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_FacialHair",
			EnglishName = "Facial Hair"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_FacialDetail",
			EnglishName = "Facial Detail"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_FacialPreset",
			EnglishName = "Facial Preset"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Body",
			EnglishName = "Body"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Headwear",
			EnglishName = "Headwear"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Top",
			EnglishName = "Top"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Bottoms",
			EnglishName = "Bottoms"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Overall",
			EnglishName = "Overall"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Shoes",
			EnglishName = "Shoes"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Makeup",
			EnglishName = "Makeup"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Accessory",
			EnglishName = "Accessory"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Skin",
			EnglishName = "Skin"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_SkinDetail",
			EnglishName = "Skin Detail"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Tattoo",
			EnglishName = "Tattoo"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Pattern",
			EnglishName = "Pattern"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_Paramaker_Shader",
			EnglishName = "Shader"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_LiveMode",
			EnglishName = "Live Mode"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Personality",
			EnglishName = "Personality"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Interaction",
			EnglishName = "Interaction"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Animation",
			EnglishName = "Animation"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Autonomy",
			EnglishName = "Autonomy"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Occupation",
			EnglishName = "Occupation"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_TogetherCard",
			EnglishName = "Together Card"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_StoryCard",
			EnglishName = "Story Card"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Storyteller",
			EnglishName = "Storyteller"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Goal",
			EnglishName = "Goal"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Need",
			EnglishName = "Need"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Want",
			EnglishName = "Want"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Emotion",
			EnglishName = "Emotion"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Skill",
			EnglishName = "Skill"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_CookingRecipe",
			EnglishName = "Cooking Recipe"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_StatusEffect",
			EnglishName = "Status Effect"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Newspaper",
			EnglishName = "Newspaper"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Mail",
			EnglishName = "Mail"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_LiveMode_Collectible",
			EnglishName = "Collectible"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_General_Translation",
			EnglishName = "Translation"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_General_Interface",
			EnglishName = "Interface"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_General_Camera",
			EnglishName = "Camera"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Mod_General_Misc",
			EnglishName = "Misc"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Household_Household",
			EnglishName = "Household"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Household_SingleParafolk",
			EnglishName = "Single Parafolk"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Household_Couple",
			EnglishName = "Couple"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Household_Friend",
			EnglishName = "Friend"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Household_Family",
			EnglishName = "Family"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_Lot",
			EnglishName = "Lot"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_House",
			EnglishName = "House"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_Apartment",
			EnglishName = "Apartment"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_Shop",
			EnglishName = "Shop"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_Restaurant",
			EnglishName = "Restaurant"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_Park",
			EnglishName = "Park"
		},
		new SteamWorkshopTag
		{
			DisplayName = "Lot_Unique",
			EnglishName = "Unique"
		}
	};

	public static SteamworksService Instance { get; private set; }

	public bool EnableCallbacks { get; set; }

	public bool LoggedIn { get; set; }

	public bool CompletedInitialLaunchDownloads { get; set; }

	public bool ModsCurrentlyBeingLoaded { get; set; }

	public string TempUploadFolder => Application.persistentDataPath + "/TempWorkshopUpload/";

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (SteamClient.RestartAppIfNecessary(1118520u))
		{
			Debug.Log("Game not launched through Steam with Steamworks enabled, shutting down...");
			Application.Quit();
		}
		if (EnableCallbacks)
		{
			Dispatch.OnDebugCallback = delegate(CallbackType type, string str, bool server)
			{
				Debug.LogWarning(string.Format("[Callback {0} {1}]", type, server ? "server" : "client"));
				Debug.LogWarning(str);
			};
			Dispatch.OnException = delegate(Exception e)
			{
				Debug.LogError(e.Message);
			};
		}
		try
		{
			SteamClient.Init(1118520u);
			Task<ResultPage?> publishedItemTask = GetPublishedItems();
			publishedItemTask.GetAwaiter().OnCompleted(delegate
			{
				if (publishedItemTask.Result.HasValue)
				{
					foreach (Item entry in publishedItemTask.Result.Value.Entries)
					{
						_playerWorkshopMods.Add(entry.Id);
					}
				}
			});
			SteamUGC.OnDownloadItemResult += delegate
			{
			};
			SteamUGC.OnItemInstalled += delegate
			{
			};
			SteamUGC.OnItemSubscribed += delegate(AppId appID, PublishedFileId publishedFileId)
			{
				DownloadAndLoad(publishedFileId);
			};
			SteamUGC.OnItemUnsubscribed += delegate(AppId appID, PublishedFileId publishedFileId)
			{
				string steamContentPath = ModManager.Instance.SteamContentPath;
				PublishedFileId publishedFileId2 = publishedFileId;
				Directory.Delete(steamContentPath + publishedFileId2.ToString(), recursive: true);
			};
		}
		catch (Exception ex)
		{
			UI.Get<UIPrompt>().ShowErrorOk(ex.Message, null, 0uL);
		}
	}

	private void Update()
	{
		if (SteamClient.IsValid && SteamClient.IsLoggedOn)
		{
			LoggedIn = true;
			if (EnableCallbacks)
			{
				SteamClient.RunCallbacks();
			}
		}
		if (!CompletedInitialLaunchDownloads && LoggedIn)
		{
			ModsCurrentlyBeingLoaded = true;
			LoadWorkshopMods();
			CompletedInitialLaunchDownloads = true;
		}
		if (_modsWaitingToBeLoaded.Count > 0 && !ModsCurrentlyBeingLoaded)
		{
			StartCoroutine(LoadMods());
		}
	}

	private IEnumerator LoadMods()
	{
		ModsCurrentlyBeingLoaded = true;
		foreach (ulong item in _modsWaitingToBeLoaded)
		{
			ModManager.Instance.LoadSubscribedModById(item);
		}
		if (ModManager.Instance.ModBeingEdited == 0L)
		{
			UIFloatingText uiFloatingText = UI.Get<UIFloatingText>();
			ulong floatingTextProfile = Settings.Get<FloatingText>().ProfileReimportingAssets;
			yield return new WaitForEndOfFrame();
			uiFloatingText.ShowAtCenterOfScreen(floatingTextProfile, TranslationManager.Get("AssetManager_LoadingMods"));
			yield return new WaitForEndOfFrame();
			uiFloatingText.HideAllItemsWithProfile(floatingTextProfile);
		}
		_modsWaitingToBeLoaded.Clear();
		ModsCurrentlyBeingLoaded = false;
	}

	private void OnDestroy()
	{
		SteamClient.Shutdown();
	}

	public void OpenURL(string url)
	{
		Application.OpenURL("steam://openurl/" + url);
	}

	private static async Task<Image?> GetAvatar()
	{
		try
		{
			return await SteamFriends.GetLargeAvatarAsync(SteamClient.SteamId);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static Texture2D Convert(Image image)
	{
		Texture2D texture2D = new Texture2D((int)image.Width, (int)image.Height, TextureFormat.ARGB32, mipChain: false);
		texture2D.filterMode = FilterMode.Trilinear;
		for (int i = 0; i < image.Width; i++)
		{
			for (int j = 0; j < image.Height; j++)
			{
				Steamworks.Data.Color pixel = image.GetPixel(i, j);
				texture2D.SetPixel(i, (int)image.Height - j, new UnityEngine.Color((float)(int)pixel.r / 255f, (float)(int)pixel.g / 255f, (float)(int)pixel.b / 255f, (float)(int)pixel.a / 255f));
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	public string GetAppFolder()
	{
		return SteamApps.AppInstallDir(1118520);
	}

	public Texture2D GetSteamAvatar()
	{
		Task<Image?> avatar = GetAvatar();
		if (avatar.Result.HasValue)
		{
			return Convert(avatar.Result.Value);
		}
		return null;
	}

	public async Task UploadNewWorkshopItem(AssetData assetData)
	{
		if (!(assetData is IWorkshopAsset))
		{
			return;
		}
		IWorkshopAsset assetWorkshopData = assetData as IWorkshopAsset;
		if (!Directory.Exists(TempUploadFolder))
		{
			Directory.CreateDirectory(TempUploadFolder);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(assetData.FilePath);
		string workingUploadingDirectory = TempUploadFolder + directoryInfo.Name;
		string guid = assetData.GUID.ToString();
		string originalFilePath = assetData.FilePath;
		try
		{
			assetWorkshopData.PreUploadFileManipulation(workingUploadingDirectory);
		}
		catch (Exception ex)
		{
			UI.Get<UIPrompt>(0).ShowErrorOk(ex.Message, null, 0uL);
			return;
		}
		assetData.FilePath = workingUploadingDirectory;
		PublishResult result = await Editor.NewCommunityFile.WithTitle("NewModItem").WithPublicVisibility().SubmitAsync(new ProgressClass());
		UISteamUpload uploadUI = UI.Get<UISteamUpload>(0);
		if (result.Success)
		{
			PublishedFileId fileId = result.FileId;
			assetWorkshopData.PublishedFileId = fileId.Value;
			assetWorkshopData.IsFromWorkshop = true;
			assetWorkshopData.CreatorId = SteamClient.Name.ToString();
			AssetManager.Instance.WriteMetaFile(assetData);
			string previewFilePath = assetWorkshopData.GetPreviewFilePath();
			uploadUI.Show("UIMods_UploadingWorkshopItem", 0f);
			Editor editor = new Editor(fileId).WithTitle(assetWorkshopData.WorkshopTitle).WithDescription(assetWorkshopData.WorkshopDescription).WithTag(assetWorkshopData.WorkshopTag)
				.WithContent(TempUploadFolder)
				.WithMetaData(guid);
			if (assetWorkshopData.WorkshopUserTags != null)
			{
				string[] workshopUserTags = assetWorkshopData.WorkshopUserTags;
				foreach (string tagName in workshopUserTags)
				{
					editor.WithTag(GetWorkshopTagEnglishNameFromDisplayName(tagName));
				}
			}
			if (previewFilePath != "" && File.Exists(previewFilePath))
			{
				editor.WithPreviewFile(previewFilePath);
			}
			PublishResult result2 = await editor.SubmitAsync(new ProgressClass());
			if (result2.Success)
			{
				assetData.WorkshopVisibility = 1;
				UI.Get<UIPrompt>(0).ShowYesNo("UIMods_UploadSuccess", "UIMods_PostUploadSuccessPrompt", delegate
				{
					Task<Item?> newWorkshopItem = GetItemById(result2.FileId);
					newWorkshopItem.GetAwaiter().OnCompleted(delegate
					{
						if (newWorkshopItem.Result.HasValue)
						{
							OpenURL(newWorkshopItem.Result.Value.Url);
						}
					});
				}, defaultIsYes: true, null, 0uL, 0uL);
				UIMods.Dirty = true;
			}
			else
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(result2.Result.ToString(), null, 0uL);
			}
			try
			{
				assetData.FilePath = originalFilePath;
				assetWorkshopData.PostUploadFileManipulation(workingUploadingDirectory);
			}
			catch (Exception ex2)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex2.Message, null, 0uL);
			}
			assetWorkshopData.IsFromWorkshop = false;
			assetWorkshopData.LastUploadTime = DateTime.UtcNow.Ticks;
			AssetManager.Instance.WriteMetaFile(assetData);
		}
		else
		{
			try
			{
				assetData.FilePath = originalFilePath;
				assetWorkshopData.PostUploadFileManipulation(workingUploadingDirectory);
			}
			catch (Exception ex3)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex3.Message, null, 0uL);
			}
			HandleUnsuccesfulPublishResult(result);
		}
		uploadUI.Hide();
	}

	public async Task UpdateWorkshopItem(AssetData assetData, string changeNotes, ModWorkshopStatus currentWorkshopStatus = ModWorkshopStatus.WorkshopLocal)
	{
		if (!(assetData is IWorkshopAsset))
		{
			return;
		}
		IWorkshopAsset assetWorkshopData = assetData as IWorkshopAsset;
		switch (currentWorkshopStatus)
		{
		case ModWorkshopStatus.WorkshopSubscribedAndOwner:
		{
			if (!Directory.Exists(TempUploadFolder))
			{
				Directory.CreateDirectory(TempUploadFolder);
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(assetData.FilePath);
			string workingUploadingDirectory = TempUploadFolder + directoryInfo2.Name;
			string originalFilePath = assetData.FilePath;
			long previousLastUploadTime = assetWorkshopData.LastUploadTime;
			assetWorkshopData.LastUploadTime = DateTime.UtcNow.Ticks;
			assetWorkshopData.CreatorId = SteamClient.Name.ToString();
			AssetManager.Instance.WriteMetaFile(assetData);
			try
			{
				assetWorkshopData.PreUploadFileManipulation(workingUploadingDirectory);
			}
			catch (Exception ex3)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex3.Message, null, 0uL);
				break;
			}
			string previewFilePath2 = assetWorkshopData.GetPreviewFilePath();
			UISteamUpload uploadUI = UI.Get<UISteamUpload>(0);
			uploadUI.Show("UIMods_UpdatingWorkshopItem", 0f);
			Editor editor2 = new Editor(assetWorkshopData.PublishedFileId).WithContent(TempUploadFolder).WithTitle(assetWorkshopData.WorkshopTitle).WithDescription(assetWorkshopData.WorkshopDescription)
				.WithTag(assetWorkshopData.WorkshopTag);
			if (assetWorkshopData.WorkshopUserTags != null)
			{
				string[] workshopUserTags = assetWorkshopData.WorkshopUserTags;
				foreach (string tagName2 in workshopUserTags)
				{
					editor2.WithTag(GetWorkshopTagEnglishNameFromDisplayName(tagName2));
				}
			}
			if (previewFilePath2 != "" && File.Exists(previewFilePath2))
			{
				editor2.WithPreviewFile(previewFilePath2);
			}
			if (changeNotes != "")
			{
				editor2.WithChangeLog(changeNotes);
			}
			switch ((VisibilityStatus)assetData.TargetVisibility)
			{
			case VisibilityStatus.FriendsOnly:
				editor2.WithFriendsOnlyVisibility();
				break;
			case VisibilityStatus.Private:
				editor2.WithPrivateVisibility();
				break;
			default:
				editor2.WithPublicVisibility();
				break;
			}
			PublishResult publishResult2 = await editor2.SubmitAsync(new ProgressClass());
			if (publishResult2.Success)
			{
				UI.Get<UIPrompt>(0).ShowOk("", "UIMods_UpdateSuccess", null, 0uL);
				assetData.WorkshopVisibility = assetData.TargetVisibility;
				UIMods.Dirty = true;
			}
			else
			{
				assetWorkshopData.LastUploadTime = previousLastUploadTime;
				UI.Get<UIPrompt>(0).ShowErrorOk(publishResult2.Result.ToString(), null, 0uL);
			}
			try
			{
				assetData.FilePath = originalFilePath;
				assetWorkshopData.PostUploadFileManipulation(workingUploadingDirectory);
			}
			catch (Exception ex4)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex4.Message, null, 0uL);
			}
			AssetManager.Instance.WriteMetaFile(assetData);
			uploadUI.Hide();
			break;
		}
		case ModWorkshopStatus.WorkshopLocal:
		{
			if (!Directory.Exists(TempUploadFolder))
			{
				Directory.CreateDirectory(TempUploadFolder);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(assetData.FilePath);
			string originalFilePath = TempUploadFolder + directoryInfo.Name;
			string workingUploadingDirectory = assetData.FilePath;
			try
			{
				assetWorkshopData.PreUploadFileManipulation(originalFilePath);
			}
			catch (Exception ex)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex.Message, null, 0uL);
				break;
			}
			assetData.FilePath = originalFilePath;
			long previousLastUploadTime = assetWorkshopData.LastUploadTime;
			assetWorkshopData.LastUploadTime = DateTime.UtcNow.Ticks;
			assetWorkshopData.IsFromWorkshop = true;
			assetWorkshopData.CreatorId = SteamClient.Name.ToString();
			AssetManager.Instance.WriteMetaFile(assetData);
			string previewFilePath = assetWorkshopData.GetPreviewFilePath();
			UISteamUpload uploadUI = UI.Get<UISteamUpload>(0);
			uploadUI.Show("UIMods_UpdatingWorkshopItem", 0f);
			Editor editor = new Editor(assetWorkshopData.PublishedFileId).WithContent(TempUploadFolder).WithTitle(assetWorkshopData.WorkshopTitle).WithDescription(assetWorkshopData.WorkshopDescription)
				.WithTag(assetWorkshopData.WorkshopTag);
			if (assetWorkshopData.WorkshopUserTags != null)
			{
				string[] workshopUserTags = assetWorkshopData.WorkshopUserTags;
				foreach (string tagName in workshopUserTags)
				{
					editor.WithTag(GetWorkshopTagEnglishNameFromDisplayName(tagName));
				}
			}
			if (previewFilePath != "" && File.Exists(previewFilePath))
			{
				editor.WithPreviewFile(previewFilePath);
			}
			if (changeNotes != "")
			{
				editor.WithChangeLog(changeNotes);
			}
			switch ((VisibilityStatus)assetData.TargetVisibility)
			{
			case VisibilityStatus.FriendsOnly:
				editor.WithFriendsOnlyVisibility();
				break;
			case VisibilityStatus.Private:
				editor.WithPrivateVisibility();
				break;
			default:
				editor.WithPublicVisibility();
				break;
			}
			PublishResult publishResult = await editor.SubmitAsync(new ProgressClass());
			if (publishResult.Success)
			{
				UI.Get<UIPrompt>(0).ShowOk("", "UIMods_UpdateSuccess", null, 0uL);
				assetData.WorkshopVisibility = assetData.TargetVisibility;
				UIMods.Dirty = true;
			}
			else
			{
				assetWorkshopData.LastUploadTime = previousLastUploadTime;
				UI.Get<UIPrompt>(0).ShowErrorOk(publishResult.Result.ToString(), null, 0uL);
			}
			try
			{
				assetData.FilePath = workingUploadingDirectory;
				assetWorkshopData.PostUploadFileManipulation(originalFilePath);
			}
			catch (Exception ex2)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(ex2.Message, null, 0uL);
			}
			assetWorkshopData.IsFromWorkshop = false;
			AssetManager.Instance.WriteMetaFile(assetData);
			uploadUI.Hide();
			break;
		}
		}
	}

	public void QueryLotVisibility(AssetLot lot)
	{
		Task<Item?> task = GetItemById(lot.PublishedFileId);
		task.GetAwaiter().OnCompleted(delegate
		{
			if (task.Result.HasValue)
			{
				Item value = task.Result.Value;
				if (value.IsPublic)
				{
					lot.WorkshopVisibility = 1;
				}
				else if (value.IsFriendsOnly)
				{
					lot.WorkshopVisibility = 2;
				}
				else if (value.IsPrivate)
				{
					lot.WorkshopVisibility = 3;
				}
			}
		});
	}

	public void QueryHouseholdVisibility(AssetHousehold household)
	{
		Task<Item?> task = GetItemById(household.PublishedFileId);
		task.GetAwaiter().OnCompleted(delegate
		{
			if (task.Result.HasValue)
			{
				Item value = task.Result.Value;
				if (value.IsPublic)
				{
					household.WorkshopVisibility = 1;
				}
				else if (value.IsFriendsOnly)
				{
					household.WorkshopVisibility = 2;
				}
				else if (value.IsPrivate)
				{
					household.WorkshopVisibility = 3;
				}
			}
		});
	}

	public async Task<ResultPage?> GetFirstPage()
	{
		return await Query.Items.GetPageAsync(1);
	}

	public bool IsPublishedByPlayer(PublishedFileId publishedFileId)
	{
		return _playerWorkshopMods.Contains(publishedFileId);
	}

	public async void Unsub(PublishedFileId publishedFileId, string modName)
	{
		Item? item = await Item.GetAsync(publishedFileId);
		if (item.HasValue && !(await item.Value.Unsubscribe()))
		{
			UI.Get<UIPrompt>(0).ShowErrorOk(TranslationManager.Get("UIPrompt_FailedToUnsubscribe", modName), null, 0uL);
		}
	}

	public async Task<Item?> GetItemById(PublishedFileId publishedFileId)
	{
		return await Item.GetAsync(publishedFileId);
	}

	private void LoadPageOfMods(int pageID, List<ulong> toDelete)
	{
		Task<ResultPage?> subscribedItemsResults = GetSubscribed(pageID);
		subscribedItemsResults.GetAwaiter().OnCompleted(async delegate
		{
			if (!subscribedItemsResults.Result.HasValue)
			{
				FinishLoadingMods(toDelete);
			}
			else
			{
				int num = 0;
				foreach (Item entry in subscribedItemsResults.Result.Value.Entries)
				{
					num++;
					toDelete.Remove(entry.Id.Value);
					if (!ModManager.Instance.SubscribedModLoadedLocally(entry.Id.Value))
					{
						if ((entry.IsInstalled && entry.NeedsUpdate) || !entry.IsInstalled || !Directory.Exists(entry.Directory))
						{
							DownloadAndLoad(entry.Id);
						}
						else
						{
							_modsWaitingToBeLoaded.Add(entry.Id);
						}
					}
				}
				if (num > 0)
				{
					pageID++;
					LoadPageOfMods(pageID, toDelete);
				}
				else
				{
					FinishLoadingMods(toDelete);
				}
			}
		});
	}

	public void FinishLoadingMods(List<ulong> toDelete)
	{
		foreach (ulong item in toDelete)
		{
			Directory.Delete(ModManager.Instance.SteamContentPath + item, recursive: true);
		}
		ModsCurrentlyBeingLoaded = false;
	}

	public void LoadWorkshopMods()
	{
		List<ulong> list = new List<ulong>();
		string[] directories = Directory.GetDirectories(ModManager.Instance.SteamContentPath);
		if (directories != null)
		{
			string[] array = directories;
			foreach (string path in array)
			{
				list.Add(ulong.Parse(Path.GetFileName(path)));
			}
			LoadPageOfMods(1, list);
		}
	}

	private async Task<ResultPage?> GetSubscribed(int pageID)
	{
		Query items = Query.Items;
		items.WhereUserSubscribed();
		return await items.GetPageAsync(pageID);
	}

	private async void DownloadAndLoad(PublishedFileId id)
	{
		if (!ModManager.Instance.SubscribedModLoadedLocally(id) && await SteamUGC.DownloadAsync(id))
		{
			_modsWaitingToBeLoaded.Add(id);
			UIMods.Dirty = true;
			UIModHouseholds orNull = UI.GetOrNull<UIModHouseholds>(0);
			if (orNull != null)
			{
				orNull.UIPremadeHouseholdSelection.RefreshList();
			}
			UIModHouses orNull2 = UI.GetOrNull<UIModHouses>(0);
			if (orNull2 != null)
			{
				orNull2.UIPremadeLotSelection.RefreshList();
			}
			UIPremadeHouseholdSelection orNull3 = UI.GetOrNull<UIPremadeHouseholdSelection>(0);
			if (orNull3 != null)
			{
				orNull3.RefreshList();
			}
			UIPremadeLotSelection orNull4 = UI.GetOrNull<UIPremadeLotSelection>(0);
			if (orNull4 != null)
			{
				orNull4.RefreshList();
			}
		}
	}

	public async Task<ResultPage?> GetPublishedItems(int page = 1)
	{
		Query items = Query.Items;
		items.WhereUserPublished();
		return await items.GetPageAsync(1);
	}

	public bool Achievement(string id)
	{
		return new Achievement(id).Trigger();
	}

	public bool AddStat(string id, int quantity)
	{
		bool result = SteamUserStats.AddStat(id, quantity);
		SteamUserStats.StoreStats();
		return result;
	}

	public int GetStatInt(string id)
	{
		return SteamUserStats.GetStatInt(id);
	}

	public string GetWorkshopTagEnglishNameFromDisplayName(string tagName)
	{
		SteamWorkshopTag[] allSteamWorkshopTags = AllSteamWorkshopTags;
		foreach (SteamWorkshopTag steamWorkshopTag in allSteamWorkshopTags)
		{
			if (steamWorkshopTag.DisplayName == tagName)
			{
				return steamWorkshopTag.EnglishName;
			}
		}
		return "";
	}

	public static ModWorkshopStatus GetAssetWorkshopStatus(IWorkshopAsset asset)
	{
		if (!asset.IsFromWorkshop && asset.PublishedFileId == 0L)
		{
			return ModWorkshopStatus.Local;
		}
		if (!asset.IsFromWorkshop && asset.PublishedFileId != 0)
		{
			return ModWorkshopStatus.WorkshopLocal;
		}
		if (asset.IsFromWorkshop && Instance.IsPublishedByPlayer(asset.PublishedFileId))
		{
			return ModWorkshopStatus.WorkshopSubscribedAndOwner;
		}
		if (asset.IsFromWorkshop)
		{
			return ModWorkshopStatus.WorkshopSubscribed;
		}
		return ModWorkshopStatus.Undefined;
	}

	private void HandleUnsuccesfulPublishResult(PublishResult result)
	{
		if (!result.Success)
		{
			if (result.NeedsWorkshopAgreement)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_UserWarning_UserWorkshopAgreement", null, 0uL);
				SteamUGC.ShowWorkshopEula();
			}
			else
			{
				UI.Get<UIPrompt>(0).ShowErrorOk(result.Result.ToString(), null, 0uL);
			}
		}
	}
}
