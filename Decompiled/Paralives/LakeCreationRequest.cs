using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class LakeCreationRequest : RequestBase
{
	public LakeCreationPhase Phase;

	public int2 StartCoords;

	public float TargetHeight;

	public FloodLakeJob JobFlood;

	public JobHandle HandleFlood;

	public TriangulateJob JobTriangulate;

	public JobHandle HandleTriangulate;

	public CreateLakeMeshJob JobCreateMesh;

	public JobHandle HandleCreateMesh;

	public Mesh Mesh;
}
