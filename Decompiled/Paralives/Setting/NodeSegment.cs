using UnityEngine;

namespace Setting;

public class NodeSegment : SettingBase
{
	[Header("Segment settings")]
	public float SnapDistance;

	public float SnapDistanceMoveSegment;

	public float SnapAngleInterval;

	public float SnapAngleTreshold;

	public float ExtensionLineMaxDistanceModifier;

	public float AngleTooSteepTreshold;

	public float MinimalLength;

	public float WallSideWidth;

	public float CurveSnapWallLengthMultiplier;

	[Header("Node settings")]
	public bool ShowLotPerimeterNodeMeshes;

	public float BezierCurveNodeCountPerMeter;

	public int BezierCurveNodeCountMin;

	public float VisualNodeTransparentDistance;

	public float VisualNodeOpaqueDistance;

	[Header("Floor rotation")]
	public float FloorRotationAngleSnapDistance;

	public float FloorRotationSimilaritudeThreshold;

	[Header("Debug Widgets")]
	public bool ShowWallDebugNodes;

	public bool ShowZoneCreationDebugWidgets;

	public float ZoneCreationDebugWidgetTimeInterval;

	public float ZoneCreationDebugWidgetTimeIntervalBetweenZones;

	[Header("Measuring Line")]
	public float MeasuringLineThickness;

	public float MeasuringLineOffsetFromWall;

	public float NumberOfDashPerUnit;
}
