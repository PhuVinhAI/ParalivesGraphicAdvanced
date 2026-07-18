using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UISwatchList : UIList
{
	public RectTransform SwatchContainer;

	public UISwatchItem SwatchItemModel;

	public Transform AddSwatchButton;

	public Slider SliderOpacity;

	public RectTransform RectTransformSwatchGrid;

	public RectTransform RectTransformVerticalLayoutGroup;

	private ulong _swatchGroupGUID;

	private bool _isGlobal;

	private SwatchColorZoneCount _swatchColorZoneCount;

	private SwatchThumbnailType _swatchThumbnailType;

	private int _playerOwnerIndex;

	private bool _supportsPatterns;

	private ulong _currentPatternGUID;

	private bool _allowAdd = true;

	private bool _allowEdit = true;

	private SwatchColor[] _selectedSwatchColors;

	private ulong _defaultSwatch;

	private ulong[] _defaultSurfaces;

	private string _nameForNewSwathGroup;

	private int _indexOfFirstUserCreatedSwatch = -1;

	private ulong[] _colorZoneNames;

	public UISwatchSelection UISwatchSelection { get; set; }

	public float PreviousOpacityValue { get; private set; }

	public int PlayerOwnerIndex => _playerOwnerIndex;

	public bool HasOpacity => PreviousOpacityValue >= 0f;

	public bool HasSurfaceOverrides { get; private set; }

	public ulong SelectedSwatchGUID { get; set; }

	public event UISwatchSelection.UserSelectedSwatch ActionUserSelectedSwatch;

	public event UISwatchSelection.UserPreviewSwatch ActionUserPreviewSwatch;

	public event UISwatchSelection.UserSelectedSwatch ActionUserNewSwatch;

	public event UISwatchSelection.UserSelectedSwatch ActionUserSelectCurrentSwatch;

	public event UISwatchSelection.UserChangedOpacity ActionUserChangedOpacity;

	public event UISwatchSelection.UserChangedPattern ActionUserChangedPattern;

	public event UIStyleCreation.UserChangedColorZoneName ActionUserChangedColorZoneName;

	public event UIStyleCreation.UserCancelSwatchEdit ActionUserCancelSwatchEdit;

	private void Awake()
	{
		SwatchItemModel.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (Swatches.SwatchListModDirty)
		{
			Init(_swatchGroupGUID, _swatchThumbnailType, _swatchColorZoneCount);
		}
	}

	public void InitList(int playerOwnerIndex, ulong groupGUID, ulong selectedSwatchGUID, SwatchColorZoneCount colorZoneCount, SwatchThumbnailType swatchThumbnailType, UISwatchSelection.UserSelectedSwatch userSelectedSwatchCallback, UIStyleCreation.UserCancelSwatchEdit userCancelSwatchEditCallback, float currentOpacity = -1f, UISwatchSelection.UserChangedOpacity userChangedOpacityCallback = null, bool supportsPatterns = false, UISwatchSelection.UserChangedPattern userChangedPatternCallback = null, ulong currentPatternGUID = 0uL, bool allowAdd = true, bool allowEdit = true, bool isGlobal = false, UISwatchSelection swatchSelection = null, Color[] colors = null, ulong[] surfaceOverrrides = null, ulong defaultSwatch = 0uL, ulong[] defaultSurfaces = null, string nameForNewSwathGroup = "", ulong[] colorZoneNames = null, UIStyleCreation.UserChangedColorZoneName userChangeColorZoneName = null)
	{
		SelectedSwatchGUID = selectedSwatchGUID;
		_playerOwnerIndex = playerOwnerIndex;
		HasSurfaceOverrides = surfaceOverrrides != null;
		if (colors != null)
		{
			if (surfaceOverrrides == null || surfaceOverrrides.Length < colors.Length)
			{
				surfaceOverrrides = new ulong[colors.Length];
			}
			SwatchColor[] array = new SwatchColor[colors.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new SwatchColor
				{
					GUID = AssetManager.GetNewGUID(),
					Color = colors[i],
					SurfaceOverride = surfaceOverrrides[i]
				};
			}
			_selectedSwatchColors = array;
		}
		if (!SwatchManager.Instance.SwatchGroupExists(groupGUID))
		{
			groupGUID = 0uL;
		}
		_nameForNewSwathGroup = nameForNewSwathGroup;
		_isGlobal = isGlobal;
		if (_colorZoneNames != null && _swatchGroupGUID != groupGUID)
		{
			_colorZoneNames = null;
		}
		if (colorZoneNames != null)
		{
			_colorZoneNames = colorZoneNames;
		}
		_supportsPatterns = supportsPatterns;
		_currentPatternGUID = currentPatternGUID;
		_allowAdd = allowAdd;
		_allowEdit = allowEdit;
		_defaultSwatch = defaultSwatch;
		_defaultSurfaces = defaultSurfaces;
		UISwatchSelection = swatchSelection;
		this.ActionUserCancelSwatchEdit = userCancelSwatchEditCallback;
		this.ActionUserSelectedSwatch = userSelectedSwatchCallback;
		this.ActionUserChangedOpacity = userChangedOpacityCallback;
		this.ActionUserChangedPattern = userChangedPatternCallback;
		this.ActionUserChangedColorZoneName = userChangeColorZoneName;
		PreviousOpacityValue = currentOpacity;
		SliderOpacity.gameObject.SetActive(HasOpacity);
		if (HasOpacity)
		{
			SliderOpacity.value = currentOpacity;
		}
		AddSwatchButton.gameObject.SetActive(_allowAdd);
		if (_swatchGroupGUID != groupGUID || _swatchThumbnailType != swatchThumbnailType || _swatchColorZoneCount != colorZoneCount || Swatches.SwatchListModDirty)
		{
			Init(groupGUID, swatchThumbnailType, colorZoneCount);
		}
		else
		{
			RefreshList();
		}
		_swatchGroupGUID = groupGUID;
		_swatchColorZoneCount = colorZoneCount;
		_swatchThumbnailType = swatchThumbnailType;
	}

	public void Init(ulong swatchGroup, SwatchThumbnailType thumbnailType, SwatchColorZoneCount colorZoneCount)
	{
		DeactivateAndPoolAllItems();
		if (swatchGroup == 0L)
		{
			return;
		}
		List<Swatch> list = new List<Swatch>();
		List<Swatch> list2 = new List<Swatch>();
		Swatch[] allSwatches = SwatchManager.SwatchSettings.AllSwatches;
		foreach (Swatch swatch in allSwatches)
		{
			if (swatch.SwatchGroup == swatchGroup)
			{
				if (swatch.CustomModGUID != 0L && swatch.CustomModGUID != ModManager.MainModGUID)
				{
					list.Add(swatch);
					continue;
				}
				if (swatch.UserCreated)
				{
					list2.Add(swatch);
					continue;
				}
				UISwatchItem uISwatchItem = CreateItem<UISwatchItem>();
				uISwatchItem.Init(this, swatch, colorZoneCount, thumbnailType, swatchGroup, _defaultSwatch == swatch.GUID);
				uISwatchItem.SelectedImage.SetActive(SelectedSwatchGUID == swatch.GUID);
				uISwatchItem.UISwatchThumbnailPrefab.UpdateDefaultIcon(swatch.GUID == _defaultSwatch);
			}
		}
		foreach (Swatch item in list)
		{
			if (_indexOfFirstUserCreatedSwatch == -1)
			{
				_indexOfFirstUserCreatedSwatch = base.CurrentItems.Count - 1;
			}
			UISwatchItem uISwatchItem2 = CreateItem<UISwatchItem>();
			uISwatchItem2.Init(this, item, colorZoneCount, thumbnailType, swatchGroup, _defaultSwatch == item.GUID);
			uISwatchItem2.SelectedImage.SetActive(SelectedSwatchGUID == item.GUID);
			uISwatchItem2.UISwatchThumbnailPrefab.UpdateDefaultIcon(item.GUID == _defaultSwatch);
		}
		foreach (Swatch item2 in list2)
		{
			if (_indexOfFirstUserCreatedSwatch == -1)
			{
				_indexOfFirstUserCreatedSwatch = base.CurrentItems.Count - 1;
			}
			UISwatchItem uISwatchItem3 = CreateItem<UISwatchItem>();
			uISwatchItem3.Init(this, item2, colorZoneCount, thumbnailType, swatchGroup, _defaultSwatch == item2.GUID);
			uISwatchItem3.SelectedImage.SetActive(SelectedSwatchGUID == item2.GUID);
			uISwatchItem3.UISwatchThumbnailPrefab.UpdateDefaultIcon(item2.GUID == _defaultSwatch);
		}
		AddSwatchButton.SetAsLastSibling();
		Invoke("RebuildLayout", 0f);
		Swatches.SwatchListModDirty = false;
	}

	private void RebuildLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransformSwatchGrid);
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransformVerticalLayoutGroup);
		if (_isGlobal)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(UI.GetOrNull<UICharacterCreator>(PlayerOwnerIndex).UICharacterCreatorContextualList.ActiveCharacterCreatorGlobalSwatches.RectTransform);
		}
		if (UISwatchSelection != null)
		{
			UISwatchSelection.ShouldPlace = true;
		}
	}

	public void RefreshList()
	{
		foreach (UISwatchItem currentItem in base.CurrentItems)
		{
			currentItem.SelectedImage.SetActive(SelectedSwatchGUID == currentItem.Swatch.GUID);
			currentItem.UISwatchThumbnailPrefab.UpdateDefaultIcon(currentItem.Swatch.GUID == _defaultSwatch);
		}
	}

	public void RemoveItemFromList(Swatch swatchRemoved)
	{
		for (int num = base.CurrentItems.Count - 1; num >= 0; num--)
		{
			if (((UISwatchItem)base.CurrentItems[num]).Swatch == swatchRemoved)
			{
				DeactivateAndPoolItemAtIndex(num);
			}
		}
		RebuildLayout();
	}

	public void OnMoveSwatch(UISwatchItem swatchItem, int increment)
	{
		int index = base.CurrentItems.IndexOf(swatchItem) + increment;
		UISwatchItem uISwatchItem = (UISwatchItem)base.CurrentItems[index];
		(Swatch, int) swatchAndIndexByGUID = SwatchManager.SwatchSettings.GetSwatchAndIndexByGUID(swatchItem.Swatch.GUID);
		(Swatch, int) swatchAndIndexByGUID2 = SwatchManager.SwatchSettings.GetSwatchAndIndexByGUID(uISwatchItem.Swatch.GUID);
		if (uISwatchItem != swatchItem && swatchAndIndexByGUID.Item1.UserCreated == swatchAndIndexByGUID2.Item1.UserCreated)
		{
			SwatchManager.Instance.SwitchSwatches(swatchAndIndexByGUID.Item2, swatchAndIndexByGUID2.Item2);
			(swatchItem.Swatch, _) = swatchAndIndexByGUID;
			(uISwatchItem.Swatch, _) = swatchAndIndexByGUID2;
			RefreshList();
		}
	}

	public void OnButtonClicked(UISwatchItem uiSwatchItem)
	{
		Settings.Get<Audio>().Swatches.AudioItemChangeColorSelectSwatch.Play();
		OnSwatchChanged(uiSwatchItem.Swatch);
		if (ModManager.Instance.ModBeingEdited != 0 && Input.GetKey(KeyCode.LeftAlt))
		{
			RefreshList();
		}
		else if (!_isGlobal)
		{
			UISwatchSelection.Hide();
		}
	}

	public void OnSwatchPreview(Swatch swatch, bool fromHover = false, bool fromDisable = false)
	{
		this.ActionUserPreviewSwatch?.Invoke(swatch, fromHover, fromDisable);
	}

	private void OnSwatchChanged(Swatch swatch)
	{
		if (!Input.GetKey(KeyCode.LeftAlt))
		{
			SelectedSwatchGUID = swatch.GUID;
		}
		else
		{
			_defaultSwatch = swatch.GUID;
		}
		RefreshList();
		_selectedSwatchColors = swatch.SwatchColors;
		this.ActionUserSelectedSwatch?.Invoke(swatch);
	}

	public void SwatchChange(Swatch swatch)
	{
		SelectedSwatchGUID = swatch.GUID;
		RefreshList();
		_selectedSwatchColors = swatch.SwatchColors;
	}

	public void OnAddSwatch()
	{
		if (!_allowAdd)
		{
			return;
		}
		Settings.Get<Audio>().Swatches.AudioCreateSwatch.Play();
		if (_swatchGroupGUID == 0L)
		{
			SwatchGroup swatchGroup = new SwatchGroup();
			swatchGroup.GUID = AssetManager.GetNewGUID();
			swatchGroup.DisplayName = _nameForNewSwathGroup;
			SwatchManager.Instance.AddSwatchGroupToList(swatchGroup);
			UISwatchSelection.ChangeSwatchGroup(swatchGroup);
		}
		SwatchColor[] array = new SwatchColor[Mathf.Max((int)(_swatchColorZoneCount + 1), _selectedSwatchColors.Length)];
		for (int i = 0; i < array.Length; i++)
		{
			if (i < _selectedSwatchColors.Length)
			{
				array[i] = _selectedSwatchColors[i].Copy();
				continue;
			}
			array[i] = new SwatchColor
			{
				GUID = AssetManager.GetNewGUID(),
				Color = Color.white
			};
		}
		Swatch swatch = new Swatch
		{
			GUID = AssetManager.GetNewGUID(),
			SwatchColors = array,
			SwatchGroup = _swatchGroupGUID,
			Pattern = _currentPatternGUID
		};
		swatch.UserCreated = ModManager.Instance.ModBeingEdited == 0;
		swatch.CustomModGUID = ModManager.Instance.ModBeingEdited;
		SwatchManager.Instance.AddSwatchToList(swatch);
		UISwatchItem uISwatchItem = ((!swatch.UserCreated && (swatch.CustomModGUID == 0L || swatch.CustomModGUID == ModManager.MainModGUID) && _indexOfFirstUserCreatedSwatch != -1) ? CreateItemAtIndex<UISwatchItem>(_indexOfFirstUserCreatedSwatch++) : CreateItem<UISwatchItem>());
		uISwatchItem.Init(this, swatch, _swatchColorZoneCount, _swatchThumbnailType, _swatchGroupGUID, isDefault: false);
		AddSwatchButton.SetAsLastSibling();
		SelectedSwatchGUID = swatch.GUID;
		this.ActionUserSelectCurrentSwatch?.Invoke(swatch);
		this.ActionUserNewSwatch?.Invoke(swatch);
		UI.Get<UIStyleCreation>(_playerOwnerIndex).Show(this, swatch, OnSwatchChanged, _supportsPatterns, swatch.Pattern, OnPatternChanged, _swatchColorZoneCount, _swatchThumbnailType, _colorZoneNames, this.ActionUserCancelSwatchEdit, this.ActionUserChangedColorZoneName, newSwatch: true, _selectedSwatchColors, _defaultSurfaces);
		RefreshList();
		RebuildLayout();
	}

	public void OnModifySwatch(UISwatchItem uiSwatchItem)
	{
		if (_allowEdit)
		{
			Settings.Get<Audio>().Swatches.AudioEditSwatch.Play();
			SelectedSwatchGUID = uiSwatchItem.Swatch.GUID;
			this.ActionUserSelectCurrentSwatch?.Invoke(uiSwatchItem.Swatch);
			RefreshList();
			UI.Get<UIStyleCreation>(_playerOwnerIndex).Show(this, uiSwatchItem.Swatch, OnSwatchChanged, _supportsPatterns, uiSwatchItem.Swatch.Pattern, OnPatternChanged, _swatchColorZoneCount, _swatchThumbnailType, _colorZoneNames, this.ActionUserCancelSwatchEdit, this.ActionUserChangedColorZoneName, newSwatch: false, uiSwatchItem.Swatch.SwatchColors.Copy(), _defaultSurfaces);
		}
	}

	public void OnDuplicateSwatch(UISwatchItem uiSwatchItem)
	{
		if (_allowEdit)
		{
			Swatch swatch = uiSwatchItem.Swatch;
			Swatch swatch2 = new Swatch
			{
				GUID = AssetManager.GetNewGUID(),
				SwatchColors = swatch.SwatchColors.Copy(),
				SwatchGroup = swatch.SwatchGroup,
				Pattern = swatch.Pattern,
				UserCreated = swatch.UserCreated
			};
			swatch2.UserCreated = true;
			SwatchManager.Instance.AddSwatchToList(swatch2);
			UISwatchItem uISwatchItem = ((!swatch2.UserCreated && _indexOfFirstUserCreatedSwatch != -1) ? CreateItemAtIndex<UISwatchItem>(_indexOfFirstUserCreatedSwatch++) : CreateItem<UISwatchItem>());
			uISwatchItem.Init(this, swatch2, _swatchColorZoneCount, _swatchThumbnailType, _swatchGroupGUID, isDefault: false);
			AddSwatchButton.SetAsLastSibling();
			SelectedSwatchGUID = swatch2.GUID;
			this.ActionUserSelectCurrentSwatch?.Invoke(swatch2);
			UI.Get<UIStyleCreation>(_playerOwnerIndex).Show(this, swatch2, OnSwatchChanged, _supportsPatterns, swatch.Pattern, OnPatternChanged, _swatchColorZoneCount, _swatchThumbnailType, _colorZoneNames, this.ActionUserCancelSwatchEdit, this.ActionUserChangedColorZoneName, newSwatch: true, _selectedSwatchColors, _defaultSurfaces);
			_selectedSwatchColors = swatch2.SwatchColors;
			RefreshList();
			RebuildLayout();
			Settings.Get<Audio>().Swatches.AudioCreateSwatch.Play();
		}
	}

	public void OnRemoveSwatch(UISwatchItem uiSwatchItem)
	{
		if (_allowEdit)
		{
			SwatchManager.Instance.RemoveSwatchFromList(uiSwatchItem.Swatch);
			UIStyleCreation orNull = UI.GetOrNull<UIStyleCreation>(_playerOwnerIndex);
			if (orNull != null && orNull.IsVisible)
			{
				orNull.Hide();
			}
			RemoveItemFromList(uiSwatchItem.Swatch);
		}
	}

	public void ChangeSwatchGroup(ulong groupGUID)
	{
		if (_swatchGroupGUID != groupGUID)
		{
			Init(groupGUID, _swatchThumbnailType, _swatchColorZoneCount);
		}
		_swatchGroupGUID = groupGUID;
	}

	public void ChangeSwatchThumbnailType(SwatchThumbnailType thumbnailType)
	{
		_swatchThumbnailType = thumbnailType;
		RefreshList();
		foreach (UISwatchItem currentItem in base.CurrentItems)
		{
			currentItem.UISwatchThumbnailPrefab.ShowThumbnail(_swatchThumbnailType, _swatchGroupGUID, currentItem.Swatch.GUID == _defaultSwatch, currentItem.Swatch.UserCreated);
			currentItem.UISwatchThumbnailPrefab.UpdateThumbnailColors(currentItem.Swatch.GetColors(), currentItem.Swatch.Pattern);
		}
	}

	public void OnChangeNameOnNullArray(ulong colorZoneName, int index)
	{
		if (_colorZoneNames == null)
		{
			_colorZoneNames = new ulong[(int)(_swatchColorZoneCount + 1)];
		}
		_colorZoneNames[index] = colorZoneName;
	}

	public void OnSliderOpacityChangedByUser()
	{
		this.ActionUserChangedOpacity?.Invoke(SliderOpacity.value);
	}

	public void OnSliderOpacityChangedByUserEnd()
	{
		this.ActionUserChangedOpacity?.Invoke(SliderOpacity.value, PreviousOpacityValue, IsLastValue: true);
		PreviousOpacityValue = SliderOpacity.value;
	}

	public void RefreshSelected(ulong selectedGUID)
	{
		SelectedSwatchGUID = selectedGUID;
		RefreshList();
	}

	public void OnPatternChanged(ulong patternGUID, Swatch swatch)
	{
		_currentPatternGUID = patternGUID;
		this.ActionUserChangedPattern?.Invoke(patternGUID, swatch);
	}

	public void QuickUpdate()
	{
		SelectedSwatchGUID = 0uL;
		RefreshList();
		RebuildLayout();
	}

	public void SetSwatchPreview(UISwatchSelection.UserPreviewSwatch previewAction)
	{
		this.ActionUserPreviewSwatch = previewAction;
	}

	public void OnNewSwatch(UISwatchSelection.UserSelectedSwatch newSwatch)
	{
		this.ActionUserNewSwatch = newSwatch;
	}

	public void OnSelectedCurrentSwatch(UISwatchSelection.UserSelectedSwatch selectedSwatch)
	{
		this.ActionUserSelectCurrentSwatch = selectedSwatch;
	}

	public void OnDisable()
	{
		this.ActionUserChangedOpacity = null;
		this.ActionUserChangedPattern = null;
		this.ActionUserChangedColorZoneName = null;
		this.ActionUserNewSwatch = null;
		this.ActionUserSelectCurrentSwatch = null;
		OnSwatchPreview(null, fromHover: false, fromDisable: true);
	}
}
