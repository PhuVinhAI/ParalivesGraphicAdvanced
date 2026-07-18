using UnityEngine;

namespace Setting;

public class ExtrudedShape
{
	public Vector2AndGuid[] Points;

	public bool ClosedShape;

	public bool SmoothCurve = true;

	public bool SmoothShape = true;

	public Vector2 Size = Vector2.one;

	public bool IsOnSideA = true;

	public Vector2 Pivot;

	public Vector2 RelativePosition;
}
