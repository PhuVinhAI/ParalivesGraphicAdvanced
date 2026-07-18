using UnityEngine;

public class NodeLotPerimeterObject : NodeObject
{
	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public override SegmentTypes SegmentType => SegmentTypes.LotPerimeter;
}
