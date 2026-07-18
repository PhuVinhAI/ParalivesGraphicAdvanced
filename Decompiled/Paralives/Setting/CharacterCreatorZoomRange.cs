namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CharacterCreatorZoomRange
{
	[AlwaysHidden]
	public ulong GUID;

	public string DisplayName;

	[Tooltip("0 is the minimum zoom level (whole body), 1 is the maximum zoom level (close up face)")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float MinZoomLevel;

	[Tooltip("0 is the minimum zoom level (whole body), 1 is the maximum zoom level (close up face)")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float MaxZoomLevel;
}
