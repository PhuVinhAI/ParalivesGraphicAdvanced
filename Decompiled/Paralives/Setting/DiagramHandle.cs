namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("BodySlider", "")]
public class DiagramHandle
{
	[AlwaysHidden]
	public ulong GUID;

	[Tooltip("Relative position between the left and right bounds of the image")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float XPosition;

	[Tooltip("Relative position between the bottom and up bounds of the image")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float YPosition;

	public float HandleScale = 1f;

	[AssetInspector(AssetType.Texture)]
	public ulong HandleIcon;

	[SettingItemReference(typeof(BodySliders), "AllSliders", true)]
	public ulong BodySlider;
}
