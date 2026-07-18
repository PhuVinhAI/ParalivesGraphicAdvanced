using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class WallMeshCreationRequest : RequestBase
{
	public SegmentWallSectionObject WallSection;

	public NodeObject NodeA;

	public NodeObject NodeB;

	public Vector3[] SegmentPoints;

	public List<MoldingObject> Moldings;

	public float WallHeight;

	public float WallThickness;

	public float WallYPosition;

	public bool CreateHoles;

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

	public List<ItemObjectRoot> ItemsOnWall = new List<ItemObjectRoot>();

	public List<ConnectedSegment> ConnectedSegments;

	public List<float2> TipABlocks = new List<float2>();

	public List<float2> TipBBlocks = new List<float2>();

	public List<float2> TopBlocks = new List<float2>();

	public List<float2> BottomBlocks = new List<float2>();

	public List<Vector3> CurvedSegmentFoldPointsSideA;

	public List<Vector3> CurvedSegmentFoldPointsSideB;

	public Mesh SideAMesh;

	public Mesh SideAWithoutHoles;

	public Mesh SideBMesh;

	public Mesh SideBWithoutHoles;

	public Mesh TopMesh;

	public Mesh FenceMesh;

	public List<WallMeshCreationManagerMoldingObject> MoldingParts = new List<WallMeshCreationManagerMoldingObject>();

	public bool IsCurvedSegment => SegmentPoints.Length > 2;
}
