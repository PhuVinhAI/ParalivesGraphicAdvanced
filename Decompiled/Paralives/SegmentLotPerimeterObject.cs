using UnityEngine;

public class SegmentLotPerimeterObject : SegmentObject
{
	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public override SegmentTypes SegmentType => SegmentTypes.LotPerimeter;

	public bool InvisibleBecauseOfLotSelection { get; set; }

	public override Bounds GetBounds()
	{
		return MeshRenderer.bounds;
	}
}
