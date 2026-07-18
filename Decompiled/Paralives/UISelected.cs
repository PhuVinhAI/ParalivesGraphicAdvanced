using System;
using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISelected : UIWindow
{
	[Header("Base Elements")]
	public GameObject Separator;

	public GameObject Button;

	public GameObject SwatchWidget;

	public GameObject ToggleButton;

	public GameObject TextWidget;

	public GameObject ButtonWithText;

	public GameObject ButtonUpDown;

	[Header("References")]
	public Transform ButtonParent;

	public GameObject CloseButton;

	public GameObject ButtonValidate;

	public GameObject ThumbnailObject;

	public Image Thumbnail;

	public TranslatedText ItemName;

	private List<GameObject> _instantiatedElements = new List<GameObject>();

	private List<(ParaToggle Target, Func<int, bool> IsOn)> _toggleElementsToUpdate = new List<(ParaToggle, Func<int, bool>)>();

	private (ulong itemGUID, Color[] colors) _previousThumbnailData;

	private (ulong itemGUID, Color[] colors) _currentThumbnailData;

	private GameObject _selectedObject;

	private int _selectedSubEntity = -1;

	private bool _selectedDisabledStatus;

	private bool _selectedFenceStatus;

	private bool _isMovingLot;

	private GameObject _selectedObjectLastFrame;

	private UISelectedButton.UISelectedButtonClicked _confirmLotMovement;

	private UISelectedButton.UISelectedButtonClicked _cancelLotMovement;

	private bool _thumbnailIsNotDefaultAsset;

	public bool SelectedSegmentSideA { get; set; }

	public override void Back()
	{
		if (!(_selectedObject != null))
		{
			return;
		}
		if (_isMovingLot)
		{
			_cancelLotMovement?.Invoke(base.PlayerOwnerIndex);
			return;
		}
		if (_selectedObject.TryGetComponent<ItemObjectRoot>(out var component) && !component.IsLotMovementItem)
		{
			base.PlayerOwner.Player.ItemSelected = null;
			ItemMeshReference[] componentsInChildren = _selectedObject.GetComponentsInChildren<ItemMeshReference>();
			foreach (ItemMeshReference item in componentsInChildren)
			{
				ItemManager.Instance.DirtyMaterials.Add(item);
			}
		}
		if (_selectedObject.GetComponent<SegmentWallObject>() != null)
		{
			base.PlayerOwner.Player.SegmentSelected = null;
			SegmentManager.Instance.DirtyMaterials.AddUnique(_selectedObject.GetComponent<SegmentWallObject>());
		}
		if (_selectedObject.GetComponent<ZoneWallPlatformObject>() != null)
		{
			base.PlayerOwner.Player.PlatformSelected = null;
			ZoneManager.Instance.DirtyPlatformMaterials.Add(_selectedObject.GetComponent<ZoneWallPlatformObject>());
		}
		_selectedObject = null;
		_selectedSubEntity = -1;
		_selectedDisabledStatus = false;
		_selectedObjectLastFrame = null;
		ClosePopups();
	}

	public void ClosePopups()
	{
		UI.GetOrNull<UISwatchSelection>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIGenericImageSelection>(base.PlayerOwnerIndex)?.Hide();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		foreach (var item in _toggleElementsToUpdate)
		{
			item.Target.IsOn = item.IsOn(base.PlayerOwnerIndex);
		}
		if (_selectedObject == null || !_selectedObject.activeInHierarchy)
		{
			Back();
		}
		else
		{
			UpdateThumbnail();
		}
		UpdateThumbnailColors();
	}

	private void UpdateThumbnail()
	{
		if (_selectedObject == _selectedObjectLastFrame)
		{
			return;
		}
		ThumbnailObject.SetActive(value: false);
		if (_selectedObject.TryGetComponent<ItemObjectRoot>(out var component))
		{
			if (component.IsLotMovementItem)
			{
				ItemName.Key = "UISelected_LotPlacement";
			}
			else
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(component.CatalogueGUID);
				ItemName.Key = itemByGUID.TranslationKey;
				_currentThumbnailData = (itemGUID: component.CatalogueGUID, colors: component.Colors);
				ThumbnailObject.SetActive(value: true);
				ClearThumbnail();
				Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetItemThumbnailPath(component.CatalogueGUID));
				bool flag = SwatchManager.Instance.GetFirstDefaultSwatchForItem(component.CatalogueGUID)?.HasSameColors(component.Colors) ?? false;
				bool flag2 = _previousThumbnailData.itemGUID != _currentThumbnailData.itemGUID || _previousThumbnailData.colors != _currentThumbnailData.colors;
				if (thumbnailAtPath == null || !flag)
				{
					if (flag2)
					{
						_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
						ItemThumbnailManager.Instance.CreateRequest(component.CatalogueGUID, OnThumbnailCreated, component.Colors, 0, writeFile: false);
					}
				}
				else
				{
					_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
					Thumbnail.sprite = thumbnailAtPath;
					_thumbnailIsNotDefaultAsset = true;
				}
			}
		}
		if (_selectedObject.TryGetComponent<SegmentWallObject>(out var component2))
		{
			SegmentWallSectionObject segmentWallSectionObject = component2.WallSections[_selectedSubEntity];
			ThumbnailObject.SetActive(value: true);
			if (_selectedFenceStatus)
			{
				_currentThumbnailData = (itemGUID: segmentWallSectionObject.FenceGUID, colors: segmentWallSectionObject.FenceColors);
				ClearThumbnail();
				Sprite thumbnailAtPath2 = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetFenceThumbnailPath(segmentWallSectionObject.FenceGUID));
				FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(segmentWallSectionObject.FenceGUID);
				ItemName.Key = fenceByGUID.TranslationKey;
				bool flag3 = SwatchManager.SwatchSettings.GetSwatchByGUID(fenceByGUID.DefaultSwatch)?.HasSameColors(segmentWallSectionObject.FenceColors) ?? false;
				bool flag4 = _previousThumbnailData.itemGUID != _currentThumbnailData.itemGUID || _previousThumbnailData.colors != _currentThumbnailData.colors;
				if (thumbnailAtPath2 == null || !flag3)
				{
					if (flag4)
					{
						_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
						FenceThumbnailManager.Instance.CreateRequest(segmentWallSectionObject.FenceGUID, segmentWallSectionObject.FenceColors, OnThumbnailCreated, writeFile: false);
					}
				}
				else
				{
					_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
					Thumbnail.sprite = thumbnailAtPath2;
					_thumbnailIsNotDefaultAsset = true;
				}
			}
			else
			{
				ulong num = (SelectedSegmentSideA ? segmentWallSectionObject.SurfaceSideAGUID : segmentWallSectionObject.SurfaceSideBGUID);
				Color[] array = (SelectedSegmentSideA ? segmentWallSectionObject.ColorsSideA : segmentWallSectionObject.ColorsSideB);
				_currentThumbnailData = (itemGUID: num, colors: array);
				ClearThumbnail();
				Sprite thumbnailAtPath3 = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSurfaceThumbnailPath(num));
				bool flag5 = _previousThumbnailData.itemGUID != _currentThumbnailData.itemGUID || _previousThumbnailData.colors != _currentThumbnailData.colors;
				Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(num);
				ItemName.Key = Settings.Get<BuildModeCatalogTags>().GetTagsText(surfaceByGUID.BuildModeTags);
				bool flag6 = SwatchManager.SwatchSettings.GetSwatchByGUID(surfaceByGUID.DefaultSwatch)?.HasSameColors(array) ?? false;
				if (thumbnailAtPath3 == null || !flag6)
				{
					if (flag5)
					{
						_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
						SurfaceThumbnailManager.Instance.CreateRequest(num, OnThumbnailCreated, array, writeFile: false);
					}
				}
				else
				{
					_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
					Thumbnail.sprite = thumbnailAtPath3;
					_thumbnailIsNotDefaultAsset = true;
				}
			}
		}
		if (_selectedObject.TryGetComponent<ZoneWallPlatformObject>(out var component3))
		{
			ThumbnailObject.SetActive(value: true);
			ClearThumbnail();
			Sprite thumbnailAtPath4 = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSurfaceThumbnailPath(component3.SurfaceGUID));
			_currentThumbnailData = (itemGUID: component3.SurfaceGUID, colors: component3.Colors);
			bool flag7 = _previousThumbnailData.itemGUID != _currentThumbnailData.itemGUID || _previousThumbnailData.colors != _currentThumbnailData.colors;
			Surface surfaceByGUID2 = Settings.Get<Surfaces>().GetSurfaceByGUID(component3.SurfaceGUID);
			ItemName.Key = Settings.Get<BuildModeCatalogTags>().GetTagsText(surfaceByGUID2.BuildModeTags);
			bool flag8 = SwatchManager.SwatchSettings.GetSwatchByGUID(surfaceByGUID2.DefaultSwatch)?.HasSameColors(component3.Colors) ?? false;
			if (thumbnailAtPath4 == null || !flag8)
			{
				if (flag7)
				{
					_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
					SurfaceThumbnailManager.Instance.CreateRequest(component3.SurfaceGUID, OnThumbnailCreated, component3.Colors, writeFile: false);
				}
			}
			else
			{
				_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
				Thumbnail.sprite = thumbnailAtPath4;
				_thumbnailIsNotDefaultAsset = true;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ItemName.GetComponent<RectTransform>());
		_selectedObjectLastFrame = _selectedObject;
	}

	public void UpdateThumbnailColors()
	{
		if (_selectedObject == null)
		{
			return;
		}
		if (_selectedObject.TryGetComponent<ItemObjectRoot>(out var component) && !component.IsLotMovementItem)
		{
			Color[] array = ((component.PreviewColors == null) ? component.Colors : component.PreviewColors);
			_currentThumbnailData = (itemGUID: component.CatalogueGUID, colors: array);
			if (SwatchManager.Instance.CompareColors(_currentThumbnailData.colors, _previousThumbnailData.colors))
			{
				return;
			}
			_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
			ItemThumbnailManager.Instance.CreateRequest(component.CatalogueGUID, OnThumbnailCreated, array, 0, writeFile: false);
		}
		if (_selectedObject.TryGetComponent<SegmentWallObject>(out var component2))
		{
			SegmentWallSectionObject segmentWallSectionObject = component2.WallSections[_selectedSubEntity];
			if (_selectedFenceStatus)
			{
				Color[] item = ((segmentWallSectionObject.PreviewColors == null) ? segmentWallSectionObject.FenceColors : segmentWallSectionObject.PreviewColors);
				_currentThumbnailData = (itemGUID: segmentWallSectionObject.FenceGUID, colors: item);
				if (SwatchManager.Instance.CompareColors(_currentThumbnailData.colors, _previousThumbnailData.colors))
				{
					return;
				}
				_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
				FenceThumbnailManager.Instance.CreateRequest(segmentWallSectionObject.FenceGUID, segmentWallSectionObject.FenceColors, OnThumbnailCreated, writeFile: false);
			}
			else
			{
				ulong num = (SelectedSegmentSideA ? segmentWallSectionObject.SurfaceSideAGUID : segmentWallSectionObject.SurfaceSideBGUID);
				Color[] array2 = ((segmentWallSectionObject.PreviewColors != null) ? segmentWallSectionObject.PreviewColors : (SelectedSegmentSideA ? segmentWallSectionObject.ColorsSideA : segmentWallSectionObject.ColorsSideB));
				_currentThumbnailData = (itemGUID: num, colors: array2);
				if (SwatchManager.Instance.CompareColors(_currentThumbnailData.colors, _previousThumbnailData.colors))
				{
					return;
				}
				_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
				SurfaceThumbnailManager.Instance.CreateRequest(num, OnThumbnailCreated, array2, writeFile: false);
			}
		}
		if (_selectedObject.TryGetComponent<ZoneWallPlatformObject>(out var component3))
		{
			_currentThumbnailData = (itemGUID: component3.SurfaceGUID, colors: component3.Colors);
			if (!SwatchManager.Instance.CompareColors(_currentThumbnailData.colors, _previousThumbnailData.colors))
			{
				_previousThumbnailData = (itemGUID: _currentThumbnailData.itemGUID, colors: _currentThumbnailData.colors);
				SurfaceThumbnailManager.Instance.CreateRequest(component3.SurfaceGUID, OnThumbnailCreated, component3.Colors, writeFile: false);
			}
		}
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, Color[] colors)
	{
		ClearThumbnail();
		Thumbnail.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		_thumbnailIsNotDefaultAsset = true;
	}

	public bool IsDifferentObject(GameObject testItem)
	{
		bool num = testItem != _selectedObject;
		if (num)
		{
			ClosePopups();
		}
		return num;
	}

	public bool IsDifferentSegmentSection(int testSubEntity)
	{
		bool num = testSubEntity != _selectedSubEntity;
		if (num)
		{
			ClosePopups();
		}
		return num;
	}

	public bool IsDifferentDisabledStatus(bool testStatus)
	{
		bool num = testStatus != _selectedDisabledStatus;
		if (num)
		{
			ClosePopups();
		}
		return num;
	}

	public bool IsDifferentFenceStatus(bool testStatus)
	{
		bool num = testStatus != _selectedFenceStatus;
		if (num)
		{
			ClosePopups();
		}
		return num;
	}

	public bool IsDifferentSegmentSide(bool testStatus)
	{
		bool flag = false;
		UISwatchSelection orNull = UI.GetOrNull<UISwatchSelection>(base.PlayerOwnerIndex);
		if (orNull != null)
		{
			flag = orNull.IsVisible;
		}
		if (flag)
		{
			return false;
		}
		bool num = testStatus != SelectedSegmentSideA;
		if (num)
		{
			ClosePopups();
		}
		return num;
	}

	private void SetupButtons(List<UISelectedElement> listElements, GameObject selectedObject, int playerIndex)
	{
		_selectedObject = selectedObject;
		foreach (GameObject instantiatedElement in _instantiatedElements)
		{
			UnityEngine.Object.Destroy(instantiatedElement);
		}
		_instantiatedElements.Clear();
		_toggleElementsToUpdate.Clear();
		foreach (UISelectedElement listElement in listElements)
		{
			GameObject gameObject = null;
			switch (listElement.ElementType)
			{
			case UISelectedElementType.Separator:
				gameObject = UnityEngine.Object.Instantiate(Separator);
				break;
			case UISelectedElementType.Text:
				gameObject = UnityEngine.Object.Instantiate(TextWidget);
				gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "A";
				break;
			case UISelectedElementType.ToggleButton:
			{
				UISelectedToggle uISelectedToggle = (UISelectedToggle)listElement;
				gameObject = UnityEngine.Object.Instantiate(ToggleButton);
				gameObject.GetComponent<ParaToggle>().IsOn = uISelectedToggle.IsOn;
				gameObject.GetComponent<Image>().sprite = AssetManager.Instance.GetSprite(listElement.ButtonSpriteGUID);
				_toggleElementsToUpdate.Add((gameObject.GetComponent<ParaToggle>(), uISelectedToggle.ShouldBeOnForPlayer));
				break;
			}
			case UISelectedElementType.Swatch:
			{
				Swatch currentSwatch = ((UISelectedSwatchButton)listElement).CurrentSwatch;
				SwatchThumbnailType thumbnailType = ((UISelectedSwatchButton)listElement).ThumbnailType;
				ulong swatchGroupGUID = ((UISelectedSwatchButton)listElement).SwatchGroupGUID;
				gameObject = UnityEngine.Object.Instantiate(SwatchWidget);
				gameObject.GetComponentInChildren<UISwatchThumbnail>().ShowThumbnail(thumbnailType, swatchGroupGUID);
				gameObject.GetComponentInChildren<UISwatchThumbnail>().UpdateThumbnailColors(currentSwatch.GetColors(), 0uL);
				((UISelectedSwatchButton)listElement).Thumbnail = gameObject.GetComponentInChildren<UISwatchThumbnail>();
				break;
			}
			case UISelectedElementType.TextureSelection:
			case UISelectedElementType.Float3Slider:
			case UISelectedElementType.FloorOrientation:
				gameObject = UnityEngine.Object.Instantiate(Button);
				gameObject.GetComponent<Image>().sprite = AssetManager.Instance.GetSprite(listElement.ButtonSpriteGUID);
				listElement.ButtonRect = gameObject.GetComponent<RectTransform>();
				break;
			case UISelectedElementType.ButtonWithText:
				gameObject = UnityEngine.Object.Instantiate(ButtonWithText);
				gameObject.GetComponentInChildren<TextMeshProUGUI>().text = listElement.ButtonText;
				listElement.ButtonRect = gameObject.GetComponent<RectTransform>();
				break;
			case UISelectedElementType.ButtonUpDown:
			{
				gameObject = UnityEngine.Object.Instantiate(ButtonUpDown, ButtonParent);
				Image[] componentsInChildren = gameObject.GetComponentsInChildren<Image>();
				if (componentsInChildren != null && componentsInChildren[6] != null)
				{
					componentsInChildren[6].sprite = AssetManager.Instance.GetSprite(listElement.ButtonSpriteGUID);
				}
				break;
			}
			default:
				gameObject = UnityEngine.Object.Instantiate(Button);
				gameObject.GetComponent<Image>().sprite = AssetManager.Instance.GetSprite(listElement.ButtonSpriteGUID);
				listElement.ButtonRect = gameObject.GetComponent<RectTransform>();
				break;
			}
			if (gameObject.GetComponent<TooltipOpenerSimple>() != null)
			{
				gameObject.GetComponent<TooltipOpenerSimple>().TranslationKeyOfTextToShow = listElement.TooltipTranslationKey;
			}
			gameObject.transform.SetParent(ButtonParent);
			gameObject.SetActive(value: true);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			if (listElement.HasDelegate())
			{
				AttachDelegate(playerIndex, listElement, gameObject);
			}
			_instantiatedElements.Add(gameObject);
		}
	}

	private static void AttachDelegate(int playerIndex, UISelectedElement element, GameObject newElement)
	{
		Button component = newElement.GetComponent<Button>();
		if ((bool)component)
		{
			component.onClick.AddListener(delegate
			{
				element.ElementInteraction(playerIndex);
			});
			return;
		}
		ParaButton component2 = newElement.GetComponent<ParaButton>();
		if ((bool)component2)
		{
			component2.ButtonClick.AddListener(delegate
			{
				element.ElementInteraction(playerIndex);
			});
			return;
		}
		if ((bool)newElement.GetComponent<ParaToggle>())
		{
			newElement.GetComponent<ParaToggle>().ButtonClick.AddListener(delegate
			{
				element.ElementInteraction(playerIndex);
			});
			return;
		}
		ParaButton[] componentsInChildren = newElement.GetComponentsInChildren<ParaButton>();
		if (componentsInChildren != null && componentsInChildren.Length == 2)
		{
			componentsInChildren[0].ButtonClick.AddListener(delegate
			{
				element.ElementInteraction(playerIndex, 0);
			});
			componentsInChildren[1].ButtonClick.AddListener(delegate
			{
				element.ElementInteraction(playerIndex, 1);
			});
		}
	}

	public void SetupSegmentButtons(GameObject segmentObject, int selectedSubSection, bool sideA, int playerIndex, UISelectedButton.UISelectedButtonClicked OnDeleteClicked, UISelectedButton.UISelectedButtonClicked OnDeleteWallClicked, UISelectedButtonUpDown.UISelectedButtonUpClicked OnRaiseWallHeightClicked, UISelectedButtonUpDown.UISelectedButtonDownClicked OnLowerWallHeightClicked, UISelectedButtonUpDown.UISelectedButtonUpClicked OnIncreaseWallThicknessClicked, UISelectedButtonUpDown.UISelectedButtonDownClicked OnDecreaseWallThicknessClicked, UISelectedSwatchButton.UISelectedSwatchEdited OnSwatchEdited, UISelectedSwatchButton.UISelectedSwatchPreviewed OnSwatchPreview, Swatch currentSwatch, ulong defaultSwatch, Color[] currentColors, ulong swatchGroup, SwatchColorZoneCount colorZoneCount, SwatchThumbnailType swatchThumbnailType, ulong[] colorZoneNames, string nameForNewSwathGroup, UISelectedSwatchButton.UISelectedDefaultSwatchChanged onDefaultSwatchChanged, UISelectedSwatchButton.UISelectedColorZoneNameChanged onColorZoneNameChanged, UISelectedSwatchButton.UISelectedSwatchGroupChanged onSwatchGroupChanged, UISelectedSwatchButton.UISelectedSwatchThumbnailChanged onSwatchThumbnailChanged, bool isDisabledWallSelected, UISelectedButton.UISelectedButtonClicked OnRestoreWallClicked, UISelectedButton.UISelectedButtonClicked OnReplaceFenceWithWall, bool segmentHasFence, bool segmentIsFence, bool segmentHasMultipleSections, List<UIContextMenuItemData> showMoreItems)
	{
		_selectedSubEntity = selectedSubSection;
		_selectedDisabledStatus = isDisabledWallSelected;
		SelectedSegmentSideA = sideA;
		_selectedFenceStatus = segmentHasFence;
		List<UISelectedElement> list = new List<UISelectedElement>();
		UIIcons uIIcons = Settings.Get<UIIcons>();
		if (isDisabledWallSelected)
		{
			list.Add(new UISelectedButton(OnRestoreWallClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.RestoreSectionGUID,
				TooltipTranslationKey = "UISelected_TooltipRestoreWall"
			});
			list.Add(new UISelectedButton(OnDeleteWallClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.DeleteWallGUID,
				TooltipTranslationKey = "UISelected_TooltipDeleteWall"
			});
		}
		else
		{
			list.Add(new UISelectedButtonUpDown(OnRaiseWallHeightClicked, OnLowerWallHeightClicked)
			{
				ElementType = UISelectedElementType.ButtonUpDown,
				ButtonSpriteGUID = uIIcons.WallHeightIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeWallHeight"
			});
			if (!segmentIsFence)
			{
				list.Add(new UISelectedButtonUpDown(OnIncreaseWallThicknessClicked, OnDecreaseWallThicknessClicked)
				{
					ElementType = UISelectedElementType.ButtonUpDown,
					TooltipTranslationKey = "UISelected_TooltipChangeWallThickness",
					ButtonSpriteGUID = uIIcons.WallThicknessIconGUID
				});
			}
			list.Add(new UISelectedElement
			{
				ElementType = UISelectedElementType.Separator
			});
			list.Add(new UISelectedSwatchButton(OnSwatchEdited, OnSwatchPreview, currentSwatch, playerIndex, colorZoneCount, swatchThumbnailType, swatchGroup, currentColors, null, defaultSwatch, null, nameForNewSwathGroup, colorZoneNames, onDefaultSwatchChanged, onColorZoneNameChanged, onSwatchGroupChanged, onSwatchThumbnailChanged)
			{
				ElementType = UISelectedElementType.Swatch,
				TooltipTranslationKey = "UISelected_TooltipSwatch"
			});
			list.Add(new UISelectedElement
			{
				ElementType = UISelectedElementType.Separator
			});
			if (segmentHasMultipleSections)
			{
				list.Add(new UISelectedButton(OnDeleteClicked)
				{
					ElementType = UISelectedElementType.Button,
					ButtonSpriteGUID = uIIcons.DeleteSectionGUID,
					TooltipTranslationKey = "UISelected_TooltipDeleteSection"
				});
			}
			list.Add(new UISelectedButton(OnDeleteWallClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.DeleteWallGUID,
				TooltipTranslationKey = "UISelected_TooltipDeleteWall"
			});
			if (segmentHasFence)
			{
				list.Add(new UISelectedButton(OnReplaceFenceWithWall)
				{
					ElementType = UISelectedElementType.Button,
					ButtonSpriteGUID = uIIcons.TurnFenceBackIntoWall,
					TooltipTranslationKey = "UISelected_TooltipReplaceFenceWithWall"
				});
			}
			if (showMoreItems.Count > 0)
			{
				list.Add(new UISelectedShowMoreButton
				{
					ElementType = UISelectedElementType.Button,
					ButtonSpriteGUID = uIIcons.IconMore,
					TooltipTranslationKey = "UISelected_More",
					ShowMoreItems = showMoreItems
				});
			}
		}
		SetupButtons(list, segmentObject, playerIndex);
	}

	public void UpdateWallsButtons(bool isDisabledWall)
	{
		_selectedDisabledStatus = isDisabledWall;
	}

	public void SetupItemsButtons(GameObject selectedItem, int playerIndex, bool canFlip, bool isInsideWall, bool isLight, bool isMoveLot, ItemTextInstance[] textData, Swatch currentSwatch, Color[] currentColors, ulong[] currentSurfaceOverrides, ulong[] defaultSurfaces, CatalogueItem catalogueItem, ItemMeshInstance[] selectedMeshes, ItemPictureInstance[] pictureData, UISelectedButton.UISelectedButtonClicked OnFlipClicked, UISelectedButton.UISelectedButtonClicked OnFlipWallClicked, UISelectedTextButton.UISelectedTextEdited OnTextChanged, UISelectedSwatchButton.UISelectedSwatchEdited OnSwatchChanged, UISelectedSwatchButton.UISelectedSwatchPreviewed OnSwatchPreview, UISelectedButton.UISelectedButtonClicked OnDeleteClicked, UISelectedButton.UISelectedButtonClicked OnDuplicateClicked, UISelectedButton.UISelectedButtonClicked OnMoveClicked, UISelectedAlternateMeshButton.UISelectedAlternateMeshButtonChanged OnAlternateMeshClicked, UISelectedAlternateMeshButton.UISelectedAlternateMeshButtonHovered OnAlternateMeshHovered, UISelectedAlternateMeshButton.UISelectedAlternateMeshButtonUnhovered OnAlternateMeshUnhovered, UISelectedTextureButton.UISelectedTextureButtonChanged OnTextureChanged, UISelectedTextureButton.UISelectedTexturePreviewed OnTexturePreviewed, UpdateSelectedItemUI.UISelectedPictureFitToggled OnTextureFitChanged, UISelectedFloat3Slider.UISelectedFloat3SliderChanged OnPaddingChanged, UISelectedFloat3Slider.UISelectedFloat3FinishedChanges OnPaddingChangesFinished, UISelectedSkinSelection.UISelectedNewSkinSelected OnSkinChanged, UISelectedButton.UISelectedButtonClicked OnConfirmMoveLot, UISelectedButton.UISelectedButtonClicked OnCancelMoveLot, List<UIContextMenuItemData> showMoreItems, UISelectedSwatchButton.UISelectedDefaultSwatchChanged onDefaultSwatchChanged, UISelectedSwatchButton.UISelectedColorZoneNameChanged onColorZoneNameChanged, UISelectedSwatchButton.UISelectedSwatchGroupChanged onSwatchGroupChanged, UISelectedSwatchButton.UISelectedSwatchThumbnailChanged onSwatchThumbnailChanged, UISelectedButton.UISelectedButtonClicked OnChangeFastTravelDestinationClicked)
	{
		bool flag = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.State == GameStates.Photo;
		List<UISelectedElement> list = new List<UISelectedElement>();
		UIIcons uIIcons = Settings.Get<UIIcons>();
		_isMovingLot = isMoveLot;
		list.Add(new UISelectedButton(OnMoveClicked)
		{
			ElementType = UISelectedElementType.Button,
			ButtonSpriteGUID = uIIcons.MoveIconGUID,
			TooltipTranslationKey = "UISelected_TooltipMoveItem"
		});
		if (!flag && !isMoveLot)
		{
			list.Add(new UISelectedButton(OnDuplicateClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.DuplicateIconGUID,
				TooltipTranslationKey = "UISelected_TooltipDuplicateItem"
			});
		}
		if (canFlip)
		{
			list.Add(new UISelectedButton(OnFlipClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.FlipIconGUID,
				TooltipTranslationKey = "UISelected_TooltipFlipItem"
			});
		}
		if (isInsideWall)
		{
			list.Add(new UISelectedButton(OnFlipWallClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.FlipWallIconGUID,
				TooltipTranslationKey = "UISelected_SwitchRotateWallItem"
			});
		}
		if (isLight)
		{
			list.Add(new UISelectedButton(OnFlipClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.LightIconGUID,
				TooltipTranslationKey = "UISelected_TooltipFlipItem"
			});
		}
		if (!flag || canFlip || isLight || isMoveLot)
		{
			list.Add(new UISelectedElement
			{
				ElementType = UISelectedElementType.Separator
			});
		}
		int num = 0;
		for (int i = 0; i < textData.Length; i++)
		{
			if (textData[i].Editable)
			{
				num++;
				list.Add(new UISelectedTextButton(OnTextChanged, textData[i].Text, textData[i].GUID)
				{
					ElementType = UISelectedElementType.Text,
					TooltipTranslationKey = "UISelected_TooltipEditText"
				});
			}
		}
		ItemObjectRoot component = selectedItem.GetComponent<ItemObjectRoot>();
		if (catalogueItem.HasSwatches && !isMoveLot)
		{
			ulong num2 = catalogueItem.SwatchGroup;
			if (num2 == 0L)
			{
				num2 = component.DefaultSwatchGroup;
			}
			list.Add(new UISelectedSwatchButton(OnSwatchChanged, OnSwatchPreview, currentSwatch, playerIndex, catalogueItem.SwatchColorZoneCount, catalogueItem.SwatchThumbnailType, num2, currentColors, currentSurfaceOverrides, catalogueItem.DefaultSwatch, defaultSurfaces, catalogueItem.DisplayName, catalogueItem.ColorZoneNames.ToUlongArray(), onDefaultSwatchChanged, onColorZoneNameChanged, onSwatchGroupChanged, onSwatchThumbnailChanged)
			{
				ElementType = UISelectedElementType.Swatch,
				TooltipTranslationKey = "UISelected_TooltipSwatch"
			});
		}
		if (Settings.Get<Skins>().ItemShowEditSkin && component.GetValidSkinsAsContextMenuItems(null).Length != 0)
		{
			list.Add(new UISelectedSkinSelection(OnSkinChanged, component, playerIndex)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.EditIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeSkin"
			});
		}
		List<UnityEngine.Object> children = component.GetChildren<ItemObjectSpawner>();
		if (children != null && children.Count > 0)
		{
			list.Add(new UISelectedItemSpawnerGroupSelection(component)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.EditIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeSpawnerGroup"
			});
		}
		if (Settings.Get<Collectibles>().ShowEditionTool)
		{
			List<UnityEngine.Object> children2 = component.GetChildren<ItemObjectCommunityBundle>();
			if (children2 != null && children2.Count > 0)
			{
				list.Add(new UISelectedItemCommunityBundleGroupSelection(component)
				{
					ElementType = UISelectedElementType.Button,
					ButtonSpriteGUID = uIIcons.EditIconGUID,
					TooltipTranslationKey = "UISelected_TooltipChangeCommunityBundleGroup"
				});
			}
		}
		if (Settings.Get<LotItemLayers>().ItemShowsEditLotLayerItem)
		{
			list.Add(new UISelectedLotItemLayerSelection(component)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.EditIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeItemLayer"
			});
		}
		if (Settings.Get<FastTravelMethods>().ItemsShowFastTravelDestinationSetup)
		{
			list.Add(new UISelectedButton(OnChangeFastTravelDestinationClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.EditIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeItemFastTravelDestination"
			});
		}
		if (Settings.Get<Skills>().SetupHighSkillPortraits)
		{
			list.Add(new UISelectedHighSkillPortraitSelection(component)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.EditIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeItemHighestSkillPortrait"
			});
		}
		bool flag2 = false;
		List<int> list2 = new List<int>();
		for (int j = 0; j < selectedMeshes.Length; j++)
		{
			ItemMeshInstance meshData = selectedMeshes[j];
			if (meshData.HasPadding)
			{
				flag2 = true;
				list.Add(new UISelectedFloat3Slider(OnPaddingChanged, OnPaddingChangesFinished, meshData)
				{
					ElementType = UISelectedElementType.Float3Slider,
					ButtonSpriteGUID = uIIcons.ChangePaddingGUID,
					TooltipTranslationKey = "UISelected_TooltipChangePadding"
				});
			}
			CatalogueItemMeshPart partForIndex = catalogueItem.GetPartForIndex(meshData.MeshIndex);
			if (partForIndex != null && !list2.Contains(meshData.MeshIndex) && !partForIndex.UsesIndexOfAnotherMeshGroup)
			{
				list2.Add(meshData.MeshIndex);
				ulong buttonSpriteGUID = uIIcons.EditIconGUID;
				if (partForIndex.IconOverrideGUID != 0L)
				{
					buttonSpriteGUID = partForIndex.IconOverrideGUID;
				}
				list.Add(new UISelectedAlternateMeshButton(OnAlternateMeshClicked, OnAlternateMeshHovered, OnAlternateMeshUnhovered, catalogueItem, meshData.MeshIndex, playerIndex, meshData.MeshAssetGUID)
				{
					ElementType = UISelectedElementType.TextureSelection,
					ButtonSpriteGUID = buttonSpriteGUID,
					TooltipTranslationKey = "UISelected_TooltipAlternateMesh"
				});
			}
		}
		for (int k = 0; k < pictureData.Length; k++)
		{
			int index = k;
			UISelectedTextureButton uISelectedTextureButton = new UISelectedTextureButton(OnTextureChanged, OnTexturePreviewed, pictureData[k].GUID, playerIndex, pictureData[k].TextureGUID)
			{
				ElementType = UISelectedElementType.TextureSelection,
				ButtonSpriteGUID = uIIcons.PictureIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeTexture"
			};
			list.Add(uISelectedTextureButton);
			if (base.PlayerOwner.Player.ToOpenFrameUI)
			{
				base.PlayerOwner.Player.ToOpenFrameUI = false;
				uISelectedTextureButton.ElementInteraction(playerIndex);
			}
			if (pictureData[k].CanFit && (pictureData.Length > 1 || !pictureData[k].IsRoot))
			{
				list.Add(new UISelectedButton(delegate(int playerIndex2)
				{
					OnTextureFitChanged(pictureData[index].GUID, playerIndex2);
				})
				{
					ElementType = UISelectedElementType.Button,
					ButtonSpriteGUID = uIIcons.ToggleFitIconGUID,
					TooltipTranslationKey = "UISelected_TooltipToggleFit"
				});
			}
		}
		if (!flag && !isMoveLot)
		{
			if (num + currentSwatch.SwatchColors.Length + pictureData.Length > 0 || flag2)
			{
				list.Add(new UISelectedElement
				{
					ElementType = UISelectedElementType.Separator
				});
			}
			list.Add(new UISelectedButton(OnDeleteClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.DeleteIconGUID,
				TooltipTranslationKey = "UISelected_TooltipDeleteItem"
			});
		}
		if (isMoveLot)
		{
			list.Add(new UISelectedButton(OnCancelMoveLot)
			{
				ElementType = UISelectedElementType.ButtonWithText,
				ButtonText = TranslationManager.Get("UIBuildModeCancelMoveItem_Cancel"),
				TooltipTranslationKey = "UISelected_CancelLotMovement"
			});
			if (showMoreItems.Count > 0)
			{
				list.Add(new UISelectedElement
				{
					ElementType = UISelectedElementType.Separator
				});
			}
			_confirmLotMovement = OnConfirmMoveLot;
		}
		if (showMoreItems.Count > 0)
		{
			list.Add(new UISelectedShowMoreButton
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.IconMore,
				TooltipTranslationKey = "UISelected_More",
				ShowMoreItems = showMoreItems
			});
		}
		SetupButtons(list, selectedItem, playerIndex);
	}

	public void SetupFloorsButtons(GameObject selectedFloor, int playerIndex, Swatch currentSwatch, ulong defaultSwatch, ulong swatchGroupGUID, Color[] currentColors, ulong[] colorZoneNames, float currentOrientation, float[] allOrientations, bool disabledButVisible, UISelectedButton.UISelectedButtonClicked OnDeleteClicked, UISelectedSwatchButton.UISelectedSwatchEdited OnSwatchEdited, UISelectedSwatchButton.UISelectedSwatchPreviewed OnSwatchPreview, UISelectedFloorOrientationButton.UISelectedFloorOrientationChanged OnOrientationChanged, UISelectedFloorOrientationButton.UISelectedFloorOrientationFinishedChanges OnOrientationChangesFinished, UISelectedSwatchButton.UISelectedDefaultSwatchChanged onDefaultSwatchChanged, UISelectedSwatchButton.UISelectedColorZoneNameChanged onColorZoneNameChanged, UISelectedSwatchButton.UISelectedSwatchGroupChanged onSwatchGroupChanged, UISelectedSwatchButton.UISelectedSwatchThumbnailChanged onSwatchThumbnailChanged, UISelectedButton.UISelectedButtonClicked OnRestorePlatformClicked, UISelectedButton.UISelectedButtonClicked OnDuplicatePlatform, UISelectedButtonUpDown.UISelectedButtonUpClicked OnRaisePlatform, UISelectedButtonUpDown.UISelectedButtonDownClicked OnLowerPlatform)
	{
		Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(selectedFloor.GetComponent<ZoneWallPlatformObject>().SurfaceGUID);
		UIIcons uIIcons = Settings.Get<UIIcons>();
		List<UISelectedElement> list = new List<UISelectedElement>();
		if (disabledButVisible)
		{
			list.Add(new UISelectedButton(OnRestorePlatformClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = uIIcons.RestoreSectionGUID,
				TooltipTranslationKey = "UISelected_TooltipRestorePlatform"
			});
		}
		else
		{
			list.Add(new UISelectedButton(OnDeleteClicked)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = Settings.Get<UIIcons>().DeleteIconGUID,
				TooltipTranslationKey = "UISelected_TooltipDeleteFloor"
			});
			list.Add(new UISelectedSwatchButton(OnSwatchEdited, OnSwatchPreview, currentSwatch, playerIndex, surfaceByGUID.SwatchColorZoneCount, surfaceByGUID.SwatchThumbnailType, swatchGroupGUID, currentColors, null, defaultSwatch, null, surfaceByGUID.DisplayName, colorZoneNames, onDefaultSwatchChanged, onColorZoneNameChanged, onSwatchGroupChanged, onSwatchThumbnailChanged)
			{
				ElementType = UISelectedElementType.Swatch,
				TooltipTranslationKey = "UISelected_TooltipSwatch"
			});
			list.Add(new UISelectedFloorOrientationButton(OnOrientationChanged, OnOrientationChangesFinished, currentOrientation, allOrientations)
			{
				ElementType = UISelectedElementType.FloorOrientation,
				ButtonSpriteGUID = Settings.Get<UIIcons>().RotateFloorIconGUID,
				TooltipTranslationKey = "UISelected_TooltipChangeFloorOrientation"
			});
			list.Add(new UISelectedButton(OnDuplicatePlatform)
			{
				ElementType = UISelectedElementType.Button,
				ButtonSpriteGUID = Settings.Get<UIIcons>().DuplicateIconGUID,
				TooltipTranslationKey = "UISelected_TooltipDuplicateFloor"
			});
			if (!base.PlayerOwner.Player.PlatformSelected.IsCeiling)
			{
				list.Add(new UISelectedButtonUpDown(OnRaisePlatform, OnLowerPlatform)
				{
					ElementType = UISelectedElementType.ButtonUpDown,
					TooltipTranslationKey = "UISelected_TooltipChangePlatformHeight",
					ButtonSpriteGUID = uIIcons.ChangePlatformHeightIconGUID
				});
			}
		}
		SetupButtons(list, selectedFloor, playerIndex);
	}

	public void OnButtonClose()
	{
		if (_isMovingLot)
		{
			_confirmLotMovement?.Invoke(base.PlayerOwnerIndex);
			_isMovingLot = false;
		}
		else
		{
			Back();
			_selectedObject = null;
		}
	}

	protected override void OnHide()
	{
		base.OnHide();
		ClosePopups();
		_selectedObject = null;
	}

	private void ClearThumbnail()
	{
		if (_thumbnailIsNotDefaultAsset && !(Thumbnail.sprite == null))
		{
			if (Thumbnail.sprite.texture != null)
			{
				UnityEngine.Object.Destroy(Thumbnail.sprite.texture);
			}
			UnityEngine.Object.Destroy(Thumbnail.sprite);
		}
	}

	public void ClearObject()
	{
		_selectedObject = null;
	}
}
