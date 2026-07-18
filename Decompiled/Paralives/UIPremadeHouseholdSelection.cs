using System;
using System.Collections.Generic;
using Setting;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class UIPremadeHouseholdSelection : UIWindow
{
	[Header("Mode")]
	public bool IsModEditor;

	[Header("References")]
	public UIList PremadeHouseholdList;

	public GameObject SelectButton;

	public GameObject OfficialLabel;

	public GameObject LocalHouseLabel;

	public GameObject CloseButton;

	public ScrollRect ScrollRect;

	public GameObject HeaderPanel;

	[Header("Workshop Elements")]
	public RectTransform BottomBarRect;

	public GameObject UploadUpdateObject;

	public ButtonWorkshopUploadUpdate UploadUpdateButton;

	public GameObject CreatorLabel;

	public TranslatedText CreatorLabelTranslatedText;

	public GameObject ButtonSetPreviewImage;

	public GameObject ButtonDeleteHousehold;

	public GameObject ButtonRenameHousehold;

	public GameObject ButtonViewOnWorkshop;

	public GameObject ButtonEditTags;

	[Header("Workshop Visibility")]
	public GameObject ButtonWorkshopVisibility;

	public RectTransform ButtonWorkshopVisibilityRect;

	public Image ButtonWorkshopImage;

	public Sprite WorkshopSpriteVisible;

	public Sprite WorkshopSpriteInvisible;

	[Header("Filters")]
	public ParaToggle OfficialContent;

	public ParaToggle OwnContent;

	public ParaToggle WorkshopContent;

	private AssetHousehold _selectedHousehold;

	private UIPremadeHouseholdSelectionItem _selectedItem;

	private string _search = "";

	private string _workingChangelog = "";

	private bool _showOfficial = true;

	private bool _showOwn = true;

	private bool _showWorkshop = true;

	private bool _shouldShowNextStepUpload;

	private bool _hasSeenEditTagOnce;

	private SteamworksService.ModWorkshopStatus _currentItemWorkshopStatus;

	public void Init()
	{
		Show();
		RefreshList();
		CloseButton.SetActive(!IsModEditor);
		HeaderPanel.SetActive(!IsModEditor);
		ResetFilters();
	}

	public void Init(AssetHousehold openToHousehold)
	{
		_selectedHousehold = openToHousehold;
		Init();
	}

	private void ResetFilters()
	{
		_showOfficial = true;
		_showOwn = true;
		_showWorkshop = true;
		OfficialContent.IsOn = true;
		OwnContent.IsOn = true;
		WorkshopContent.IsOn = true;
	}

	public void ToggleFilters(int filter)
	{
		if (filter == 0)
		{
			_showOfficial = !_showOfficial;
		}
		if (filter == 1)
		{
			_showOwn = !_showOwn;
		}
		if (filter == 2)
		{
			_showWorkshop = !_showWorkshop;
		}
		RefreshList();
	}

	public void SearchBar(string search)
	{
		_search = search.ToLower();
		RefreshList();
	}

	public void RefreshList()
	{
		ResetUIElements();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetHousehold>();
		RectTransform rectTransform = null;
		int index = 0;
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetHousehold assetHousehold = (AssetHousehold)assetsOfType.Item1[i];
			if (assetHousehold == null || !assetHousehold.IsPremade || (_search != "" && !assetHousehold.Data.GetHouseholdName().ToLower().Contains(_search.ToLower())))
			{
				continue;
			}
			var (flag, flag2, flag3) = assetHousehold.GetCreatedByStatus();
			if ((!flag || _showOwn) && (!flag2 || _showOfficial) && (!flag3 || _showWorkshop))
			{
				UIPremadeHouseholdSelectionItem orReplaceItemAtIndex = PremadeHouseholdList.GetOrReplaceItemAtIndex<UIPremadeHouseholdSelectionItem>(index++);
				orReplaceItemAtIndex.Init(assetHousehold, this);
				if (_selectedHousehold != null && _selectedHousehold == assetHousehold && _selectedItem == null)
				{
					orReplaceItemAtIndex.IsOn = true;
					rectTransform = orReplaceItemAtIndex.GetComponent<RectTransform>();
					_selectedItem = orReplaceItemAtIndex;
					UpdateBottomPanelElements();
				}
			}
		}
		if (rectTransform != null)
		{
			Canvas.ForceUpdateCanvases();
			float y = ScrollRect.content.sizeDelta.y;
			float num = y + rectTransform.anchoredPosition.y;
			ScrollRect.verticalNormalizedPosition = num / y;
		}
		PremadeHouseholdList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void OnItemSelected(AssetHousehold household, UIPremadeHouseholdSelectionItem selectedItem)
	{
		_selectedItem = selectedItem;
		_selectedHousehold = household;
		_hasSeenEditTagOnce = false;
		UpdateBottomPanelElements();
	}

	private void ResetUIElements()
	{
		SelectButton.SetActive(value: false);
		OfficialLabel.SetActive(value: false);
		LocalHouseLabel.SetActive(value: false);
		CreatorLabel.SetActive(value: false);
		UploadUpdateObject.SetActive(value: false);
		ButtonDeleteHousehold.SetActive(value: false);
		ButtonRenameHousehold.SetActive(value: false);
		ButtonWorkshopVisibility.SetActive(value: false);
		ButtonSetPreviewImage.SetActive(value: false);
		ButtonViewOnWorkshop.SetActive(value: false);
		ButtonEditTags.SetActive(value: false);
	}

	private void UpdateBottomPanelElements()
	{
		ResetUIElements();
		if (_selectedHousehold == null)
		{
			return;
		}
		if (!IsModEditor && HouseholdManager.Instance.CurrentHousehold.PremadeGUID != _selectedHousehold.GUID)
		{
			SelectButton.SetActive(value: true);
		}
		ButtonViewOnWorkshop.SetActive(_selectedHousehold.PublishedFileId != 0);
		_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.Undefined;
		if (SteamworksService.Instance.LoggedIn && _selectedHousehold.UserCreated)
		{
			if (!_selectedHousehold.IsFromWorkshop && _selectedHousehold.PublishedFileId == 0L)
			{
				ButtonRenameHousehold.SetActive(value: true);
				ButtonSetPreviewImage.SetActive(value: true);
				ButtonEditTags.SetActive(value: true);
				UploadUpdateObject.SetActive(value: true);
				UploadUpdateButton.SetStatus(isUpload: true, isUpdate: false, isUpToDate: false);
				_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.Local;
			}
			else if (!_selectedHousehold.IsFromWorkshop && _selectedHousehold.PublishedFileId != 0)
			{
				_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopLocal;
				UpdatePanelForUserUploadedItem();
			}
			else if (_selectedHousehold.IsFromWorkshop)
			{
				_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopLocal;
				if (SteamworksService.Instance.IsPublishedByPlayer(_selectedHousehold.PublishedFileId))
				{
					_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner;
					UpdatePanelForUserUploadedItem();
				}
				else
				{
					_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopSubscribed;
					CreatorLabel.SetActive(value: true);
					CreatorLabelTranslatedText.SetParameters(_selectedHousehold.CreatorId);
				}
			}
		}
		ButtonDeleteHousehold.SetActive(ModManager.Instance.IsMainModBeingEdited || _currentItemWorkshopStatus != SteamworksService.ModWorkshopStatus.Undefined);
		if (ModManager.Instance.IsMainModBeingEdited && _currentItemWorkshopStatus == SteamworksService.ModWorkshopStatus.Undefined)
		{
			ButtonRenameHousehold.SetActive(value: true);
			ButtonSetPreviewImage.SetActive(value: true);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(BottomBarRect);
	}

	private void UpdatePanelForUserUploadedItem()
	{
		UploadUpdateObject.SetActive(value: true);
		if (!_selectedHousehold.RefreshIfWorkshopFilesAreUpToDate() || !_selectedHousehold.SameTargetAndWorkshopVisibility)
		{
			UploadUpdateButton.SetStatus(isUpload: false, isUpdate: true, isUpToDate: false);
		}
		else
		{
			UploadUpdateButton.SetStatus(isUpload: false, isUpdate: false, isUpToDate: true);
		}
		ButtonSetPreviewImage.SetActive(value: true);
		ButtonRenameHousehold.SetActive(value: true);
		ButtonWorkshopVisibility.SetActive(value: true);
		ButtonEditTags.SetActive(value: true);
		if (_selectedHousehold.VisibilityStatusIsInitialized)
		{
			switch ((SteamworksService.VisibilityStatus)_selectedHousehold.TargetVisibility)
			{
			case SteamworksService.VisibilityStatus.Public:
				ButtonWorkshopImage.sprite = WorkshopSpriteVisible;
				break;
			case SteamworksService.VisibilityStatus.FriendsOnly:
			case SteamworksService.VisibilityStatus.Private:
				ButtonWorkshopImage.sprite = WorkshopSpriteInvisible;
				break;
			}
		}
	}

	public void OnSelectClicked()
	{
		UI.Get<UIPremadeHouseholdInfo>(base.PlayerOwnerIndex).Init(_selectedHousehold, toSave: false);
	}

	private void ConfirmingReplace(List<ulong> characterToCreate)
	{
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowOkCancel("", "UIPrompt_ConfirmReplaceHousehold", delegate
		{
			HouseholdManager.Instance.ReplaceHousehold(base.PlayerOwnerIndex, characterToCreate);
		}, defaultIsOK: true, null, 0uL, 0uL);
	}

	public void OnUploadButtonClick()
	{
		_hasSeenEditTagOnce = false;
		UI.Get<UIPrompt>(0).ShowYesNo("UIMods_UploadOnWorkshopTitle", "UIMods_UploadOnWorkshopMessage", NextUploadStep, defaultIsYes: true, null, 0uL, 0uL);
	}

	private void NextUploadStep()
	{
		bool flag = _selectedHousehold.WorkshopDescription != null && _selectedHousehold.WorkshopDescription.Length >= 10;
		if ((_selectedHousehold.WorkshopUserTags == null || _selectedHousehold.WorkshopUserTags.Length == 0) && !_hasSeenEditTagOnce)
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
				InputFieldText = _selectedHousehold.WorkshopDescription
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
		_selectedHousehold.WorkshopDescription = description;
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
		if (_selectedHousehold.RefreshIfWorkshopFilesAreUpToDate() && !_selectedHousehold.SameTargetAndWorkshopVisibility)
		{
			_workingChangelog = "";
			UpdateWorkshopItem();
		}
		else
		{
			AddChangelog();
		}
	}

	private async void UploadWorkshopItem()
	{
		if (SteamClient.IsLoggedOn)
		{
			await SteamworksService.Instance.UploadNewWorkshopItem(_selectedHousehold);
			UpdateBottomPanelElements();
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
			await SteamworksService.Instance.UpdateWorkshopItem(_selectedHousehold, _workingChangelog, _currentItemWorkshopStatus);
			UpdateBottomPanelElements();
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
				IsOn = (_selectedHousehold.TargetVisibility == target),
				ClickAction = delegate
				{
					if (_selectedHousehold.TargetVisibility != target)
					{
						_selectedHousehold.TargetVisibility = target;
						UpdateBottomPanelElements();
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

	public void DeletePremade()
	{
		if (_currentItemWorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopSubscribed || _currentItemWorkshopStatus == SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner)
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_DeleteAndSub", "UIMods_DeleteAndUnsubConfirmation", OnDeleteAndUnsubConfirmCallback, defaultIsYes: true, null, 0uL, 0uL);
		}
		else
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_Delete", "UIPrompt_DeletePremadeHouseholdWarning", OnDelete, defaultIsYes: true, null, 0uL, 0uL);
		}
	}

	public void OnEditTags()
	{
		UIModsTagsSelection uIModsTagsSelection = UI.Get<UIModsTagsSelection>(0);
		uIModsTagsSelection.Init(_selectedHousehold, OnEditTagsCallback);
		uIModsTagsSelection.Show();
	}

	public void OnEditTagsCallback()
	{
		_selectedHousehold.LatestFileWriteTime = DateTime.UtcNow.Ticks;
		AssetManager.Instance.WriteMetaFile(_selectedHousehold);
		UpdateBottomPanelElements();
		if (_shouldShowNextStepUpload)
		{
			_hasSeenEditTagOnce = true;
			_shouldShowNextStepUpload = false;
			NextUploadStep();
		}
	}

	private void OnDelete()
	{
		AssetManager.Instance.DeleteAsset(_selectedHousehold);
		_selectedHousehold = null;
		RefreshList();
		ResetUIElements();
	}

	private void OnDeleteAndUnsubConfirmCallback()
	{
		SteamworksService.Instance.Unsub(_selectedHousehold.PublishedFileId, _selectedHousehold.Data.HouseholdName);
		AssetManager.Instance.DeleteAsset(_selectedHousehold);
		_selectedHousehold = null;
		RefreshList();
		ResetUIElements();
	}

	public void RenamePremade()
	{
		UI.Get<UIForm>(0).Show("UIForm_EditInfo", new UIFormItemData
		{
			LabelKey = "UIForm_NameLabel",
			InputFieldText = _selectedHousehold.Data.HouseholdName,
			SetAction = OnChangePremadeInfo
		}, new UIFormItemData
		{
			LabelKey = "UIForm_DescriptionLabel",
			InputFieldText = _selectedHousehold.WorkshopDescription,
			SetAction = OnChangePremadeInfo,
			Multiline = true
		}, new UIFormItemData
		{
			LabelKey = "UIPremadeHouseholdInfo_Biography",
			InputFieldText = _selectedHousehold.Data.Biography,
			SetAction = OnChangePremadeInfo,
			Multiline = true
		});
	}

	private void OnChangePremadeInfo(int field, string value)
	{
		if (field == 0)
		{
			_selectedHousehold.Data.HouseholdName = value;
		}
		if (field == 1)
		{
			_selectedHousehold.WorkshopDescription = value;
		}
		if (field == 2)
		{
			_selectedHousehold.Data.Biography = value;
			_selectedHousehold.LatestFileWriteTime = DateTime.UtcNow.Ticks;
			AssetManager.Instance.WriteMetaFile(_selectedHousehold);
			_selectedHousehold.TriggerSave();
			RefreshList();
			UpdateBottomPanelElements();
		}
	}

	public void OnBrowseNewHouseholdsToInstallButtonClicked()
	{
		SteamworksService.Instance.OpenURL("https://steamcommunity.com/workshop/browse/?appid=1118520&searchtext=&childpublishedfileid=0&browsesort=trend&section=readytouseitems&admin_view=1&requiredtags%5B%5D=Households&created_date_range_filter_start=0&created_date_range_filter_end=0&updated_date_range_filter_start=0&updated_date_range_filter_end=0");
	}

	public void OnSetPreviewImageButtonClicked()
	{
		List<string> extensions = new List<string> { ".png", ".jpg" };
		UI.Get<UIFileSelection>(0).Show(OnPreviewImageFileSelected, "UIMods_ChoosePreviewImageFile", UIFileSelection.SelectionType.File, "", extensions);
	}

	private void OnPreviewImageFileSelected(string filePath)
	{
		if (_selectedHousehold.SetNewPreviewFile(filePath))
		{
			AssetManager.Instance.WriteMetaFile(_selectedHousehold);
			UpdatePanelForUserUploadedItem();
			_selectedHousehold.ClearSpriteAndTexture();
			_selectedItem.RefreshThumbnail(_selectedHousehold.ThumbnailSprite);
		}
	}

	public void OpenWorkshopPage()
	{
		SteamworksService.Instance.OpenURL("https://steamcommunity.com/sharedfiles/filedetails/?id=" + _selectedHousehold.PublishedFileId);
	}

	public override void Back()
	{
		Hide();
	}
}
