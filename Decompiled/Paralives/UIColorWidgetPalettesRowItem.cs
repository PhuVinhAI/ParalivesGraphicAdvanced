using Setting;

public class UIColorWidgetPalettesRowItem : UIListItemBase
{
	public UIList PaletteColorList;

	private ulong _paletteGUID;

	public void Init(UIColorWidgetPalettes colorWidgetUI, ulong palette)
	{
		PaletteColorList.DeactivateAndPoolAllItems();
		_paletteGUID = palette;
		PaletteColor[] paletteColors = SwatchManager.SwatchSettings.PaletteColors;
		foreach (PaletteColor paletteColor in paletteColors)
		{
			if (paletteColor.Palette == palette)
			{
				PaletteColorList.CreateItem<UIColorWidgetPalettesColorItem>().Init(colorWidgetUI, paletteColor);
			}
		}
	}
}
