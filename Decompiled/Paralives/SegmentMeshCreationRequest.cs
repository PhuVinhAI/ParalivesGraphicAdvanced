using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class SegmentMeshCreationRequest : RequestBase
{
	public SegmentMeshProfile SegmentMeshProfile;

	public NodeObject NodeA;

	public NodeObject NodeB;

	public Vector3[] SegmentPoints;

	public List<MoldingObject> Moldings;

	public float InputHeight;

	public float InputWidth;

	public float InputYOffset;

	public List<ItemObjectRoot> ItemsOnSegment;

	public bool CreateHolesForItems;

	public bool Async;

	public WallMeshCreationPhase CurrentPhase;

	public float SegmentLength;

	public float3 SegmentDirectionNodeA;

	public float3 SegmentDirectionNodeB;

	public StandardPoint PointASideA;

	public StandardPoint PointASideB;

	public StandardPoint PointBSideA;

	public StandardPoint PointBSideB;

	public Vector3 SideADirectionOffset;

	public Vector3 SideBDirectionOffset;

	public List<ConnectedSegment> ConnectedSegments;

	public List<float2> TipABlocks = new List<float2>();

	public List<float2> TipBBlocks = new List<float2>();

	public List<float2> TopBlocks = new List<float2>();

	public List<float2> BottomBlocks = new List<float2>();

	public List<Vector3> CurvedSegmentFoldPointsSideA;

	public List<Vector3> CurvedSegmentFoldPointsSideB;

	public bool IsSide3DMeshCalculated;

	public Vector3[] Side3DMeshVertices;

	public Vector3[] Side3DMeshUVs;

	public Vector3[] Side3DMeshNormalizedVertices;

	public int[] Side3DMeshTriangles;

	public List<WallMeshCreationManagerMoldingObject> MoldingParts = new List<WallMeshCreationManagerMoldingObject>();

	public List<SegmentMeshRequestResult> ResultingMeshes = new List<SegmentMeshRequestResult>();

	public bool IsCurvedSegment => SegmentPoints.Length > 2;
}
