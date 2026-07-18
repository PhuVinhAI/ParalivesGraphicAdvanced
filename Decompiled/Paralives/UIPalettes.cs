using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIPalettes : UIWindow
{
	[Header("References")]
	public UIPaletteItem PaletteSectionModel;

	public Transform AddPaletteButton;

	private Dictionary<ulong, UIPaletteItem> _loadedPalettes = new Dictionary<ulong, UIPaletteItem>();

	public override void Back()
	{
		Hide();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Palette[] palettes = SwatchManager.SwatchSettings.Palettes;
		foreach (Palette palette in palettes)
		{
			if (!_loadedPalettes.ContainsKey(palette.GUID))
			{
				UIPaletteItem uIPaletteItem = Object.Instantiate(PaletteSectionModel, PaletteSectionModel.transform.parent);
				uIPaletteItem.name = "Palette " + palette.DisplayName;
				uIPaletteItem.gameObject.SetActive(value: true);
				uIPaletteItem.Init(this, palette);
				AddPaletteButton.SetAsLastSibling();
				_loadedPalettes[palette.GUID] = uIPaletteItem;
			}
			_loadedPalettes[palette.GUID].UpdateColors();
		}
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, UIPaletteItem> loadedPalette in _loadedPalettes)
		{
			bool flag = false;
			palettes = SwatchManager.SwatchSettings.Palettes;
			for (int i = 0; i < palettes.Length; i++)
			{
				if (palettes[i].GUID == loadedPalette.Key)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(loadedPalette.Key);
			}
		}
		foreach (ulong item in list)
		{
			Object.Destroy(_loadedPalettes[item].gameObject);
			_loadedPalettes.Remove(item);
		}
		list.Clear();
	}

	public void OnAddPalette()
	{
		Palette palette = new Palette
		{
			GUID = AssetManager.GetNewGUID(),
			DisplayName = "New Palette"
		};
		SwatchManager.Instance.AddPaletteToList(palette);
	}

	public void OnRemovePalette(UIPaletteItem paletteUIToRemove)
	{
		Palette palette = paletteUIToRemove.GetPalette();
		SwatchManager.Instance.RemovePaletteFromList(palette);
	}

	public void OnDuplicatePalette(UIPaletteItem paletteUIToDuplicate)
	{
		Palette palette = paletteUIToDuplicate.GetPalette();
		Palette palette2 = new Palette
		{
			GUID = AssetManager.GetNewGUID(),
			DisplayName = palette.DisplayName
		};
		SwatchManager.Instance.AddPaletteToList(palette2);
	}
}
