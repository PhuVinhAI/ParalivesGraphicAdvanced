using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FontReferences : MonoBehaviour
{
	[Serializable]
	public class FontReference
	{
		public FontTypes FontType;

		public TMP_FontAsset Asset;
	}

	public List<FontReference> Fonts = new List<FontReference>();

	public TMP_FontAsset FallbackAsset;

	private Dictionary<FontTypes, FontReference> _fonts = new Dictionary<FontTypes, FontReference>();

	public static FontReferences Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		_fonts = new Dictionary<FontTypes, FontReference>();
		foreach (FontReference font in Fonts)
		{
			_fonts.Add(font.FontType, font);
		}
	}

	public TMP_FontAsset GetFont(FontTypes fontType)
	{
		if (_fonts.ContainsKey(fontType))
		{
			return _fonts[fontType].Asset;
		}
		return FallbackAsset;
	}
}
