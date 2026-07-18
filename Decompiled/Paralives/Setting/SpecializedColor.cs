using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SpecializedColor
{
	public ulong GUID;

	[Tooltip("The color that will be used in the base color selection bar")]
	public Color DisplayColor;

	[Tooltip("The bottom left color of the widget")]
	public Color Color0 = Color.black;

	[Tooltip("The top left color of the widget")]
	public Color Color1 = Color.white;

	[Tooltip("The top right color of the widget")]
	public Color Color2 = Color.white;

	[Tooltip("The bottom right color of the widget")]
	public Color Color3 = Color.black;
}
