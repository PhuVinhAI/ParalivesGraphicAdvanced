using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStyleCreationPattern : MonoBehaviour
{
	public UIStyleCreationItem ColorPickerItemModel;

	public Image PatternImage;

	public GameObject ButtonColor;

	public UISwatchThumbnail SwatchThumbnail;

	public TextMeshProUGUI LabelColorItemName;

	public TranslatedText LabelColorItemTranslatedText;

	private ulong _selectedPattern;

	private int _nbColorsInPattern;

	private Material _patternPreview;

	private UIStyleCreation _uiStyleCreation;

	private List<UIStyleCreationItem> _uiItems = new List<UIStyleCreationItem>();

	private List<UIGenericImageSelectionItemData> _allPatternData = new List<UIGenericImageSelectionItemData>();

	private Patterns _patterns;

	private bool _previousVisible;

	public void Init(UIStyleCreation uiStyleCreation, string[] colorZoneTranslationKeys)
	{
		_patterns = Settings.Get<Patterns>();
		_allPatternData.Clear();
		if (_patternPreview == null)
		{
			_patternPreview = new Material(PatternImage.material);
		}
		PatternImage.material = _patternPreview;
		_uiStyleCreation = uiStyleCreation;
		if (LabelColorItemTranslatedText != null)
		{
			LabelColorItemTranslatedText.Key = colorZoneTranslationKeys[0];
		}
		else
		{
			LabelColorItemName.text = colorZoneTranslationKeys[0];
		}
	}

	public void RefreshPattern(ulong selectedPattern)
	{
		_selectedPattern = selectedPattern;
		ColorPickerItemModel.gameObject.SetActive(value: false);
		foreach (UIStyleCreationItem uiItem in _uiItems)
		{
			Object.Destroy(uiItem.gameObject);
		}
		_uiItems.Clear();
		PatternItem patternByGUID = Settings.Get<Patterns>().GetPatternByGUID(_selectedPattern);
		_nbColorsInPattern = patternByGUID.NbColors;
		_patternPreview.SetTexture("_PatternMask", AssetManager.Instance.GetTexture(patternByGUID.TextureGUID));
		for (int i = 0; i < _nbColorsInPattern; i++)
		{
			if (_uiStyleCreation.CurrentSwatch.SwatchColors.Length > i)
			{
				_patternPreview.SetColor("_Color" + (i + 1), _uiStyleCreation.CurrentSwatch.SwatchColors[i].GetColor());
			}
			UIStyleCreationItem uIStyleCreationItem = Object.Instantiate(ColorPickerItemModel, ColorPickerItemModel.transform.parent);
			uIStyleCreationItem.gameObject.SetActive(value: true);
			uIStyleCreationItem.Init(_uiStyleCreation, i);
			_uiItems.Add(uIStyleCreationItem);
		}
	}

	public void ClickedOnPattern()
	{
		PatternItem[] patternItems = _patterns.PatternItems;
		_allPatternData.Clear();
		PatternItem patternByGUID = _patterns.GetPatternByGUID(_patterns.DefaultPattern);
		_allPatternData.Add(new UIGenericImageSelectionItemData
		{
			GUID = patternByGUID.GUID,
			Sprite = AssetManager.Instance.GetSprite(_patterns.NoPatternIcon)
		});
		Sprite sprite = AssetManager.Instance.GetSprite(_patterns.OverridePatternIcon);
		foreach (PatternItem patternItem in patternItems)
		{
			if (patternItem.GUID == _patterns.DefaultPattern)
			{
				continue;
			}
			ulong swatchGroup = patternItem.SwatchGroup;
			Swatch firstDefaultSwatchForGroup = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(swatchGroup);
			AssetTexture assetTexture = (AssetTexture)AssetManager.Instance.GetAsset(patternItem.TextureGUID);
			Material material = MaterialBuilder.Init().WithShaderType(ShaderType.PatternThumbnailPreview).BuildNew();
			material.SetTexture("_PatternMask", assetTexture.Texture);
			material.SetVector("_TextureSize", new Vector2(128f, 128f));
			for (int j = 0; j < patternItem.NbColors; j++)
			{
				Color value = Color.white;
				if (patternItem.OverrideColors)
				{
					value = firstDefaultSwatchForGroup.SwatchColors[j].GetColor();
				}
				else if (_uiStyleCreation.CurrentSwatch.SwatchColors.Length > j)
				{
					value = _uiStyleCreation.CurrentSwatch.SwatchColors[j].GetColor();
				}
				material.SetColor("_Color" + (j + 1), value);
			}
			_allPatternData.Add(new UIGenericImageSelectionItemData
			{
				GUID = patternItem.GUID,
				Sprite = assetTexture.Sprite,
				MaterialOverride = material,
				OverlaySprite = (patternItem.OverrideColors ? sprite : null),
				Tooltip = (patternItem.OverrideColors ? "This pattern will override your selected colors " : "")
			});
		}
		Settings.Get<Audio>().Swatches.AudioOpenPatternSelection.Play();
		int selectedImageIndex = 0;
		for (int k = 0; k < _allPatternData.Count; k++)
		{
			if (_allPatternData[k].GUID == _selectedPattern)
			{
				selectedImageIndex = k;
			}
		}
		UIGenericImageSelection uIGenericImageSelection = UI.Get<UIGenericImageSelection>(_uiStyleCreation.PlayerOwnerIndex);
		uIGenericImageSelection.HideAction = delegate
		{
			Settings.Get<Audio>().Swatches.AudioClosePatternSelection.Play();
		};
		uIGenericImageSelection.Show("UIGenericImageSelection_ChooseAPattern", _allPatternData.ToArray(), PatternImage.rectTransform, UserChangedPattern, hideOnSelect: false, selectedImageIndex, useAutoRectTransformPlacement: false, 0uL, 0uL);
	}

	private void UserChangedPattern(UIGenericImageSelectionItemData patternSelected)
	{
		if (patternSelected.GUID != _selectedPattern)
		{
			RefreshPattern(patternSelected.GUID);
			_uiStyleCreation.OnUserChangedPattern(patternSelected.GUID);
			PatternItem patternByGUID = Settings.Get<Patterns>().GetPatternByGUID(patternSelected.GUID);
			if (patternByGUID.OverrideColors)
			{
				ulong swatchGroup = patternByGUID.SwatchGroup;
				Swatch firstDefaultSwatchForGroup = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(swatchGroup);
				OnSwatchSelected(firstDefaultSwatchForGroup);
				UI.Get<UIGenericImageSelection>(_uiStyleCreation.PlayerOwnerIndex).Hide();
			}
			Settings.Get<Audio>().Swatches.AudioSelectPattern.Play();
			Update();
		}
	}

	private void Update()
	{
		if (_uiStyleCreation == null)
		{
			return;
		}
		Swatch currentSwatch = _uiStyleCreation.CurrentSwatch;
		if (currentSwatch != null && currentSwatch.SwatchColors != null)
		{
			int num = Mathf.Min(_nbColorsInPattern, currentSwatch.SwatchColors.Length);
			for (int i = 0; i < num; i++)
			{
				_patternPreview.SetColor("_Color" + (i + 1), currentSwatch.SwatchColors[i].GetColor());
			}
			PatternItem patternByGUID = _patterns.GetPatternByGUID(_selectedPattern);
			ButtonColor.SetActive(PatternImage.GetComponent<ParaButton>().IsMouseHovered && patternByGUID.SwatchGroup != 0);
			if (ButtonColor.activeInHierarchy && !_previousVisible)
			{
				SwatchThumbnail.ShowThumbnail((SwatchThumbnailType)patternByGUID.NbColors, patternByGUID.SwatchGroup);
				SwatchThumbnail.UpdateThumbnailColors(currentSwatch.GetColors(), currentSwatch.Pattern);
			}
			_previousVisible = ButtonColor.activeInHierarchy;
		}
	}

	public void OnButtonColorClicked(RectTransform rectTransform)
	{
		PatternItem patternByGUID = _patterns.GetPatternByGUID(_selectedPattern);
		Settings.Get<Audio>().Swatches.AudioOpenSwatchSelection.Play();
		UI.Get<UISwatchSelection>().Show(patternByGUID.SwatchGroup, 0uL, SwatchColorZoneCount.OneColor, SwatchThumbnailType.Auto, _uiStyleCreation.CurrentSwatch.GetColors(), null, 0uL, null, rectTransform, OnSwatchSelected, null, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: false, allowEdit: false);
	}

	public void OnSwatchSelected(Swatch swatch)
	{
		int num = Mathf.Min(_nbColorsInPattern, swatch.SwatchColors.Length);
		for (int i = 0; i < num; i++)
		{
			_uiStyleCreation.CurrentSwatch.SwatchColors[0].Color = swatch.SwatchColors[i].GetColor();
		}
		SwatchThumbnail.UpdateThumbnailColors(_uiStyleCreation.CurrentSwatch.GetColors(), _uiStyleCreation.CurrentSwatch.Pattern);
		_uiStyleCreation.InvokeStyleChange();
	}

	public void ShowColorZoneNameChoices()
	{
		ColorZoneName[] colorZoneNames = Settings.Get<Swatches>().ColorZoneNames;
		UIContextMenuItemData[] array = new UIContextMenuItemData[colorZoneNames.Length + 1];
		ColorZoneNameCreationData creationData = new ColorZoneNameCreationData(TranslationManager.Get("ColorZoneName_NewZoneColor"));
		ColorZoneName newColorZoneName = new ColorZoneName();
		newColorZoneName.GUID = AssetManager.GetNewGUID();
		array[0] = new UIContextMenuItemData
		{
			ItemName = "Create New Color Zone Name",
			ClickAction = delegate
			{
				UI.Get<UIInspectorPopup>(0).Show(creationData, "UIInspectorPopup_AddNewColorZoneName", null, null, delegate
				{
					newColorZoneName.DisplayName = creationData.NewColorZoneName;
					SwatchManager.Instance.AddColorZoneNameToList(newColorZoneName);
					ChangeZoneName(newColorZoneName.DisplayName, newColorZoneName.GUID);
				}, UIInspectorPopup.UIInspectorPopupPosition.Center, hideOnOutsideClick: true, doesNotNeedToChangeField: true);
			}
		};
		for (int num = 1; num < array.Length; num++)
		{
			ColorZoneName colorZoneName = colorZoneNames[num - 1];
			array[num] = new UIContextMenuItemData
			{
				ItemName = colorZoneName.DisplayName,
				IsOn = (LabelColorItemName.text == colorZoneName.DisplayName),
				ClickAction = delegate
				{
					ChangeZoneName(colorZoneName.DisplayName, colorZoneName.GUID);
				}
			};
		}
		UI.Get<UIContextMenuWidget>().Show(GetComponent<RectTransform>(), showSearchBox: true, "Color Zone Names", array);
	}

	private void ChangeZoneName(string newName, ulong guid)
	{
		if (LabelColorItemName != null)
		{
			LabelColorItemName.text = newName;
		}
		_uiStyleCreation.SetColorZoneName(guid, 0);
	}
}
