namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class BodySlider
{
	[TranslatedText("CustomizationSlider_", "")]
	public string DisplayName;

	public ulong GUID;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	[SettingItemReference(typeof(Cursors), "AllCursors", true)]
	public ulong Cursor;

	[Tooltip("Select the zoom range outside of which clicking on the handle will trigger autozoom. A null zoom range will never trigger the autozoom when clicking on this tag.")]
	[SettingItemReference(typeof(CharacterCreatorTags), "AllZoomRanges", true)]
	public ulong ZoomRange;

	public bool IsCloseZoom;

	[Tooltip("The value of the set deformation slider will change when dragging the mouse left/right.")]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public UlongAndGuid[] XAxis;

	[Tooltip("The value of the set deformation slider will change when dragging the mouse up/down.")]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public UlongAndGuid[] YAxis;

	[Tooltip("Invert axis in case the 0 value of slider doesn't match with the leftest mouse position")]
	public bool IsXAxisInverted;

	[Tooltip("Invert axis in case the 0 value of slider doesn't match with the lowest mouse direction")]
	public bool IsYAxisInverted;

	[SettingItemReference(typeof(BodySliders), "AllSliders", true)]
	[Tooltip("Only for subsliders")]
	public ulong ParentSlider;

	[Tooltip("Anchor chosen will be the rightest one")]
	public BoneAnchor[] BoneAnchors;

	public string TranslationKey => "CustomizationSlider_" + DisplayName;
}
