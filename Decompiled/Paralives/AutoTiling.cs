using UnityEngine;

[ClassGUID("GUID", "DisplayName", "")]
public class AutoTiling
{
	public ulong GUID;

	public string DisplayName;

	public bool ZoneOneAutoTiling;

	[VisibilityBasedOnBoolField("ZoneOneAutoTiling", true)]
	public TileAxis ZoneOneXTiling;

	[VisibilityBasedOnBoolField("ZoneOneAutoTiling", true)]
	public TileAxis ZoneOneYTiling;

	[VisibilityBasedOnBoolField("ZoneOneAutoTiling", true)]
	public Vector2 ZoneOneScaleModifier = Vector2.one;

	public bool ZoneTwoAutoTiling;

	[VisibilityBasedOnBoolField("ZoneTwoAutoTiling", true)]
	public TileAxis ZoneTwoXTiling;

	[VisibilityBasedOnBoolField("ZoneTwoAutoTiling", true)]
	public TileAxis ZoneTwoYTiling;

	[VisibilityBasedOnBoolField("ZoneTwoAutoTiling", true)]
	public Vector2 ZoneTwoScaleModifier = Vector2.one;

	public bool ZoneThreeAutoTiling;

	[VisibilityBasedOnBoolField("ZoneThreeAutoTiling", true)]
	public TileAxis ZoneThreeXTiling;

	[VisibilityBasedOnBoolField("ZoneThreeAutoTiling", true)]
	public TileAxis ZoneThreeYTiling;

	[VisibilityBasedOnBoolField("ZoneThreeAutoTiling", true)]
	public Vector2 ZoneThreeScaleModifier = Vector2.one;

	public bool ZoneFourAutoTiling;

	[VisibilityBasedOnBoolField("ZoneFourAutoTiling", true)]
	public TileAxis ZoneFourXTiling;

	[VisibilityBasedOnBoolField("ZoneFourAutoTiling", true)]
	public TileAxis ZoneFourYTiling;

	[VisibilityBasedOnBoolField("ZoneFourAutoTiling", true)]
	public Vector2 ZoneFourScaleModifier = Vector2.one;
}
