using UnityEngine;

public class SegmentRoadObject : SegmentObject
{
	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public override SegmentTypes SegmentType => SegmentTypes.Road;

	public override Bounds GetBounds()
	{
		return MeshRenderer.bounds;
	}
}
