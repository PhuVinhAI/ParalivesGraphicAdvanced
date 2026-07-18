using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIColorWidgetSpecializedColorWheel : UIColorWidgetBase
{
	public RectTransform ColorWheel;

	public Image ColorWheelImage;

	public RectTransform ColorWheelCursor;

	public Transform BaseColorParent;

	public UIColorWidgetSpecializedColorWheelItem BaseColorModel;

	private Material _specializedColorMaterialWidget;

	private SpecializedColorWheel _colorWheel;

	public SpecializedColor CurrentSpecializedColor { get; set; }

	public Vector2 CurrentNormalizedTexturePosition { get; set; }

	private void OnDestroy()
	{
		Object.Destroy(_specializedColorMaterialWidget);
	}

	public void InitSpecializedWheel(SpecializedColorWheel colorWheel, SpecializedColor defaultSpecializedColor, Vector2? startingPosition)
	{
		if (_specializedColorMaterialWidget == null)
		{
			_specializedColorMaterialWidget = new Material(ColorWheelImage.material);
		}
		ColorWheelImage.material = _specializedColorMaterialWidget;
		_colorWheel = colorWheel;
		foreach (Transform item in BaseColorParent)
		{
			item.gameObject.SetActive(value: false);
		}
		if (defaultSpecializedColor == null)
		{
			defaultSpecializedColor = colorWheel.SpecializedColors[0];
		}
		for (int i = 0; i < colorWheel.SpecializedColors.Length; i++)
		{
			if (BaseColorParent.childCount > i)
			{
				BaseColorParent.GetChild(i).GetComponent<UIColorWidgetSpecializedColorWheelItem>().Init(this, colorWheel.SpecializedColors[i], colorWheel.SpecializedColors[i] == defaultSpecializedColor);
				BaseColorParent.GetChild(i).gameObject.SetActive(value: true);
				continue;
			}
			UIColorWidgetSpecializedColorWheelItem uIColorWidgetSpecializedColorWheelItem = Object.Instantiate(BaseColorModel, BaseColorParent);
			uIColorWidgetSpecializedColorWheelItem.gameObject.SetActive(value: true);
			uIColorWidgetSpecializedColorWheelItem.transform.SetAsLastSibling();
			uIColorWidgetSpecializedColorWheelItem.Init(this, colorWheel.SpecializedColors[i], colorWheel.SpecializedColors[i] == defaultSpecializedColor);
		}
		if (startingPosition.HasValue)
		{
			ColorWheelCursor.anchoredPosition = ColorWheel.sizeDelta * startingPosition.Value;
			CurrentNormalizedTexturePosition = Vector2.one * startingPosition.Value;
		}
		else
		{
			ColorWheelCursor.anchoredPosition = ColorWheel.sizeDelta * 0.5f;
			CurrentNormalizedTexturePosition = Vector2.one * 0.5f;
		}
		if (defaultSpecializedColor != null)
		{
			SetBaseColor(defaultSpecializedColor);
		}
	}

	private void SetBaseColor(SpecializedColor color)
	{
		_specializedColorMaterialWidget.SetColor("_Color0", color.Color0);
		_specializedColorMaterialWidget.SetColor("_Color1", color.Color1);
		_specializedColorMaterialWidget.SetColor("_Color2", color.Color2);
		_specializedColorMaterialWidget.SetColor("_Color3", color.Color3);
		CurrentSpecializedColor = color;
	}

	public void SpecializedColorClicked(SpecializedColor color)
	{
		foreach (Transform item in BaseColorParent)
		{
			item.GetComponent<UIColorWidgetSpecializedColorWheelItem>().Selected.SetActive(value: false);
		}
		Color newColor = ColorExtensions.BiliniearInterpolateColor(CurrentSpecializedColor.Color0, CurrentSpecializedColor.Color1, CurrentSpecializedColor.Color2, CurrentSpecializedColor.Color3, CurrentNormalizedTexturePosition);
		OnUserChangedRGB(newColor, 0uL);
		SetBaseColor(color);
	}

	public void OnColorWheelDragged()
	{
		if (Input.GetMouseButton(0))
		{
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ColorWheel, Input.mousePosition, base.UICamera, out localPoint))
			{
				float num = ColorWheel.sizeDelta.x / 2f;
				float num2 = ColorWheel.sizeDelta.y / 2f;
				Vector2 vector = new Vector2(localPoint.x / num / 2f + 0.5f, localPoint.y / num2 / 2f + 0.5f);
				CurrentNormalizedTexturePosition = new Vector2(Mathf.Clamp(vector.x, 0f, 1f), Mathf.Clamp(vector.y, 0f, 1f));
				Settings.Get<Audio>().Swatches.AudioDragSpecializedColorWheel.Play(new AudioUserActionData
				{
					Float = (vector.x + vector.y) / 2f,
					Vector2 = vector
				});
				ColorWheelCursor.anchoredPosition = new Vector2(ColorWheel.sizeDelta.x * CurrentNormalizedTexturePosition.x, ColorWheel.sizeDelta.y * CurrentNormalizedTexturePosition.y);
				Color newColor = ColorExtensions.BiliniearInterpolateColor(CurrentSpecializedColor.Color0, CurrentSpecializedColor.Color1, CurrentSpecializedColor.Color2, CurrentSpecializedColor.Color3, CurrentNormalizedTexturePosition);
				OnUserChangedRGB(newColor, 0uL);
			}
		}
	}
}
