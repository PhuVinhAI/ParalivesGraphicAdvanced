using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Setting;
using Steamworks;
using Steamworks.Ugc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIModsItem : UIListItemBase
{
	public TextMeshProUGUI LabelModName;

	public TranslatedText LabelModType;

	public TooltipOpenerSimple TooltipExtraInfo;

	[Header("Mod management")]
	public ParaToggle ToggleIsModEnabled;

	public TooltipOpenerSimple TooltipToggleIsModEnabled;

	public ParaToggle ToggleIsModBeingEdited;

	public TranslatedText LabelIsModBeingEdited;

	public GameObject ButtonSetPreviewImage;

	public GameObject ButtonDeleteMod;

	public GameObject ButtonRenameMod;

	public GameObject PanelModDisabledWhenEditingOtherMod;

	public GameObject ButtonViewOnWorkshop;

	public GameObject ButtonEditTags;

	[Header("Mod cover image")]
	public Image PreviewImage;

	public TooltipOpenerWithImage PreviewImageTooltip;

	[Header("Mod owner status icon")]
	public GameObject LocalModIcon;

	public GameObject SubscribedModIcon;

	public GameObject SubscribedOwnedModIcon;

	[Header("Workshop Components")]
	public GameObject UploadUpdateButtonObject;

	public ButtonWorkshopUploadUpdate UploadUpdateButton;

	public GameObject ModCreatorLabel;

	public TranslatedText TranslatedTextModCreatorLabel;

	[Header("Workshop Visibility")]
	public GameObject ButtonWorkshopVisibility;

	public RectTransform ButtonWorkshopVisibilityRect;

	public Image ButtonWorkshopImage;

	public Sprite WorkshopSpriteVisible;

	public Sprite WorkshopSpriteInvisible;

	private string _workingChangelog;

	private UIMods _uiMods;

	private ulong _modGUID;

	private ulong _lastModGUID = ulong.MaxValue;

	private bool _shouldShowNextStepUpload;

	private bool _hasSeenEditTagOnce;

	public AssetMod AssetMod => (AssetMod)AssetManager.Instance.GetAsset(_modGUID);

	public void Init(UIMods uiMods, ulong modGUID)
	{
		_uiMods = uiMods;
		if (_modGUID == modGUID)
		{
			if (AssetMod.WorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopLocal || AssetMod.WorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner)
			{
				RefreshWorkshopUpdateStatus();
			}
			return;
		}
		_modGUID = modGUID;
		LocalModIcon.SetActive(value: false);
		SubscribedOwnedModIcon.SetActive(value: false);
		SubscribedModIcon.SetActive(value: false);
		ButtonRenameMod.SetActive(value: false);
		ButtonSetPreviewImage.SetActive(value: false);
		ButtonEditTags.SetActive(value: false);
		ToggleIsModBeingEdited.gameObject.SetActive(value: false);
		UploadUpdateButtonObject.SetActive(value: false);
		ButtonWorkshopVisibility.SetActive(value: false);
		ModCreatorLabel.SetActive(value: false);
		if (!AssetMod.IsMainMod)
		{
			if (AssetMod.PublishedFileId == 0L && !AssetMod.IsFromWorkshop)
			{
				LocalModIcon.SetActive(value: true);
				ButtonRenameMod.SetActive(value: true);
				ButtonSetPreviewImage.SetActive(value: true);
				ButtonEditTags.SetActive(value: true);
			}
			else if (AssetMod.PublishedFileId != 0 && !AssetMod.IsFromWorkshop)
			{
				SubscribedOwnedModIcon.SetActive(value: true);
				ButtonRenameMod.SetActive(value: true);
				ButtonSetPreviewImage.SetActive(value: true);
				ButtonEditTags.SetActive(value: true);
			}
			else if (AssetMod.IsFromWorkshop)
			{
				SubscribedModIcon.SetActive(value: true);
			}
		}
		if (AssetMod.WorkshopStatus != SteamworksService.ModWorkshopStatus.MainMod)
		{
			AssetMod.RefreshIfWorkshopFilesAreUpToDate();
		}
		if (SteamClient.IsValid && SteamClient.IsLoggedOn)
		{
			switch (AssetMod.WorkshopStatus)
			{
			case SteamworksService.ModWorkshopStatus.Local:
				UploadUpdateButtonObject.SetActive(value: true);
				UploadUpdateButton.SetStatus(isUpload: true, isUpdate: false, isUpToDate: false);
				break;
			case SteamworksService.ModWorkshopStatus.WorkshopLocal:
			case SteamworksService.ModWorkshopStatus.WorkshopSubscribed:
			{
				Task<Item?> item = SteamworksService.Instance.GetItemById(AssetMod.PublishedFileId);
				item.GetAwaiter().OnCompleted(delegate
				{
					if (item.Result.HasValue)
					{
						Item value = item.Result.Value;
						if ((ulong)SteamClient.SteamId == (ulong)value.Owner.Id)
						{
							if (AssetMod.WorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopSubscribed)
							{
								SubscribedModIcon.SetActive(value: false);
								SubscribedOwnedModIcon.SetActive(value: true);
								ButtonRenameMod.SetActive(value: true);
								ButtonSetPreviewImage.SetActive(value: true);
								ButtonEditTags.SetActive(value: true);
							}
							ButtonWorkshopVisibility.SetActive(value: true);
							if (value.IsPublic)
							{
								AssetMod.WorkshopVisibility = 1;
							}
							else if (value.IsFriendsOnly)
							{
								AssetMod.WorkshopVisibility = 2;
							}
							else if (value.IsPrivate)
							{
								AssetMod.WorkshopVisibility = 3;
							}
							if (!AssetMod.VisibilityStatusIsInitialized)
							{
								AssetMod.TargetVisibility = AssetMod.WorkshopVisibility;
							}
							RefreshWorkshopVisibility();
							RefreshWorkshopUpdateStatus();
							RefreshModName();
						}
						else
						{
							ModCreatorLabel.SetActive(value: true);
							TranslatedTextModCreatorLabel.SetParameters(AssetMod.CreatorId);
						}
					}
				});
				break;
			}
			}
		}
		ButtonViewOnWorkshop.SetActive(AssetMod.PublishedFileId != 0);
		ToggleIsModBeingEdited.gameObject.SetActive(ModManager.Instance.ModBeingEdited == _modGUID);
		PanelModDisabledWhenEditingOtherMod.SetActive(ModManager.Instance.ModBeingEdited != 0L && ModManager.Instance.ModBeingEdited != _modGUID);
		PreviewImage.sprite = AssetMod.GetPreviewFileSprite();
		PreviewImageTooltip.TooltipSprite = PreviewImage.sprite;
		ToggleIsModEnabled.gameObject.SetActive(!AssetMod.IsMainMod);
		ToggleIsModEnabled.IsOn = AssetMod.Enabled;
		ButtonDeleteMod.SetActive(!AssetMod.IsMainMod);
		RefreshModName();
	}

	private void Update()
	{
		TooltipToggleIsModEnabled.TranslationKeyOfTextToShow = (AssetMod.Enabled ? "UIMods_TooltipToggleModEnabled" : "UIMods_TooltipToggleModDisabled");
		ToggleIsModEnabled.IsOn = AssetMod.Enabled;
		TooltipToggleIsModEnabled.RefreshTooltip();
		if (_lastModGUID != ModManager.Instance.ModBeingEdited)
		{
			_lastModGUID = ModManager.Instance.ModBeingEdited;
			LabelIsModBeingEdited.Key = ((ModManager.Instance.ModBeingEdited == _modGUID) ? "UIMods_ModIsBeingEdited" : "UIMods_EditMod");
			ToggleIsModBeingEdited.IsOn = ModManager.Instance.ModBeingEdited == _modGUID;
			PanelModDisabledWhenEditingOtherMod.SetActive(ModManager.Instance.ModBeingEdited != 0L && ModManager.Instance.ModBeingEdited != _modGUID);
			_hasSeenEditTagOnce = false;
		}
	}

	protected override void OnHoverGained()
	{
		HoveredAudio.PlayAudioContainer();
		if (AssetMod.WorkshopStatus != SteamworksService.ModWorkshopStatus.WorkshopSubscribed)
		{
			ToggleIsModBeingEdited.gameObject.SetActive(base.IsMouseHovered || ModManager.Instance.ModBeingEdited == _modGUID);
		}
	}

	protected override void OnHoverLost()
	{
		if (AssetMod.WorkshopStatus != SteamworksService.ModWorkshopStatus.WorkshopSubscribed)
		{
			ToggleIsModBeingEdited.gameObject.SetActive(base.IsMouseHovered || ModManager.Instance.ModBeingEdited == _modGUID);
		}
	}

	private void RefreshModName()
	{
		UI.Get<UIMods>(0).RefreshUI();
		LabelModName.text = AssetMod.ModName;
		switch (AssetMod.WorkshopStatus)
		{
		case SteamworksService.ModWorkshopStatus.Undefined:
		case SteamworksService.ModWorkshopStatus.Local:
		case SteamworksService.ModWorkshopStatus.MainMod:
			LabelModType.Key = "UIMods_ModTypeLocal";
			break;
		case SteamworksService.ModWorkshopStatus.WorkshopLocal:
			LabelModType.Key = "UIMods_ModTypeLocalWorkshopUploaded";
			break;
		case SteamworksService.ModWorkshopStatus.WorkshopSubscribed:
			LabelModType.Key = "UIMods_ModTypeSubscribed";
			break;
		case SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner:
			LabelModType.Key = "UIMods_ModTypeSubscribedAndOwner";
			break;
		}
		AssetMod.RefreshIfWorkshopFilesAreUpToDate();
		TooltipExtraInfo.TextToShow = TranslationManager.Get("ElapsedTime_LastUpdate", FormatService.GetElapsedTimeFromMinutes((float)DateTime.UtcNow.Subtract(new DateTime(AssetMod.LatestFileWriteTime)).TotalMinutes));
	}

	private void RefreshWorkshopUpdateStatus()
	{
		UploadUpdateButtonObject.SetActive(value: true);
		bool flag = AssetMod.RefreshIfWorkshopFilesAreUpToDate();
		bool isUpload = false;
		if (!AssetMod.VisibilityStatusIsInitialized)
		{
			isUpload = true;
			flag = true;
		}
		else if (flag)
		{
			flag = AssetMod.SameTargetAndWorkshopVisibility;
		}
		UploadUpdateButton.SetStatus(isUpload, !flag, flag);
	}

	private void RefreshWorkshopVisibility()
	{
		switch ((SteamworksService.VisibilityStatus)AssetMod.TargetVisibility)
		{
		case SteamworksService.VisibilityStatus.Public:
			ButtonWorkshopImage.sprite = WorkshopSpriteVisible;
			break;
		case SteamworksService.VisibilityStatus.FriendsOnly:
		case SteamworksService.VisibilityStatus.Private:
			ButtonWorkshopImage.sprite = WorkshopSpriteInvisible;
			break;
		}
		RefreshWorkshopUpdateStatus();
	}

	public void OnToggleIsModEnabled()
	{
		if (!AssetMod.IsMainMod)
		{
			ModManager.Instance.SetIsModEnabled(_modGUID, !AssetMod.Enabled);
		}
	}

	public void OnDeleteButtonClicked()
	{
		UIPrompt uIPrompt = UI.Get<UIPrompt>();
		if (AssetMod.WorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopSubscribed || AssetMod.WorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner)
		{
			uIPrompt.ShowYesNo("UIPrompt_DeleteAndSub", "UIMods_DeleteAndUnsubConfirmation", OnDeleteAndUnsubConfirmCallback, defaultIsYes: true, null, 0uL, 0uL);
		}
		else
		{
			uIPrompt.ShowYesNo("General_Delete", "UIMods_DeleteConfirmation", OnDeleteConfirmCallback, defaultIsYes: true, null, 0uL, 0uL);
		}
	}

	private void OnDeleteAndUnsubConfirmCallback()
	{
		SteamworksService.Instance.Unsub(AssetMod.PublishedFileId, AssetMod.ModName);
		ModManager.Instance.DeleteMod(_modGUID);
		_modGUID = 0uL;
		_uiMods.ItemList.DeactivateAndPoolItem(this);
		_uiMods.RefreshUI();
	}

	private void OnDeleteConfirmCallback()
	{
		ModManager.Instance.DeleteMod(_modGUID);
		_modGUID = 0uL;
		_uiMods.ItemList.DeactivateAndPoolItem(this);
		_uiMods.RefreshUI();
	}

	public void OnSetPreviewImageButtonClicked()
	{
		List<string> extensions = new List<string> { ".png", ".jpg" };
		UI.Get<UIFileSelection>(_uiMods.PlayerOwnerIndex).Show(OnPreviewImageFileSelected, "UIMods_ChoosePreviewImageFile", UIFileSelection.SelectionType.File, "", extensions);
	}

	private void OnPreviewImageFileSelected(string filePath)
	{
		if (AssetMod.SetNewPreviewFile(filePath))
		{
			PreviewImage.sprite = AssetMod.GetPreviewFileSprite();
			PreviewImageTooltip.TooltipSprite = PreviewImage.sprite;
			AssetManager.Instance.WriteMetaFile(AssetMod);
			RefreshWorkshopUpdateStatus();
		}
	}

	public void OnEditButtonClicked()
	{
		UI.Get<UIForm>(_uiMods.PlayerOwnerIndex).Show("UIForm_EditInfo", new UIFormItemData
		{
			LabelKey = "UIForm_NameLabel",
			InputFieldText = AssetMod.ModName,
			CharacterLimit = 64,
			SetAction = OnEditModNameCallback
		}, new UIFormItemData
		{
			LabelKey = "UIForm_DescriptionLabel",
			InputFieldText = AssetMod.WorkshopDescription,
			SetAction = OnEditModNameCallback,
			Multiline = true
		});
	}

	private void OnEditModNameCallback(int field, string value)
	{
		AssetMod assetMod = AssetMod;
		if (field == 0)
		{
			ModManager.Instance.RenameModFile(assetMod, value);
		}
		if (field == 1)
		{
			assetMod.WorkshopDescription = value;
			assetMod.LatestFileWriteTime = DateTime.UtcNow.Ticks;
			AssetManager.Instance.WriteMetaFile(assetMod);
			RefreshModName();
			RefreshWorkshopUpdateStatus();
		}
	}

	public void OnChangeCurrentMod()
	{
		if (ModManager.Instance.ModBeingEdited == _modGUID)
		{
			ModManager.Instance.SetEditedMod(0uL);
			return;
		}
		ModManager.Instance.SetIsModEnabled(_modGUID, isEnabled: true);
		ModManager.Instance.SetEditedMod(_modGUID);
		ToggleIsModEnabled.IsOn = true;
	}

	public void OpenModInExplorer()
	{
		Application.OpenURL(AssetMod.FilePath);
	}

	public void OnUploadButtonClick()
	{
		_hasSeenEditTagOnce = false;
		UI.Get<UIPrompt>(0).ShowYesNo("UIMods_UploadOnWorkshopTitle", "UIMods_UploadOnWorkshopMessage", NextUploadStep, defaultIsYes: true, null, 0uL, 0uL);
	}

	private void NextUploadStep()
	{
		bool flag = AssetMod.WorkshopDescription != null && AssetMod.WorkshopDescription.Length >= 10;
		if ((AssetMod.WorkshopUserTags == null || AssetMod.WorkshopUserTags.Length == 0) && !_hasSeenEditTagOnce)
		{
			_shouldShowNextStepUpload = true;
			OnEditTags();
		}
		else if (!flag)
		{
			_shouldShowNextStepUpload = true;
			UI.Get<UIForm>(0).Show("UIMods_AddADescriptionTitle", new UIFormItemData
			{
				LabelKey = "UIMods_AddADescriptionLabel",
				Multiline = true,
				SetAction = SetDescription,
				InputFieldText = AssetMod.WorkshopDescription
			});
		}
		else
		{
			UploadWorkshopItem();
		}
	}

	private void SetDescription(int field, string description)
	{
		if (description.Length < 10)
		{
			UI.Get<UIPrompt>(0).ShowOk("UIMods_WorkshopDescriptionTooShortTitle", "UIMods_WorkshopDescriptionTooShortMessage", delegate
			{
				ReopenDescriptionForm(description);
			}, 0uL);
			return;
		}
		AssetMod.WorkshopDescription = description;
		if (_shouldShowNextStepUpload)
		{
			_shouldShowNextStepUpload = false;
			NextUploadStep();
		}
	}

	private void ReopenDescriptionForm(string lastText)
	{
		UI.Get<UIForm>(0).Show("UIMods_AddADescriptionTitle", new UIFormItemData
		{
			LabelKey = "UIMods_AddADescriptionLabel",
			Multiline = true,
			SetAction = SetDescription,
			InputFieldText = lastText
		});
	}

	public void OnUpdateButtonClick()
	{
		if (AssetMod.RefreshIfWorkshopFilesAreUpToDate() && !AssetMod.SameTargetAndWorkshopVisibility)
		{
			_workingChangelog = "";
			UpdateWorkshopItem();
		}
		else
		{
			AddChangelog();
		}
	}

	public void OnEditTags()
	{
		UIModsTagsSelection uIModsTagsSelection = UI.Get<UIModsTagsSelection>(0);
		uIModsTagsSelection.Init(AssetMod, OnEditTagsCallback);
		uIModsTagsSelection.Show();
	}

	public void OnEditTagsCallback()
	{
		AssetMod.LatestFileWriteTime = DateTime.UtcNow.Ticks;
		AssetManager.Instance.WriteMetaFile(AssetMod);
		RefreshWorkshopUpdateStatus();
		if (_shouldShowNextStepUpload)
		{
			_hasSeenEditTagOnce = true;
			_shouldShowNextStepUpload = false;
			NextUploadStep();
		}
	}

	private async void UploadWorkshopItem()
	{
		if (SteamClient.IsLoggedOn)
		{
			await SteamworksService.Instance.UploadNewWorkshopItem(AssetMod);
			ButtonWorkshopVisibility.SetActive(value: true);
			AssetMod.WorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopLocal;
			RefreshWorkshopUI();
		}
		else
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_NotLoggedInError", null, 0uL);
		}
	}

	private async void UpdateWorkshopItem()
	{
		if (SteamClient.IsLoggedOn)
		{
			await SteamworksService.Instance.UpdateWorkshopItem(AssetMod, _workingChangelog, AssetMod.WorkshopStatus);
			RefreshWorkshopUI();
		}
		else
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_NotLoggedInError", null, 0uL);
		}
	}

	public void OnVisibilityChangeToggle()
	{
		UIContextMenuItemData[] array = new UIContextMenuItemData[3];
		for (int i = 1; i <= 3; i++)
		{
			int target = i;
			SteamworksService.VisibilityStatus visibilityStatus = (SteamworksService.VisibilityStatus)i;
			array[i - 1] = new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIMods_" + visibilityStatus.ToString() + "Visibility"),
				IsOn = (AssetMod.TargetVisibility == target),
				ClickAction = delegate
				{
					if (AssetMod.TargetVisibility != target)
					{
						AssetMod.TargetVisibility = target;
						RefreshWorkshopVisibility();
					}
				}
			};
		}
		UI.Get<UIContextMenuWidget>(0).Show(ButtonWorkshopVisibilityRect, array);
	}

	private void AddChangelog()
	{
		UI.Get<UIForm>(0).Show("UIMods_AddChangeNotesTitle", new UIFormItemData
		{
			LabelKey = "UIMods_AddChangeNotesLabel",
			Multiline = true,
			SetAction = ChangelogCallback
		});
	}

	private void ChangelogCallback(int field, string changelog)
	{
		if (changelog == null || changelog.Length == 0)
		{
			AddChangelog();
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIMods_ChangeNotesRequired"));
		}
		else
		{
			_workingChangelog = changelog;
			UpdateWorkshopItem();
		}
	}

	private void RefreshWorkshopUI()
	{
		if (AssetMod.PublishedFileId != 0L)
		{
			UploadUpdateButtonObject.SetActive(value: false);
			RefreshModName();
			RefreshWorkshopVisibility();
		}
	}

	public void OpenWorkshopPage()
	{
		SteamworksService.Instance.OpenURL("https://steamcommunity.com/sharedfiles/filedetails/?id=" + AssetMod.PublishedFileId);
	}
}
