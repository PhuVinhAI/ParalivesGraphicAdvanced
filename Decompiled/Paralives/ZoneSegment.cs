using System;

[Serializable]
public class ZoneSegment
{
	public SegmentObject Segment;

	public NodeObject FirstNode;

	public bool FromAToB;

	public override string ToString()
	{
		if (FromAToB)
		{
			return $"ZoneSegment(From {Segment.SegmentPoints[0]}(A) To {Segment.SegmentPoints[1]}(B))";
		}
		return $"ZoneSegment(From {Segment.SegmentPoints[1]}(B) To {Segment.SegmentPoints[0]}(A))";
	}
}
