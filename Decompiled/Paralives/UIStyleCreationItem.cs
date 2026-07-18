using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStyleCreationItem : MonoBehaviour
{
	public ParaToggle ParaToggle;

	public Image ImageColor;

	public TextMeshProUGUI LabelColorItemName;

	public TranslatedText LabelColorItemTranslatedText;

	public GameObject ColorZoneNameIcon;

	private UIStyleCreation _uiColorPicker;

	public int ColorItemIndex { get; private set; }

	public Color Color => _uiColorPicker.CurrentSwatch.SwatchColors[ColorItemIndex].GetColor();

	public void Init(UIStyleCreation uiColorPicker, int index, bool showLabelAbove = false, string translationKey = "", int defaultCount = 0)
	{
		_uiColorPicker = uiColorPicker;
		ColorItemIndex = index;
		if (LabelColorItemName != null)
		{
			if (showLabelAbove)
			{
				LabelColorItemName.transform.SetAsFirstSibling();
			}
			else
			{
				LabelColorItemName.transform.SetAsLastSibling();
			}
			if (LabelColorItemTranslatedText != null)
			{
				LabelColorItemTranslatedText.Key = translationKey;
				if (defaultCount > 0)
				{
					LabelColorItemTranslatedText.SetParameters(defaultCount.ToString());
				}
			}
			else
			{
				LabelColorItemName.text = translationKey;
			}
		}
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		ColorZoneNameIcon.SetActive(flag && _uiColorPicker.HasChangeColorZoneNameDeletage());
	}

	private void LateUpdate()
	{
		if (_uiColorPicker.IsVisible && _uiColorPicker.CurrentSwatch != null && ColorItemIndex < _uiColorPicker.CurrentSwatch.SwatchColors.Length)
		{
			ImageColor.color = new Color(Color.r, Color.g, Color.b, 1f);
			ParaToggle.IsOn = _uiColorPicker.CurrentStyleItemIndex == ColorItemIndex;
		}
	}

	public void OnItemClicked()
	{
		_uiColorPicker.SetSelectedColorItem(ColorItemIndex);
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
			ItemName = TranslationManager.Get("ColorZoneName_CreateNew"),
			ClickAction = delegate
			{
				UI.Get<UIInspectorPopup>(0).Show(creationData, "UIInspectorPopup_AddNewColorZoneName", null, null, delegate
				{
					ColorZoneName[] array2 = colorZoneNames;
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i].DisplayName == creationData.NewColorZoneName)
						{
							UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_ColorZoneWithNameExistError", null, 0uL);
							return;
						}
					}
					newColorZoneName.DisplayName = creationData.NewColorZoneName;
					SwatchManager.Instance.AddColorZoneNameToList(newColorZoneName);
					ChangeZoneName(newColorZoneName.DisplayName, newColorZoneName.GUID);
				}, UIInspectorPopup.UIInspectorPopupPosition.Center, hideOnOutsideClick: true, doesNotNeedToChangeField: true);
			}
		};
		for (int num = 1; num < array.Length; num++)
		{
			ColorZoneName colorzoneName = colorZoneNames[num - 1];
			string translationValue = TranslationManager.Get(colorzoneName.TranslationKey);
			array[num] = new UIContextMenuItemData
			{
				ItemName = translationValue,
				IsOn = (LabelColorItemName.text == translationValue),
				ClickAction = delegate
				{
					ChangeZoneName(translationValue, colorzoneName.GUID);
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
		_uiColorPicker.SetColorZoneName(guid, ColorItemIndex);
	}
}
