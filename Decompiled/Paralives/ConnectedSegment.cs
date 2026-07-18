using Unity.Mathematics;

public struct ConnectedSegment
{
	public bool AToA;

	public bool AToB;

	public bool BToA;

	public bool BToB;

	public float SegmentThickness;

	public float3 ConnectedSegmentDirection;

	public float AngleWithConnectedSegment;
}
