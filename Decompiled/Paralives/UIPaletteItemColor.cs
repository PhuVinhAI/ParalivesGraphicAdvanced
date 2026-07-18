using Setting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPaletteItemColor : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public UIPaletteItem UIPaletteItem;

	public Button DeleteButton;

	public Image ColorButton;

	private PaletteColor _paletteColor { get; set; }

	public bool IsHovered { get; set; }

	public void OnPointerEnter(PointerEventData eventData)
	{
		IsHovered = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		IsHovered = false;
	}

	public void Init(PaletteColor paletteColor)
	{
		_paletteColor = paletteColor;
		ColorButton.color = paletteColor.Color;
		UpdateVisual();
	}

	public void OnChangeColor()
	{
		UI.Get<UIColorPicker>().Show(ColorButton.color, OnColorChanged, forceAlphaTo1: false, ColorWidgetAllowed.NoPalettes);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (Input.GetKey(KeyCode.LeftArrow))
		{
			UIPaletteItem.OnReorderColor(this, -1);
		}
		else if (Input.GetKey(KeyCode.RightArrow))
		{
			UIPaletteItem.OnReorderColor(this, 1);
		}
		else
		{
			OnChangeColor();
		}
	}

	public void OnColorChanged(Color color, ulong paletteColorID)
	{
		_paletteColor.Color = color;
		ColorButton.color = color;
	}

	public void UpdateVisual()
	{
		DeleteButton.gameObject.SetActive(IsHovered);
	}

	public PaletteColor GetColor()
	{
		return _paletteColor;
	}
}
