using System;
using Setting;
using UnityEngine;

public class UISwatchSelection : UIWindow
{
	public delegate void UserSelectedSwatch(Swatch swatch);

	public delegate void UserPreviewSwatch(Swatch swatch, bool fromHover, bool fromDisable);

	public delegate void UserChangedOpacity(float newOpacity, float previousValue = -1f, bool IsLastValue = false);

	public delegate void UserChangedPattern(ulong patternGUID, Swatch swatch);

	public delegate void UserChangedSwatchGroup(ulong groupGUID);

	public delegate void UserChangedSwatchThumbnailType(SwatchThumbnailType swatchThumbnailType);

	[Header("References")]
	public UISwatchList SwatchList;

	public RectTransformPlacement placement;

	public GameObject EditSwatchGroupButton;

	public GameObject EditSwatchThumbnailButton;

	private ulong _swatchGroupGUID;

	private SwatchThumbnailType _swatchThumbnailType;

	private string _nameForNewSwatchGroup;

	private UserChangedSwatchGroup _changeSwatchGroup;

	private UserChangedSwatchThumbnailType _changeSwatchThumbnail;

	private RectTransform _buttonPosition;

	public bool HasFocus { get; set; }

	public UIBuildModeItem UIBuildModeItem { get; set; }

	public bool ShouldPlace { get; set; }

	public void Show(ulong groupGUID, ulong selectedSwatchGUID, SwatchColorZoneCount colorCount, SwatchThumbnailType swatchThumbnailType, Color[] colors, ulong[] surfaceOverrides, ulong defaultSwatch, ulong[] defaultSurfaces, RectTransform buttonPosition, UserSelectedSwatch userSelectedSwatchCallback, UIStyleCreation.UserCancelSwatchEdit userCancelSwatchEditCallback, float currentOpacity = -1f, UserChangedOpacity userChangedOpacityCallback = null, bool supportsPatterns = false, UserChangedPattern userChangedPatternCallback = null, ulong currentPatternGUID = 0uL, bool allowAdd = true, bool allowEdit = true, UserChangedSwatchGroup userChangedSwatchGroupCallback = null, string nameForNewSwathGroup = "", ulong[] colorZoneNames = null, UIStyleCreation.UserChangedColorZoneName userChangeColorZoneName = null, UserChangedSwatchThumbnailType userChangedSwatchThumbnailType = null)
	{
		SwatchList.InitList(base.PlayerOwnerIndex, groupGUID, selectedSwatchGUID, colorCount, swatchThumbnailType, userSelectedSwatchCallback, userCancelSwatchEditCallback, currentOpacity, userChangedOpacityCallback, supportsPatterns, userChangedPatternCallback, currentPatternGUID, allowAdd, allowEdit, isGlobal: false, this, colors, surfaceOverrides, defaultSwatch, defaultSurfaces, nameForNewSwathGroup, colorZoneNames, userChangeColorZoneName);
		UIStyleCreation uIStyleCreation = UI.Get<UIStyleCreation>(base.PlayerOwnerIndex);
		if (uIStyleCreation.IsVisible)
		{
			uIStyleCreation.Hide();
		}
		_buttonPosition = buttonPosition;
		placement.Place(buttonPosition);
		_swatchGroupGUID = groupGUID;
		_swatchThumbnailType = swatchThumbnailType;
		_changeSwatchGroup = userChangedSwatchGroupCallback;
		_changeSwatchThumbnail = userChangedSwatchThumbnailType;
		_nameForNewSwatchGroup = nameForNewSwathGroup;
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		EditSwatchGroupButton.SetActive(_changeSwatchGroup != null && flag);
		EditSwatchThumbnailButton.SetActive(_changeSwatchThumbnail != null && flag);
		if (flag)
		{
			SwatchGroup swatchGroup = null;
			if (groupGUID != 0L)
			{
				swatchGroup = Settings.Get<Swatches>().GetSwatchGroupAndIndexByGUID(groupGUID).swatchGroup;
			}
			string textToShow = ((swatchGroup == null) ? "None" : swatchGroup.DisplayName);
			EditSwatchGroupButton.GetComponent<TooltipOpenerSimple>().TextToShow = textToShow;
		}
		Show();
	}

	private void Update()
	{
		SwatchList.enabled = base.IsVisible;
		if (base.IsVisible)
		{
			if (ShouldPlace)
			{
				placement.Place(_buttonPosition);
				ShouldPlace = false;
			}
			bool flag = !(UI.Get<UICreateCharacterFromGenetics>(base.PlayerOwnerIndex) == null) && UI.Get<UICreateCharacterFromGenetics>(base.PlayerOwnerIndex).IsVisible;
			base.IsVisible = !UI.Get<UIPhotoMode>(base.PlayerOwnerIndex).IsVisible && !UI.Get<UIMailbox>(base.PlayerOwnerIndex).IsVisible && !UI.Get<UIEscapeMenu>(base.PlayerOwnerIndex).IsVisible && !flag;
		}
	}

	public override void Hide()
	{
		SwatchList.enabled = false;
		if (UIBuildModeItem != null)
		{
			UIBuildModeItem.IsChoosingSwatch = false;
			UIBuildModeItem = null;
		}
		base.Hide();
	}

	public override void Back()
	{
		Settings.Get<Audio>().Swatches.AudioCloseSwatchSelection.Play();
		Hide();
	}

	protected override void OnHide()
	{
		UIStyleCreation orNull = UI.GetOrNull<UIStyleCreation>(base.PlayerOwnerIndex);
		if (orNull != null && orNull.IsVisible)
		{
			orNull.Confirm();
		}
	}

	public void EditSwatchGroup()
	{
		SwatchGroup[] swatchGroups = Settings.Get<Swatches>().SwatchGroups;
		UIContextMenuItemData[] array = new UIContextMenuItemData[swatchGroups.Length + 1];
		array[0] = new UIContextMenuItemData
		{
			ItemName = "Create New Swatch Group",
			ClickAction = AddSwatchGroup
		};
		for (int i = 1; i < array.Length; i++)
		{
			SwatchGroup swatchGroup = swatchGroups[i - 1];
			array[i] = new UIContextMenuItemData
			{
				ItemName = swatchGroup.DisplayName,
				IsOn = (_swatchGroupGUID == swatchGroup.GUID),
				ClickAction = delegate
				{
					ChangeSwatchGroup(swatchGroup);
				}
			};
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(placement.PanelRectTransform, showSearchBox: true, "Swatch Groups", array);
	}

	public void AddSwatchGroup()
	{
		SwatchGroupCreationData creationData = new SwatchGroupCreationData(_nameForNewSwatchGroup);
		SwatchGroup newSwatchGroup = new SwatchGroup();
		newSwatchGroup.GUID = AssetManager.GetNewGUID();
		UI.Get<UIInspectorPopup>(base.PlayerOwnerIndex).Show(creationData, "UIInspectorPopup_AddNewSwatchGroup", null, null, delegate
		{
			newSwatchGroup.DisplayName = creationData.NewSwatchGroupName;
			SwatchManager.Instance.AddSwatchGroupToList(newSwatchGroup);
			ChangeSwatchGroup(newSwatchGroup);
		}, UIInspectorPopup.UIInspectorPopupPosition.Center, hideOnOutsideClick: true, doesNotNeedToChangeField: true);
	}

	public void ChangeSwatchGroup(SwatchGroup group)
	{
		_swatchGroupGUID = group.GUID;
		SwatchList.ChangeSwatchGroup(group.GUID);
		_changeSwatchGroup?.Invoke(group.GUID);
		EditSwatchGroupButton.GetComponent<TooltipOpenerSimple>().TextToShow = group.DisplayName;
	}

	public void EditSwatchThumbnailType()
	{
		int num = Enum.GetNames(typeof(SwatchThumbnailType)).Length;
		UIContextMenuItemData[] array = new UIContextMenuItemData[num];
		for (int i = 0; i < num; i++)
		{
			SwatchThumbnailType thumbnailType = (SwatchThumbnailType)Enum.GetValues(typeof(SwatchThumbnailType)).GetValue(i);
			array[i] = new UIContextMenuItemData
			{
				ItemName = thumbnailType.ToString(),
				IsOn = (_swatchThumbnailType == thumbnailType),
				ClickAction = delegate
				{
					ChangeSwatchThumbnailType(thumbnailType);
				}
			};
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(placement.PanelRectTransform, array);
	}

	private void ChangeSwatchThumbnailType(SwatchThumbnailType thumbnailType)
	{
		_swatchThumbnailType = thumbnailType;
		SwatchList.ChangeSwatchThumbnailType(thumbnailType);
		_changeSwatchThumbnail?.Invoke(thumbnailType);
	}
}
