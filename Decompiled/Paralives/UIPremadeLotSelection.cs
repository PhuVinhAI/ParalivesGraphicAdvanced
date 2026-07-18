using System;
using System.Collections.Generic;
using Setting;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPremadeLotSelection : UIWindow, IPointerClickHandler, IEventSystemHandler
{
	public delegate void UserSelectedLot(ulong premadeGUID);

	[Header("Mode")]
	public bool IsModEditor;

	[Header("References")]
	public UIList PremadeList;

	public UIElementHovered PanelToCheckForFocus;

	public GameObject SelectButton;

	public GameObject SelectionModeLabel;

	public GameObject LibraryModeLabel;

	public GameObject OfficialLabel;

	public GameObject LocalHouseLabel;

	public GameObject HeaderPanel;

	public GameObject CloseButton;

	[Header("Workshop Elements")]
	public RectTransform BottomBarRect;

	public GameObject UploadUpdateObject;

	public ButtonWorkshopUploadUpdate UploadUpdateButton;

	public GameObject CreatorLabel;

	public TranslatedText CreatorLabelTranslatedText;

	public GameObject ButtonSetPreviewImage;

	public GameObject ButtonDeleteLot;

	public GameObject ButtonRenameLot;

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

	[Header("Lot Info")]
	public GameObject LotInfoPanel;

	public TextMeshProUGUI PriceLabel;

	public TextMeshProUGUI SurfaceLabel;

	public TextMeshProUGUI BedroomsLabel;

	public TextMeshProUGUI BathroomsLabel;

	public ParaButton PlaceLotButton;

	public TranslatedText PlaceLotLabel;

	private AssetLot _selectedLot;

	private UIPremadeLotSelectionItem _selectedItem;

	private bool _overrides;

	private bool _libraryMode;

	private string _search = "";

	private string _workingChangelog = "";

	private int _lotCost;

	private bool _showOfficial = true;

	private bool _showOwn = true;

	private bool _showWorkshop = true;

	private bool _shouldShowNextStepUpload;

	private bool _hasSeenEditTagOnce;

	private SteamworksService.ModWorkshopStatus _currentItemWorkshopStatus;

	public event UserSelectedLot ActionUserSelectedLot;

	public void Init()
	{
		Show();
		RefreshList();
		CloseButton.SetActive(!IsModEditor);
		HeaderPanel.SetActive(!IsModEditor);
		ResetFilters();
	}

	public void Show(UserSelectedLot userSelectedLotCallback, bool libraryMode = false)
	{
		base.Show();
		this.ActionUserSelectedLot = userSelectedLotCallback;
		_libraryMode = libraryMode;
		SelectionModeLabel.SetActive(!_libraryMode);
		LibraryModeLabel.SetActive(!_libraryMode);
		RefreshList();
		ResetFilters();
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

	public void RefreshList()
	{
		ResetUIElements();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetLot>();
		int index = 0;
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetLot assetLot = (AssetLot)assetsOfType.Item1[i];
			if (assetLot.IsPremadeLot && !assetLot.IsTownProxyLot && (!(_search != "") || assetLot.PremadeLotName.ToLower().Contains(_search.ToLower())))
			{
				var (flag, flag2, flag3) = assetLot.GetCreatedByStatus();
				if ((!flag || _showOwn) && (!flag2 || _showOfficial) && (!flag3 || _showWorkshop))
				{
					PremadeList.GetOrReplaceItemAtIndex<UIPremadeLotSelectionItem>(index++).Init(this, assetLot);
				}
			}
		}
		PremadeList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	private void ResetUIElements()
	{
		SelectButton.SetActive(value: false);
		OfficialLabel.SetActive(value: false);
		LocalHouseLabel.SetActive(value: false);
		CreatorLabel.SetActive(value: false);
		UploadUpdateObject.SetActive(value: false);
		ButtonDeleteLot.SetActive(value: false);
		ButtonRenameLot.SetActive(value: false);
		ButtonWorkshopVisibility.SetActive(value: false);
		ButtonSetPreviewImage.SetActive(value: false);
		ButtonViewOnWorkshop.SetActive(value: false);
		ButtonEditTags.SetActive(value: false);
		LotInfoPanel.SetActive(value: false);
	}

	public void OnItemSelected(AssetLot lot, UIPremadeLotSelectionItem item)
	{
		_selectedLot = lot;
		_selectedItem = item;
		_hasSeenEditTagOnce = false;
		UpdateBottomPanelElements();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!PanelToCheckForFocus.IsHovered)
		{
			Hide();
		}
	}

	public void SearchBar(string search)
	{
		_search = search.ToLower();
		RefreshList();
	}

	public override void Back()
	{
		this.ActionUserSelectedLot = null;
		Hide();
	}

	public void OnSelectClicked()
	{
		if (MoneyManager.Instance.CanPurchase(_lotCost))
		{
			string money = FormatService.GetMoney(HouseholdManager.Instance.CurrentHousehold.Data.Money - _lotCost);
			UIPrompt uIPrompt = UI.Get<UIPrompt>(base.PlayerOwnerIndex);
			uIPrompt.ShowYesNo("UIPremadeLotSelection_PlaceOnLot", "UIPrompt_MoneyLeftAfterTransaction", PlaceLot, defaultIsYes: true, null, 0uL, 0uL);
			uIPrompt.AddTitleParameters(new string[1] { _selectedLot.PremadeLotName });
			uIPrompt.AddMessageParameters(new string[1] { money });
		}
	}

	private void PlaceLot()
	{
		this.ActionUserSelectedLot(_selectedLot.GUID);
		Hide();
	}

	private void UpdateBottomPanelElements()
	{
		ResetUIElements();
		if (_selectedLot == null)
		{
			return;
		}
		ButtonViewOnWorkshop.SetActive(_selectedLot.PublishedFileId != 0);
		_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.Undefined;
		if (SteamworksService.Instance.LoggedIn && _selectedLot.UserCreated)
		{
			if (!_selectedLot.IsFromWorkshop && _selectedLot.PublishedFileId == 0L)
			{
				ButtonRenameLot.SetActive(value: true);
				UploadUpdateObject.SetActive(value: true);
				ButtonSetPreviewImage.SetActive(value: true);
				ButtonEditTags.SetActive(value: true);
				UploadUpdateButton.SetStatus(isUpload: true, isUpdate: false, isUpToDate: false);
				_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.Local;
			}
			else if (!_selectedLot.IsFromWorkshop && _selectedLot.PublishedFileId != 0)
			{
				_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopLocal;
				UpdatePanelForUserUploadedItem();
			}
			else if (_selectedLot.IsFromWorkshop)
			{
				_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopLocal;
				if (SteamworksService.Instance.IsPublishedByPlayer(_selectedLot.PublishedFileId))
				{
					_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner;
					UpdatePanelForUserUploadedItem();
				}
				else
				{
					_currentItemWorkshopStatus = SteamworksService.ModWorkshopStatus.WorkshopSubscribed;
					CreatorLabel.SetActive(value: true);
					CreatorLabelTranslatedText.SetParameters(_selectedLot.CreatorId);
				}
			}
		}
		ButtonDeleteLot.SetActive(ModManager.Instance.IsMainModBeingEdited || _currentItemWorkshopStatus != SteamworksService.ModWorkshopStatus.Undefined);
		if (ModManager.Instance.IsMainModBeingEdited && _currentItemWorkshopStatus == SteamworksService.ModWorkshopStatus.Undefined)
		{
			ButtonRenameLot.SetActive(value: true);
			ButtonSetPreviewImage.SetActive(value: true);
			ButtonEditTags.SetActive(value: true);
		}
		_lotCost = _selectedLot.Data.CachedLotValue;
		int cachedBedrooms = _selectedLot.Data.CachedBedrooms;
		int cachedBathrooms = _selectedLot.Data.CachedBathrooms;
		LotInfoPanel.SetActive(value: true);
		PriceLabel.text = FormatService.GetMoney(_lotCost);
		BedroomsLabel.text = cachedBedrooms.ToString();
		BathroomsLabel.text = cachedBathrooms.ToString();
		SurfaceLabel.text = MeasurementUnitService.FormatSurfaceArea(_selectedLot.Data.CachedSurface);
		if (!IsModEditor)
		{
			SelectButton.SetActive(value: true);
			bool flag = MoneyManager.Instance.CanPurchase(_lotCost);
			PlaceLotButton.Interactable = flag;
			if (flag)
			{
				PlaceLotLabel.Key = "UIPremadeLotSelection_PlaceOnLot";
			}
			else
			{
				PlaceLotLabel.Key = "InteractionUsabilityRuleTooltip_NotEnoughMoney";
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(BottomBarRect);
	}

	private void UpdatePanelForUserUploadedItem()
	{
		UploadUpdateObject.SetActive(value: true);
		if (!_selectedLot.RefreshIfWorkshopFilesAreUpToDate() || !_selectedLot.SameTargetAndWorkshopVisibility)
		{
			UploadUpdateButton.SetStatus(isUpload: false, isUpdate: true, isUpToDate: false);
		}
		else
		{
			UploadUpdateButton.SetStatus(isUpload: false, isUpdate: false, isUpToDate: true);
		}
		ButtonRenameLot.SetActive(value: true);
		ButtonSetPreviewImage.SetActive(value: true);
		ButtonWorkshopVisibility.SetActive(value: true);
		ButtonEditTags.SetActive(value: true);
		if (_selectedLot.VisibilityStatusIsInitialized)
		{
			switch ((SteamworksService.VisibilityStatus)_selectedLot.TargetVisibility)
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

	public void OnUploadButtonClick()
	{
		_hasSeenEditTagOnce = false;
		UI.Get<UIPrompt>(0).ShowYesNo("UIMods_UploadOnWorkshopTitle", "UIMods_UploadOnWorkshopMessage", NextUploadStep, defaultIsYes: true, null, 0uL, 0uL);
	}

	private void NextUploadStep()
	{
		bool flag = _selectedLot.WorkshopDescription != null && _selectedLot.WorkshopDescription.Length >= 10;
		if ((_selectedLot.WorkshopUserTags == null || _selectedLot.WorkshopUserTags.Length == 0) && !_hasSeenEditTagOnce)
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
				InputFieldText = _selectedLot.WorkshopDescription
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
		_selectedLot.WorkshopDescription = description;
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
		if (_selectedLot.RefreshIfWorkshopFilesAreUpToDate() && !_selectedLot.SameTargetAndWorkshopVisibility)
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
			await SteamworksService.Instance.UploadNewWorkshopItem(_selectedLot);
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
			await SteamworksService.Instance.UpdateWorkshopItem(_selectedLot, _workingChangelog, _currentItemWorkshopStatus);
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
				IsOn = (_selectedLot.TargetVisibility == target),
				ClickAction = delegate
				{
					if (_selectedLot.TargetVisibility != target)
					{
						_selectedLot.TargetVisibility = target;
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

	public void OnEditTags()
	{
		UIModsTagsSelection uIModsTagsSelection = UI.Get<UIModsTagsSelection>(0);
		uIModsTagsSelection.Init(_selectedLot, OnEditTagsCallback);
		uIModsTagsSelection.Show();
	}

	public void OnEditTagsCallback()
	{
		_selectedLot.LatestFileWriteTime = DateTime.UtcNow.Ticks;
		AssetManager.Instance.WriteMetaFile(_selectedLot);
		UpdateBottomPanelElements();
		if (_shouldShowNextStepUpload)
		{
			_hasSeenEditTagOnce = true;
			_shouldShowNextStepUpload = false;
			NextUploadStep();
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
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_Delete", "UIPrompt_DeletePremadeLotWarning", OnDelete, defaultIsYes: true, null, 0uL, 0uL);
		}
	}

	public void RenamePremade()
	{
		UI.Get<UIForm>(0).Show("UIForm_EditInfo", new UIFormItemData
		{
			LabelKey = "UIForm_NameLabel",
			InputFieldText = _selectedLot.PremadeLotName,
			SetAction = OnChangePremadeInfo
		}, new UIFormItemData
		{
			LabelKey = "UIForm_DescriptionLabel",
			InputFieldText = _selectedLot.WorkshopDescription,
			SetAction = OnChangePremadeInfo,
			Multiline = true
		});
	}

	private void OnChangePremadeInfo(int field, string value)
	{
		if (field == 0)
		{
			_selectedLot.PremadeLotName = value;
		}
		if (field == 1)
		{
			_selectedLot.WorkshopDescription = value;
			_selectedLot.LatestFileWriteTime = DateTime.UtcNow.Ticks;
			AssetManager.Instance.WriteMetaFile(_selectedLot);
			_selectedLot.TriggerSave();
			RefreshList();
			UpdateBottomPanelElements();
		}
	}

	private void OnDelete()
	{
		AssetManager.Instance.DeleteAsset(_selectedLot);
		_selectedLot = null;
		RefreshList();
		ResetUIElements();
	}

	private void OnDeleteAndUnsubConfirmCallback()
	{
		SteamworksService.Instance.Unsub(_selectedLot.PublishedFileId, _selectedLot.PremadeLotName);
		AssetManager.Instance.DeleteAsset(_selectedLot);
		_selectedLot = null;
		RefreshList();
		ResetUIElements();
	}

	public void OnBrowseNewLotsToInstallButtonClicked()
	{
		SteamworksService.Instance.OpenURL("https://steamcommunity.com/workshop/browse/?appid=1118520&searchtext=&childpublishedfileid=0&browsesort=trend&section=readytouseitems&admin_view=1&requiredtags%5B%5D=Houses&created_date_range_filter_start=0&created_date_range_filter_end=0&updated_date_range_filter_start=0&updated_date_range_filter_end=0");
	}

	public void OnSetPreviewImageButtonClicked()
	{
		List<string> extensions = new List<string> { ".png", ".jpg" };
		UI.Get<UIFileSelection>(0).Show(OnPreviewImageFileSelected, "UIMods_ChoosePreviewImageFile", UIFileSelection.SelectionType.File, "", extensions);
	}

	private void OnPreviewImageFileSelected(string filePath)
	{
		if (_selectedLot.SetNewPreviewFile(filePath))
		{
			AssetManager.Instance.WriteMetaFile(_selectedLot);
			UpdatePanelForUserUploadedItem();
			_selectedLot.ClearSpriteAndTexture();
			_selectedItem.ThumbnailImage.sprite = _selectedLot.ThumbnailSprite;
		}
	}

	public void OpenWorkshopPage()
	{
		SteamworksService.Instance.OpenURL("https://steamcommunity.com/sharedfiles/filedetails/?id=" + _selectedLot.PublishedFileId);
	}
}
