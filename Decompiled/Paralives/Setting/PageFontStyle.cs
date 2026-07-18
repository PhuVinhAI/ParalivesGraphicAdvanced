using TMPro;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PageFontStyle
{
	public ulong GUID;

	public string DisplayName;

	public float Size = 24f;

	public Color Color = Color.white;

	public FontStyles Style;

	public TextAlignmentOptions TextAlignment = TextAlignmentOptions.Left;
}
