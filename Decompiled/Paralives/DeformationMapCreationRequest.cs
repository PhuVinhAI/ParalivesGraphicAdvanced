using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class DeformationMapCreationRequest : RequestBase
{
	public DeformationMapCreationPhase Phase;

	public Mesh SourceMesh;

	public Mesh DeformedMesh;

	public int2 TextureDimensions;

	public bool AutoCrop;

	public ulong CharacterModelGUID;

	public NativeArray<Color> ContraintColors;

	public NativeArray<Vector3> SourceMeshVertices;

	public NativeArray<Vector2> SourceMeshUVs;

	public NativeArray<Vector3> DeformedMeshVertices;

	public NativeArray<DeformationPoint> ComputedDeformationPoints;

	public NativeArray<float3> ComputedTextureMap;

	public Rect DeformationBounds;

	public Vector3[] ResultingCroppedDeformationMap;

	public float MaxDeformationMagnitude;

	public Mesh NewMesh;

	public GetDeformationPointsJob GetDeformationPointsJob;

	public JobHandle HandleGetDeformationPoints;

	public NativeArray<DeformationPoint> ComputedDeformationPointsForJob2;

	public CreateTextureMapJob CreateTextureMapJob;

	public JobHandle HandleCreateTextureMap;
}
