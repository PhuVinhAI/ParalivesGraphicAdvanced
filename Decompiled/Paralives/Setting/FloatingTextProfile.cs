using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DefaultText", "")]
public class FloatingTextProfile
{
	public ulong GUID;

	public string DefaultText;

	public float Duration;

	public Color TextColor = Color.white;

	public bool ReuseExistingActiveText;

	public float TextSize = 28f;

	public bool IsBold;

	public bool HasUnderlay;

	[Header("Background")]
	public bool HasBackground;

	[VisibilityBasedOnBoolField("HasBackground", true)]
	public Color BackgroundColor = Color.black;

	public bool HasHighlightColor;

	[VisibilityBasedOnBoolField("HasHighlightColor", true)]
	public Color HighlightColor = Color.black;

	[Header("Icon")]
	[AssetInspector(AssetType.Texture)]
	public ulong IconSprite;

	[Header("Fade")]
	public float FadeInDuration;

	public float FadeOutDuration;

	[Header("Move")]
	public float MoveSpeedY;

	[Header("Other animations")]
	public bool JumpPosition;

	public bool PunchScale;
}
