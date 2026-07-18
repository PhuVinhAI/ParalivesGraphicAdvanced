using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class LakeCreationManager : RequestManagerBase<LakeCreationRequest>
{
	public int InnerloopBatchCount;

	public static LakeCreationManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public int CreateRequest(int2 startCoords, float targetHeight)
	{
		LakeCreationRequest lakeCreationRequest = CreateRequest();
		lakeCreationRequest.StartCoords = startCoords;
		lakeCreationRequest.TargetHeight = targetHeight;
		return lakeCreationRequest.RequestID;
	}

	protected override void UpdateRequest(LakeCreationRequest request)
	{
		if (request.Phase == LakeCreationPhase.Started)
		{
			request.Phase = LakeCreationPhase.Flood;
		}
		else if (request.Phase == LakeCreationPhase.Flood && request.HandleFlood.IsCompleted)
		{
			request.Phase = LakeCreationPhase.Triangulate;
			int num = 0;
			request.HandleFlood.Complete();
			int num2 = TerrainManager.Instance.Chunks.HeightMapsPointCount * TerrainManager.Instance.Chunks.HeightMapsPointCount;
			for (int i = 0; i < num2; i++)
			{
				if (request.JobFlood.Explored[i])
				{
					num++;
				}
			}
			Debug.Log("Lake flooded.    Explored: " + num);
			int heightMapsPointCount = TerrainManager.Instance.Chunks.HeightMapsPointCount;
			request.JobTriangulate = default(TriangulateJob);
			request.JobTriangulate.TerrainSizeX = heightMapsPointCount;
			request.JobTriangulate.TerrainSizeY = heightMapsPointCount;
			request.JobTriangulate.LakeCoords = new NativeArray<bool>(request.JobFlood.Explored, Allocator.TempJob);
			request.JobTriangulate.LakeCoordRects = new NativeArray<LakeCoordRect>(num, Allocator.TempJob);
			request.JobTriangulate.RectCount = new NativeArray<int>(1, Allocator.TempJob);
			request.HandleTriangulate = request.JobTriangulate.Schedule();
			request.JobFlood.Heights.Dispose();
			request.JobFlood.Explored.Dispose();
		}
		else if (request.Phase == LakeCreationPhase.Triangulate && request.HandleTriangulate.IsCompleted)
		{
			request.Phase = LakeCreationPhase.CreateMesh;
			float heightMapsPointSpacing = TerrainManager.Instance.Chunks.HeightMapsPointSpacing;
			request.HandleTriangulate.Complete();
			int num3 = request.JobTriangulate.RectCount[0];
			Debug.Log("Lake triangulated.   Rect count: " + num3);
			int num4 = num3 * 6;
			int length = num4;
			request.JobCreateMesh = default(CreateLakeMeshJob);
			request.JobCreateMesh.Spacing = heightMapsPointSpacing;
			request.JobCreateMesh.Height = request.TargetHeight;
			request.JobCreateMesh.CoordRects = new NativeArray<LakeCoordRect>(request.JobTriangulate.LakeCoordRects, Allocator.TempJob);
			request.JobCreateMesh.Vertices = new NativeArray<Vector3>(num4, Allocator.TempJob);
			request.JobCreateMesh.UVs = new NativeArray<Vector2>(num4, Allocator.TempJob);
			request.JobCreateMesh.Triangles = new NativeArray<int>(length, Allocator.TempJob);
			request.HandleCreateMesh = request.JobCreateMesh.Schedule(num3, InnerloopBatchCount);
			request.JobTriangulate.LakeCoords.Dispose();
			request.JobTriangulate.LakeCoordRects.Dispose();
			request.JobTriangulate.RectCount.Dispose();
		}
		else if (request.Phase == LakeCreationPhase.CreateMesh && request.HandleCreateMesh.IsCompleted)
		{
			request.Phase = LakeCreationPhase.Ended;
			request.HandleCreateMesh.Complete();
			request.Mesh = new Mesh();
			request.Mesh.name = "Lake";
			request.Mesh.vertices = request.JobCreateMesh.Vertices.ToArray();
			request.Mesh.uv = request.JobCreateMesh.UVs.ToArray();
			request.Mesh.triangles = request.JobCreateMesh.Triangles.ToArray();
			request.Mesh.RecalculateNormals();
			request.Mesh.RecalculateBounds();
			request.JobCreateMesh.CoordRects.Dispose();
			request.JobCreateMesh.Vertices.Dispose();
			request.JobCreateMesh.UVs.Dispose();
			request.JobCreateMesh.Triangles.Dispose();
		}
	}

	protected override bool IsCompleted(LakeCreationRequest request)
	{
		return request.Phase == LakeCreationPhase.Ended;
	}
}
