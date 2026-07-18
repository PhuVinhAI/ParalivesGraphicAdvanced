using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PageElement
{
	public ulong GUID;

	[TranslatedText(null, "")]
	public string DisplayName;

	public PageElementType Type;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(Pages), "AllFontSizes", true)]
	public ulong FontStyle;

	[VisibilityBasedOnEnumField("Type", 1, false, false)]
	[AssetInspector(AssetType.Texture)]
	public ulong Image;

	[VisibilityBasedOnEnumField("Type", 2, false, false)]
	public VideosRef VideoReference;

	[VisibilityBasedOnEnumField("Type", new int[] { 2, 1 }, false, false)]
	public bool HasTextLegend = true;

	[Header("Links")]
	[VisibilityBasedOnEnumField("Type", 10, false, true)]
	public Outcome[] LinkOutcomes;

	[Header("Button")]
	[VisibilityBasedOnEnumField("Type", 10, false, false)]
	public Outcome ButtonOutcome;

	[VisibilityBasedOnEnumField("Type", 10, false, false)]
	public string ButtonOpensURL;
}
