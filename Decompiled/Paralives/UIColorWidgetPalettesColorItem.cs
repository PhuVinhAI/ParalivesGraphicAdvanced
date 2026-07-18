using Setting;
using UnityEngine.UI;

public class UIColorWidgetPalettesColorItem : UIListItemBase
{
	public Image Image;

	private UIColorWidgetPalettes _uiColorWidgetPalettes;

	private PaletteColor _paletteColor;

	public void Init(UIColorWidgetPalettes uiColorWidgetPalettes, PaletteColor paletteColor)
	{
		_uiColorWidgetPalettes = uiColorWidgetPalettes;
		_paletteColor = paletteColor;
		UpdateColor();
	}

	public void UpdateColor()
	{
		Image.color = _paletteColor.Color;
	}

	protected override void OnClick()
	{
		_uiColorWidgetPalettes.OnColorClicked(_paletteColor);
	}
}
