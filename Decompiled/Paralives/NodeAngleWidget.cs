using UnityEngine;

public class NodeAngleWidget : WidgetVisual
{
	public NodeObject StartNode;

	public Vector3 LookAt;

	public int SignedAngle;

	public Vector3 Position;

	public Vector3 Direction;

	public bool FlipTextAngle;

	public float RightAngleRotation;

	public bool IsPointToLine;

	public bool IsPointToWall;

	public bool IsSegmentWidget;

	public bool IsCurveWidget;
}
