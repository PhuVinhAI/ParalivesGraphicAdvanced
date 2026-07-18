using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStyleCreation : UIWindow
{
	public delegate void UserChangedStyle(Swatch swatch);

	public delegate void UserChangedPattern(ulong patternGUID, Swatch swatch);

	public delegate void UserChangedColorZoneName(ulong name, int index);

	public delegate void UserCancelSwatchEdit(Swatch swatch);

	[Header("References")]
	public UIStyleCreationPattern PatternItem;

	public UIStyleCreationItem ColorPickerItemModel;

	public UIColorWidget UIColorWidget;

	public GameObject PanelColorItems;

	public GameObject PanelTextures;

	public GameObject PanelSurfaces;

	public UIList SurfacesList;

	public UIElementHovered PanelToCheckForFocus;

	public GameObject PanelAdvancedModeToggle;

	public Toggle AdvancedModeToggle;

	public GameObject UIChangeSurfaceGroupButton;

	public RectTransform PanelPaletteContainer;

	public RectTransform PanelSmallContainer;

	[Header("Devs")]
	public GameObject UIColorVisibilityButton;

	public GameObject UIAddToColoringRuleButton;

	public GameObject UIAddSwatchToPhenotypeButton;

	public TooltipOpenerSimple SwatchGUIDTootip;

	private List<UIStyleCreationItem> _uiItems = new List<UIStyleCreationItem>();

	private bool _newSwatch;

	private bool _allowPatterns;

	private bool _isCancel;

	private bool _hasConfirmed;

	private UIBuildModeItem _uiBuildModeItem;

	private bool _advancedMode;

	private int _advancedModeColorsIndex = -1;

	private SwatchGroup _swatchGroup;

	private PatternItem _currentPattern;

	private UISurfaceSelectionItem _selectedSurface;

	private List<Surface> _cachedSurfaceList = new List<Surface>();

	private ulong _currentSurfaceGroup;

	private ulong[] _defaultSurfaces;

	private SwatchColorZoneCount _currentColorZoneCount;

	private ulong _previousPattern;

	private SwatchColor[] _previousSwatchColors;

	public int CurrentStyleItemIndex { get; set; }

	public Swatch CurrentSwatch { get; set; }

	private UISwatchList UISwatchList { get; set; }

	public (bool, SpecializedColor, Vector2?) PlayerSpecializedColorWheelStatus
	{
		get
		{
			return base.PlayerOwner.Player.GetLastSpecializedColorWheelIndex(CurrentSwatch.GUID, CurrentStyleItemIndex);
		}
		set
		{
			base.PlayerOwner.Player.SetLastSpecializedColorWheelIndex(CurrentSwatch.GUID, CurrentStyleItemIndex, value.Item1, value.Item2, value.Item3);
		}
	}

	public event UserChangedStyle ActionUserChangedStyle;

	public event UserChangedPattern ActionUserChangedPattern;

	public event UserChangedColorZoneName ActionUserChangedColorZoneName;

	public event UserCancelSwatchEdit ActionUserCancelSwatchEdit;

	public void Show(UISwatchList swathcList, Swatch swatch, UserChangedStyle userChangedColorCallback = null, bool allowPatterns = false, ulong selectedPattern = 0uL, UserChangedPattern userChangedPatternCallback = null, SwatchColorZoneCount colorZoneCount = SwatchColorZoneCount.OneColor, SwatchThumbnailType thumbnailType = SwatchThumbnailType.Auto, ulong[] colorNames = null, UserCancelSwatchEdit userCancelSwatchEdit = null, UserChangedColorZoneName userChangeColorZoneNameCallBack = null, bool newSwatch = false, SwatchColor[] previousSwatchColors = null, ulong[] defaultSurfaces = null)
	{
		if (base.IsVisible && CurrentSwatch != null && CurrentSwatch.GUID != swatch.GUID)
		{
			UpdateSwatchInSettings();
		}
		UISwatchList = swathcList;
		_hasConfirmed = false;
		_previousPattern = selectedPattern;
		CurrentSwatch = swatch;
		_currentPattern = ((selectedPattern != 0L) ? Settings.Get<Patterns>().GetPatternByGUID(selectedPattern) : null);
		_allowPatterns = allowPatterns;
		_newSwatch = newSwatch;
		_defaultSurfaces = defaultSurfaces;
		_previousSwatchColors = previousSwatchColors;
		this.ActionUserChangedStyle = userChangedColorCallback.Invoke;
		this.ActionUserChangedPattern = userChangedPatternCallback.Invoke;
		UIColorWidget.AddColorChangedObserver(OnUserChangedColor);
		this.ActionUserChangedColorZoneName = userChangeColorZoneNameCallBack;
		this.ActionUserCancelSwatchEdit = userCancelSwatchEdit;
		ColorPickerItemModel.gameObject.SetActive(value: false);
		PatternItem.gameObject.SetActive(allowPatterns);
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		(SwatchGroup, int) swatchGroupAndIndexByGUID = SwatchManager.SwatchSettings.GetSwatchGroupAndIndexByGUID(swatch.SwatchGroup);
		(_swatchGroup, _) = swatchGroupAndIndexByGUID;
		UIColorVisibilityButton.SetActive(swatchGroupAndIndexByGUID.Item1 != null && flag);
		UIAddToColoringRuleButton.SetActive(swatchGroupAndIndexByGUID.Item1 != null && flag);
		UIAddSwatchToPhenotypeButton.SetActive(swatchGroupAndIndexByGUID.Item1 != null && flag);
		PanelSurfaces.SetActive(UISwatchList.HasSurfaceOverrides && defaultSurfaces != null);
		if (flag)
		{
			SwatchGUIDTootip.TextToShow = swatch.GUID.ToString();
		}
		foreach (UIStyleCreationItem uiItem in _uiItems)
		{
			UnityEngine.Object.Destroy(uiItem.gameObject);
		}
		_uiItems.Clear();
		_currentColorZoneCount = colorZoneCount;
		int num = (int)(colorZoneCount + 1);
		if (num != swatch.SwatchColors.Length && !allowPatterns)
		{
			SwatchManager.Instance.ChangeSwatchColorLength(swatch, num);
		}
		_advancedModeColorsIndex = AutoColoringManager.Instance.GetSpecialRuleColors(swatch, swatch.SwatchGroup);
		PanelAdvancedModeToggle.SetActive(_advancedModeColorsIndex > -1);
		if (_advancedModeColorsIndex > -1)
		{
			_advancedMode = AutoColoringManager.Instance.IsUsingAdvancedMode(swatch, swatch.SwatchGroup);
		}
		AdvancedModeToggle.SetIsOnWithoutNotify(_advancedMode);
		string[] array = new string[num];
		for (int i = 0; i < array.Length; i++)
		{
			if (colorNames == null || i >= colorNames.Length)
			{
				array[i] = "ColorZoneName_Default";
				continue;
			}
			ColorZoneName colorZoneNameByGUID = SwatchManager.SwatchSettings.GetColorZoneNameByGUID(colorNames[i]);
			if (colorZoneNameByGUID != null && colorZoneNameByGUID.DisplayName != "")
			{
				array[i] = colorZoneNameByGUID.TranslationKey;
			}
			else
			{
				array[i] = "ColorZoneName_Default";
			}
		}
		int num2 = 0;
		if (allowPatterns)
		{
			PatternItem.Init(this, array);
			PatternItem.RefreshPattern(selectedPattern);
			for (int j = 1; j < num; j++)
			{
				UIStyleCreationItem uIStyleCreationItem = UnityEngine.Object.Instantiate(ColorPickerItemModel, ColorPickerItemModel.transform.parent);
				uIStyleCreationItem.gameObject.SetActive(value: true);
				if (array[j] == "ColorZoneName_Default")
				{
					num2++;
				}
				uIStyleCreationItem.Init(this, j, showLabelAbove: false, array[j], num2);
				_uiItems.Add(uIStyleCreationItem);
			}
		}
		else
		{
			for (int k = 0; k < num; k++)
			{
				UIStyleCreationItem uIStyleCreationItem2 = UnityEngine.Object.Instantiate(ColorPickerItemModel, ColorPickerItemModel.transform.parent);
				uIStyleCreationItem2.gameObject.SetActive(value: true);
				if (array[k] == "ColorZoneName_Default")
				{
					num2++;
				}
				uIStyleCreationItem2.Init(this, k, showLabelAbove: false, array[k], num2);
				_uiItems.Add(uIStyleCreationItem2);
			}
		}
		if (UISwatchList.HasSurfaceOverrides && _defaultSurfaces != null && _defaultSurfaces.Length > CurrentStyleItemIndex)
		{
			_cachedSurfaceList.Clear();
			_cachedSurfaceList.Add(null);
			RefreshSurfaceCatalog();
			Surface[] allSurfaces = Settings.Get<Surfaces>().AllSurfaces;
			foreach (Surface surface in allSurfaces)
			{
				if (surface != null && surface.GUID != 0L && surface.GroupForOverrideSurfaceSelection != 0L && surface.Texture != 0L)
				{
					_cachedSurfaceList.Add(surface);
				}
			}
		}
		UIColorWidget.SetCurrentWidgetFromPlayerPrefs();
		RefreshUIColorVisibilityAndSelection();
		if (UISwatchList.UISwatchSelection != null)
		{
			_uiBuildModeItem = UISwatchList.UISwatchSelection.UIBuildModeItem;
		}
		UIColorPicker uIColorPicker = UI.Get<UIColorPicker>(base.PlayerOwnerIndex);
		if (uIColorPicker.IsVisible)
		{
			uIColorPicker.Hide();
		}
		Show();
		RefreshUISize();
	}

	private void Update()
	{
		if (!base.IsVisible || !UISwatchList.HasSurfaceOverrides || _defaultSurfaces == null || _defaultSurfaces.Length <= CurrentStyleItemIndex)
		{
			return;
		}
		Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(_defaultSurfaces[CurrentStyleItemIndex]);
		PanelSurfaces.SetActive(surfaceByGUID != null && surfaceByGUID.GroupForOverrideSurfaceSelection != 0);
		if (surfaceByGUID == null || surfaceByGUID.GroupForOverrideSurfaceSelection == 0L)
		{
			RefreshUISize();
			return;
		}
		int num = 0;
		foreach (Surface cachedSurface in _cachedSurfaceList)
		{
			if (cachedSurface == null)
			{
				UISurfaceSelectionItem itemAtIndex = SurfacesList.GetItemAtIndex<UISurfaceSelectionItem>(num);
				itemAtIndex.Init(this, 0uL, Color.white, 0uL, "Default Surface", selected: false);
				_selectedSurface = itemAtIndex;
				num++;
				continue;
			}
			UISurfaceSelectionItem itemAtIndex2 = SurfacesList.GetItemAtIndex<UISurfaceSelectionItem>(num);
			itemAtIndex2.gameObject.SetActive(cachedSurface.GroupForOverrideSurfaceSelection == _currentSurfaceGroup);
			ulong surfaceOverride = CurrentSwatch.SwatchColors[CurrentStyleItemIndex].SurfaceOverride;
			bool flag = surfaceOverride == cachedSurface.GUID || (surfaceOverride == 0L && _defaultSurfaces[CurrentStyleItemIndex] == cachedSurface.GUID);
			itemAtIndex2.Init(this, cachedSurface.GUID, CurrentSwatch.GetColors()[CurrentStyleItemIndex], cachedSurface.Texture, cachedSurface.DisplayName, flag);
			if (flag)
			{
				_selectedSurface = itemAtIndex2;
			}
			num++;
		}
		RefreshUISize();
	}

	private void OnUserChangedColor(Color newColor, ulong paletteColorGUID)
	{
		CurrentSwatch.SwatchColors[CurrentStyleItemIndex].Color = newColor;
		CurrentSwatch.SwatchColors[CurrentStyleItemIndex].PaletteColor = paletteColorGUID;
		if (!_advancedMode && CurrentStyleItemIndex <= _advancedModeColorsIndex)
		{
			CurrentSwatch = AutoColoringManager.Instance.UpdateSwatch(CurrentSwatch.SwatchGroup, CurrentStyleItemIndex, CurrentSwatch);
		}
		UISwatchList.OnSwatchPreview(CurrentSwatch);
	}

	public void InvokeStyleChange()
	{
		if (CurrentSwatch != null)
		{
			this.ActionUserChangedStyle?.Invoke(CurrentSwatch);
		}
	}

	private void UpdateSwatchInSettings()
	{
		if (CurrentSwatch == null)
		{
			return;
		}
		(Swatch, int) swatchAndIndexByGUID = SwatchManager.SwatchSettings.GetSwatchAndIndexByGUID(CurrentSwatch.GUID);
		if (swatchAndIndexByGUID.Item1 != null)
		{
			int item = swatchAndIndexByGUID.Item2;
			for (int i = 0; i < CurrentSwatch.SwatchColors.Length; i++)
			{
				ulong gUID = CurrentSwatch.SwatchColors[i].GUID;
				Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(item, CurrentSwatch.GUID).SwatchColors_GetArrayElement(i, gUID).SetColor(CurrentSwatch.SwatchColors[i].Color);
				Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(item, CurrentSwatch.GUID).SwatchColors_GetArrayElement(i, gUID).SetPaletteColor(CurrentSwatch.SwatchColors[i].PaletteColor);
				Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(item, CurrentSwatch.GUID).SwatchColors_GetArrayElement(i, gUID).SetSurfaceOverride(CurrentSwatch.SwatchColors[i].SurfaceOverride);
			}
		}
	}

	public override void Hide()
	{
		if (base.IsVisible)
		{
			Settings.Get<Audio>().Swatches.AudioSwatchCancel.Play();
		}
		if (CurrentSwatch != null)
		{
			if (UIColorWidget.CurrentWidgetIndex == ColorWidgetTypes.SpecializedColorWheel)
			{
				UIColorWidgetSpecializedColorWheel specializedColorWheel = UIColorWidget.GetSpecializedColorWheel();
				PlayerSpecializedColorWheelStatus = (true, specializedColorWheel.CurrentSpecializedColor, specializedColorWheel.CurrentNormalizedTexturePosition);
			}
			else
			{
				PlayerSpecializedColorWheelStatus = (false, null, Vector2.zero);
			}
			if (!_isCancel && !_hasConfirmed)
			{
				UpdateSwatchInSettings();
				InvokeStyleChange();
			}
		}
		UIGenericImageSelection uIGenericImageSelection = UI.Get<UIGenericImageSelection>(base.PlayerOwnerIndex);
		if (uIGenericImageSelection.IsVisible)
		{
			uIGenericImageSelection.Hide();
		}
		SurfaceThumbnailManager.Instance.StopAllPendingRequests();
		_uiBuildModeItem = null;
		_isCancel = false;
		CurrentSwatch = null;
		base.Hide();
	}

	public void Confirm()
	{
		if (!_hasConfirmed)
		{
			_hasConfirmed = true;
			if (_uiBuildModeItem != null)
			{
				_uiBuildModeItem.ConfirmNewSwatch(CurrentSwatch);
			}
			UpdateSwatchInSettings();
			InvokeStyleChange();
			Hide();
		}
	}

	public void Cancel()
	{
		_isCancel = true;
		if (_newSwatch)
		{
			SwatchManager.Instance.RemoveSwatchFromList(CurrentSwatch);
			UISwatchList.RemoveItemFromList(CurrentSwatch);
			Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(SwatchManager.Instance.GetArrayOfColors(_previousSwatchColors), 0uL);
			if (swatchByColor != null)
			{
				CurrentSwatch = swatchByColor;
			}
		}
		else
		{
			CurrentSwatch.SwatchColors = _previousSwatchColors;
		}
		UISwatchList.OnSwatchPreview(null);
		this.ActionUserCancelSwatchEdit?.Invoke(CurrentSwatch);
		if (_allowPatterns)
		{
			OnUserChangedPattern(_previousPattern);
		}
		UISwatchList.RefreshSelected(CurrentSwatch.GUID);
		Hide();
	}

	public override void Back()
	{
		Cancel();
	}

	public void SetSelectedColorItem(int index)
	{
		if (CurrentSwatch != null)
		{
			SpecializedColorWheel colorWheelBySwatchGroupAndColorIndex = Settings.Get<SpecializedColorWheels>().GetColorWheelBySwatchGroupAndColorIndex(CurrentSwatch, index);
			UIColorWidget.PlayerOwnerIndex = base.PlayerOwnerIndex;
			CurrentStyleItemIndex = index;
			HSVColor color = new HSVColor(CurrentSwatch.GetColors()[index]);
			UIColorWidget.UpdateColor(color);
			(bool, SpecializedColor, Vector2?) playerSpecializedColorWheelStatus = PlayerSpecializedColorWheelStatus;
			UIColorWidget.SetSpecializedWheel(colorWheelBySwatchGroupAndColorIndex, playerSpecializedColorWheelStatus.Item2, playerSpecializedColorWheelStatus.Item3);
			RefreshSurfaceCatalog();
		}
	}

	public void SetUIColorVisibility()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		int num = 0;
		string[] names = Enum.GetNames(typeof(ColorsVisibility));
		foreach (object value in Enum.GetValues(typeof(ColorsVisibility)))
		{
			_ = value;
			bool isOn = _swatchGroup.ColorsVisibility.HasFlag((ColorsVisibility)(1 << num));
			list.Add(new UIContextMenuItemData
			{
				ItemName = names[num],
				ItemIndex = num,
				IsOn = isOn
			});
			num++;
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.ShowInSelectionMode(UIColorVisibilityButton.GetComponent<RectTransform>(), multiSelect: true, showSearchBox: true, UIColorVisibilityButton.name, list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnItemsSelected;
	}

	public void AddSwatchGroupToColoringRule()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		AutoRecoloringRule[] autoColoingRules = SwatchManager.SwatchSettings.AutoColoingRules;
		foreach (AutoRecoloringRule coloringRule in autoColoingRules)
		{
			bool isOn = coloringRule.BaseSwatchGroups.Contains(_swatchGroup.GUID);
			list.Add(new UIContextMenuItemData
			{
				ItemName = coloringRule.DisplayName,
				IsOn = isOn,
				ClickAction = delegate
				{
					AddSwatchGroupToColoringRuleList(coloringRule.GUID, isOn);
				}
			});
		}
		UI.Get<UIContextMenuWidget>().Show(UIColorVisibilityButton.GetComponent<RectTransform>(), list.ToArray());
	}

	public void ShowPhenotypesNames()
	{
		Phenotype[] allPhenotypes = Settings.Get<Genetics>().AllPhenotypes;
		UIContextMenuItemData[] array = new UIContextMenuItemData[allPhenotypes.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Phenotype phenotype = allPhenotypes[i];
			array[i] = new UIContextMenuItemData
			{
				ItemName = phenotype.DisplayName,
				IsOn = (CurrentSwatch.Phenotype == phenotype.GUID),
				ClickAction = delegate
				{
					ChangePhenotype(phenotype.GUID);
				}
			};
		}
		UI.Get<UIContextMenuWidget>().Show(GetComponent<RectTransform>(), showSearchBox: true, "Phenotypes", array);
	}

	private void ChangePhenotype(ulong guid)
	{
		int swatchIndex = SwatchManager.Instance.GetSwatchIndex(CurrentSwatch.GUID);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(swatchIndex, CurrentSwatch.GUID).SetPhenotype(guid);
	}

	public void SetColorZoneName(ulong newZoneName, int index)
	{
		this.ActionUserChangedColorZoneName?.Invoke(newZoneName, index);
		UISwatchList.OnChangeNameOnNullArray(newZoneName, index);
	}

	public bool HasChangeColorZoneNameDeletage()
	{
		return this.ActionUserChangedColorZoneName != null;
	}

	public void ShowSurfaceGroups()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		SurfaceGroup[] surfaceGroups = Settings.Get<Surfaces>().SurfaceGroups;
		foreach (SurfaceGroup surfaceGroup in surfaceGroups)
		{
			bool isOn = surfaceGroup.GUID == _currentSurfaceGroup;
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get(surfaceGroup.TranslationKey),
				IsOn = isOn,
				ClickAction = delegate
				{
					RefreshSurfaceSelection(surfaceGroup);
				}
			});
		}
		UI.Get<UIContextMenuWidget>().Show(UIChangeSurfaceGroupButton.GetComponent<RectTransform>(), list.ToArray());
	}

	public void ChangeSurfaceOnItem(UISurfaceSelectionItem surfaceItem, ulong surface)
	{
		surfaceItem.SelectedImage.SetActive(value: true);
		if (_selectedSurface != null)
		{
			_selectedSurface.SelectedImage.SetActive(value: false);
		}
		_selectedSurface = surfaceItem;
		CurrentSwatch.SwatchColors[CurrentStyleItemIndex].SurfaceOverride = surface;
		UISwatchList.OnSwatchPreview(CurrentSwatch);
	}

	private void OnItemsSelected(UIContextMenuItemData[] selectedItems)
	{
		int num = 0;
		(SwatchGroup, int) swatchGroupAndIndexByGUID = SwatchManager.SwatchSettings.GetSwatchGroupAndIndexByGUID(CurrentSwatch.SwatchGroup);
		int index = 0;
		foreach (int value in Enum.GetValues(typeof(ColorsVisibility)))
		{
			if (selectedItems.Any((UIContextMenuItemData current) => current.ItemIndex == index))
			{
				num |= value;
			}
			index++;
		}
		swatchGroupAndIndexByGUID.Item1.ColorsVisibility = (ColorsVisibility)num;
		Settings.SwatchesSetterAPI.SwatchGroups_GetArrayElement(swatchGroupAndIndexByGUID.Item2, CurrentSwatch.SwatchGroup).SetColorsVisibility(swatchGroupAndIndexByGUID.Item1.ColorsVisibility);
		RefreshUIColorVisibilityAndSelection();
	}

	private void AddSwatchGroupToColoringRuleList(ulong autoColoringRuleGUID, bool isOnList)
	{
		var (autoRecoloringRule, index) = SwatchManager.SwatchSettings.GetAutoRecoloringRuleByGUID(autoColoringRuleGUID);
		if (!isOnList)
		{
			for (int i = 0; i < SwatchManager.SwatchSettings.AutoColoingRules.Length; i++)
			{
				AutoRecoloringRule autoRecoloringRule2 = SwatchManager.SwatchSettings.AutoColoingRules[i];
				if (autoRecoloringRule2.GUID != autoColoringRuleGUID && autoRecoloringRule2.BaseSwatchGroups.Contains(_swatchGroup.GUID))
				{
					int index2 = autoRecoloringRule2.BaseSwatchGroups.ToList().IndexOf(_swatchGroup.GUID);
					Settings.SwatchesSetterAPI.AutoColoingRules_GetArrayElement(i, autoRecoloringRule2.GUID).BaseSwatchGroups_RemoveAtIndex(index2);
					break;
				}
			}
			List<UlongAndGuid> list = autoRecoloringRule.BaseSwatchGroups.ToList();
			list.Add(_swatchGroup.GUID);
			autoRecoloringRule.BaseSwatchGroups = list.ToArray();
			Settings.SwatchesSetterAPI.AutoColoingRules_GetArrayElement(index, autoColoringRuleGUID).BaseSwatchGroups_SetArraySize(autoRecoloringRule.BaseSwatchGroups.Length);
			Settings.SwatchesSetterAPI.AutoColoingRules_GetArrayElement(index, autoColoringRuleGUID).BaseSwatchGroups_GetArrayElement(autoRecoloringRule.BaseSwatchGroups.Length - 1, _swatchGroup.GUID).SetValue(_swatchGroup.GUID);
		}
		else
		{
			int index3 = autoRecoloringRule.BaseSwatchGroups.ToList().IndexOf(_swatchGroup.GUID);
			Settings.SwatchesSetterAPI.AutoColoingRules_GetArrayElement(index, autoColoringRuleGUID).BaseSwatchGroups_RemoveAtIndex(index3);
		}
		_advancedModeColorsIndex = AutoColoringManager.Instance.GetSpecialRuleColors(CurrentSwatch, _swatchGroup.GUID);
		PanelAdvancedModeToggle.SetActive(_advancedModeColorsIndex > -1);
		if (_advancedModeColorsIndex > -1)
		{
			_advancedMode = AutoColoringManager.Instance.IsUsingAdvancedMode(CurrentSwatch, _swatchGroup.GUID);
		}
		AdvancedModeToggle.SetIsOnWithoutNotify(_advancedMode);
		RefreshUIColorVisibilityAndSelection();
	}

	private void RefreshSurfaceCatalog()
	{
		if (UISwatchList.HasSurfaceOverrides && _defaultSurfaces != null && _defaultSurfaces.Length > CurrentStyleItemIndex)
		{
			Surfaces surfaces = Settings.Get<Surfaces>();
			ulong num = CurrentSwatch.GetSurfaceOverrides()[CurrentStyleItemIndex];
			if (num == 0L)
			{
				num = _defaultSurfaces[CurrentStyleItemIndex];
			}
			SurfaceGroup surfaceGroupByGUID = surfaces.GetSurfaceGroupByGUID((num == 0L) ? surfaces.SurfaceGroups[0].GUID : surfaces.GetSurfaceByGUID(num).GroupForOverrideSurfaceSelection);
			if (surfaceGroupByGUID != null)
			{
				RefreshSurfaceSelection(surfaceGroupByGUID);
			}
		}
	}

	private void RefreshSurfaceSelection(SurfaceGroup surfaceGroup)
	{
		_currentSurfaceGroup = surfaceGroup.GUID;
		UIChangeSurfaceGroupButton.GetComponentInChildren<TextMeshProUGUI>().text = TranslationManager.Get("SurfaceGroup_" + surfaceGroup.DisplayName);
	}

	private void RefreshUIColorVisibilityAndSelection()
	{
		int num = 0;
		if (_currentPattern != null)
		{
			num = _currentPattern.NbColors - 1;
		}
		int selectedColorItem = 0;
		for (int num2 = _uiItems.Count - 1; num2 >= 0; num2--)
		{
			bool flag = (_swatchGroup == null || _swatchGroup.ColorsVisibility.HasFlag((ColorsVisibility)(1 << _uiItems[num2].ColorItemIndex))) && (_advancedMode || _advancedModeColorsIndex >= num2 || _advancedModeColorsIndex == -1) && num2 >= num;
			if (flag || _allowPatterns)
			{
				selectedColorItem = num2;
			}
			_uiItems[num2].gameObject.SetActive(flag);
		}
		SetSelectedColorItem(selectedColorItem);
	}

	public void OnUserChangedPattern(ulong patternGUID)
	{
		CurrentSwatch.Pattern = patternGUID;
		if (patternGUID != 0L)
		{
			_currentPattern = Settings.Get<Patterns>().GetPatternByGUID(patternGUID);
			if (CurrentSwatch.SwatchColors.Length < _currentPattern.NbColors)
			{
				int length = (int)(_currentColorZoneCount + _currentPattern.NbColors);
				SwatchManager.Instance.ChangeSwatchColorLength(CurrentSwatch, length);
			}
		}
		this.ActionUserChangedPattern?.Invoke(patternGUID, CurrentSwatch);
		RefreshUIColorVisibilityAndSelection();
	}

	public void ChangeAdvancedModeToggle(bool isAdvanced)
	{
		_advancedMode = isAdvanced;
		if (CurrentStyleItemIndex != 0)
		{
			SetSelectedColorItem(0);
		}
		RefreshUIColorVisibilityAndSelection();
	}

	public void RefreshUISize()
	{
		RectTransform component = PanelToCheckForFocus.GetComponent<RectTransform>();
		if (UIColorWidget.CurrentWidgetIndex == ColorWidgetTypes.Palettes || PanelSurfaces.activeInHierarchy)
		{
			component.anchorMin = PanelPaletteContainer.anchorMin;
			component.anchorMax = PanelPaletteContainer.anchorMax;
			component.anchoredPosition = PanelPaletteContainer.anchoredPosition;
			component.sizeDelta = PanelPaletteContainer.sizeDelta;
			component.pivot = PanelPaletteContainer.pivot;
		}
		else
		{
			component.anchorMin = PanelSmallContainer.anchorMin;
			component.anchorMax = PanelSmallContainer.anchorMax;
			component.anchoredPosition = PanelSmallContainer.anchoredPosition;
			component.sizeDelta = PanelSmallContainer.sizeDelta;
			component.pivot = PanelSmallContainer.pivot;
		}
	}
}
