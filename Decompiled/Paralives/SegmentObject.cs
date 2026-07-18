using System.Collections.Generic;
using UnityEngine;

public class SegmentObject : NodeSegmentZoneBaseObject
{
	public NodeObject NodeA;

	public NodeObject NodeB;

	public bool IsCurved;

	public bool IsCurvedPreview;

	public Vector3 CurveControlPoint;

	public List<Vector3> SegmentPoints = new List<Vector3>();

	public float Length;

	public SegmentObject ReplacingSegment;

	public int MeshRequestID { get; set; } = -1;

	public virtual Bounds GetBounds()
	{
		return default(Bounds);
	}

	public virtual void OnDestroy()
	{
	}

	public virtual int GetPrice()
	{
		return 0;
	}

	public Vector3 GetCenter()
	{
		Vector3 zero = Vector3.zero;
		zero = ((SegmentPoints.Count > 1) ? (SegmentPoints[0] + (SegmentPoints[SegmentPoints.Count - 1] - SegmentPoints[0]) / 2f) : NodeA.Position);
		zero.y = TerrainManager.Instance.GetHeightAtWorldPosition(zero);
		return zero;
	}
}
