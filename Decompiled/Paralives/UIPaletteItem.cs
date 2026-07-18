using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;

public class UIPaletteItem : MonoBehaviour
{
	public TMP_InputField LabelPaletteName;

	public GameObject PaletteItems;

	public UIPaletteItemColor PaletteItemModel;

	public Transform AddColorButton;

	private Palette _palette;

	private UIPalettes _uiPalettes;

	private List<PaletteColor> _paletteColors;

	private Dictionary<ulong, UIPaletteItemColor> _loadedColors = new Dictionary<ulong, UIPaletteItemColor>();

	public void Init(UIPalettes uiPalettes, Palette palette)
	{
		_palette = palette;
		LabelPaletteName.text = palette.DisplayName;
		UpdateColors();
		_uiPalettes = uiPalettes;
		PaletteColor[] paletteColors = SwatchManager.SwatchSettings.PaletteColors;
		foreach (PaletteColor paletteColor in paletteColors)
		{
			if (paletteColor.Palette == _palette.GUID)
			{
				_paletteColors.Add(paletteColor);
			}
		}
	}

	public void UpdateColors()
	{
		foreach (PaletteColor paletteColor in _paletteColors)
		{
			if (!_loadedColors.ContainsKey(paletteColor.GUID))
			{
				UIPaletteItemColor uIPaletteItemColor = Object.Instantiate(PaletteItemModel, PaletteItems.transform);
				uIPaletteItemColor.gameObject.SetActive(value: true);
				uIPaletteItemColor.Init(paletteColor);
				_loadedColors[paletteColor.GUID] = uIPaletteItemColor;
				AddColorButton.SetAsLastSibling();
			}
			_loadedColors[paletteColor.GUID].UpdateVisual();
		}
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, UIPaletteItemColor> loadedColor in _loadedColors)
		{
			bool flag = false;
			foreach (PaletteColor paletteColor2 in _paletteColors)
			{
				if (paletteColor2.GUID == loadedColor.Key)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(loadedColor.Key);
			}
		}
		foreach (ulong item in list)
		{
			Object.Destroy(_loadedColors[item].gameObject);
			_loadedColors.Remove(item);
		}
		list.Clear();
	}

	public void OnAddColor()
	{
		PaletteColor paletteColor = new PaletteColor
		{
			GUID = AssetManager.GetNewGUID(),
			DisplayName = "NewColor",
			Color = Color.white,
			Palette = _palette.GUID
		};
		SwatchManager.Instance.AddPaletteColorToList(paletteColor);
	}

	public void OnRemoveColor(UIPaletteItemColor uiPaletteItem)
	{
		PaletteColor color = uiPaletteItem.GetColor();
		SwatchManager.Instance.RemovePaletteColorFromList(color);
	}

	public void OnEditPaletteName(TMP_InputField inputField)
	{
		_palette.DisplayName = inputField.text;
		SwatchManager.Instance.ChangePaletteName(_palette, inputField.text);
	}

	public void OnReorderColor(UIPaletteItemColor uiPaletteItemColor, int increment)
	{
		ulong key = _loadedColors.FirstOrDefault((KeyValuePair<ulong, UIPaletteItemColor> x) => x.Value == uiPaletteItemColor).Key;
		for (int num = 0; num < _paletteColors.Count; num++)
		{
			_ = _paletteColors[num].GUID;
		}
		foreach (KeyValuePair<ulong, UIPaletteItemColor> loadedColor in _loadedColors)
		{
			Object.Destroy(loadedColor.Value.gameObject);
		}
		_loadedColors.Clear();
	}

	public Palette GetPalette()
	{
		return _palette;
	}
}
