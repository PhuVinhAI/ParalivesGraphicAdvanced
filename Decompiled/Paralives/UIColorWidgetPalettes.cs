using Setting;

public class UIColorWidgetPalettes : UIColorWidgetBase
{
	public UIList PalettesList;

	public override void UpdateColor(HSVColor color)
	{
		PalettesList.DeactivateAndPoolAllItems();
		Palette[] palettes = SwatchManager.SwatchSettings.Palettes;
		foreach (Palette palette in palettes)
		{
			PalettesList.CreateItem<UIColorWidgetPalettesRowItem>().Init(this, palette.GUID);
		}
	}

	public void OnColorClicked(PaletteColor paletteColor)
	{
		OnUserChangedRGB(paletteColor.Color, paletteColor.GUID);
	}
}
