using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class TerrainMeshCreationManager : RequestManagerBase<CreateTerrainMeshRequest>
{
	public int InnerloopBatchCount;

	public static TerrainMeshCreationManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public int CreateRequest(TerrainChunk terrainChunk)
	{
		CreateTerrainMeshRequest createTerrainMeshRequest = CreateRequest();
		createTerrainMeshRequest.TerrainChunk = terrainChunk;
		return createTerrainMeshRequest.RequestID;
	}

	protected override void RunRequest(CreateTerrainMeshRequest request)
	{
		TerrainManager instance = TerrainManager.Instance;
		TerrainChunkItem terrainChunkAtIndex = instance.Chunks.GetTerrainChunkAtIndex(new int2(request.TerrainChunk.IndexCoords.x, request.TerrainChunk.IndexCoords.y));
		TerrainChunkItem terrainChunkAtIndex2 = instance.Chunks.GetTerrainChunkAtIndex(new int2(request.TerrainChunk.IndexCoords.x, request.TerrainChunk.IndexCoords.y + 1));
		TerrainChunkItem terrainChunkAtIndex3 = instance.Chunks.GetTerrainChunkAtIndex(new int2(request.TerrainChunk.IndexCoords.x + 1, request.TerrainChunk.IndexCoords.y));
		TerrainChunkItem terrainChunkAtIndex4 = instance.Chunks.GetTerrainChunkAtIndex(new int2(request.TerrainChunk.IndexCoords.x + 1, request.TerrainChunk.IndexCoords.y + 1));
		int num = request.TerrainChunk.HeightSize.x + 1;
		int num2 = request.TerrainChunk.HeightSize.y + 1;
		int num3 = num * num2;
		int length = 6 * (num - 1) * (num2 - 1);
		request.JobStartFrame = Time.frameCount;
		request.Job = new CreateTerrainMeshJob
		{
			Spacing = instance.TerrainData.PointSpacing,
			SizeX = num,
			SizeY = num2,
			UVSizeX = request.TerrainChunk.HeightSize.x,
			UVSizeY = request.TerrainChunk.HeightSize.y,
			Heights = new NativeArray<float>(num3, Allocator.TempJob),
			Vertices = new NativeArray<Vector3>(num3, Allocator.TempJob),
			UVs = new NativeArray<Vector2>(num3, Allocator.TempJob),
			Triangles = new NativeArray<int>(length, Allocator.TempJob)
		};
		for (int i = 0; i < request.TerrainChunk.HeightSize.y; i++)
		{
			for (int j = 0; j < request.TerrainChunk.HeightSize.x; j++)
			{
				float value = terrainChunkAtIndex.AssetData.ComputedHeights[j + i * request.TerrainChunk.HeightSize.x];
				request.Job.Heights[j + i * num] = value;
			}
		}
		if (terrainChunkAtIndex3 != null)
		{
			for (int k = 0; k < request.TerrainChunk.HeightSize.y; k++)
			{
				float value2 = terrainChunkAtIndex3.AssetData.ComputedHeights[k * request.TerrainChunk.HeightSize.x];
				request.Job.Heights[request.TerrainChunk.HeightSize.x + k * num] = value2;
			}
		}
		else
		{
			for (int l = 0; l < request.TerrainChunk.HeightSize.y; l++)
			{
				float value3 = terrainChunkAtIndex.AssetData.ComputedHeights[request.TerrainChunk.HeightSize.x - 1 + l * request.TerrainChunk.HeightSize.x];
				request.Job.Heights[request.TerrainChunk.HeightSize.x + l * num] = value3;
			}
		}
		if (terrainChunkAtIndex2 != null)
		{
			for (int m = 0; m < request.TerrainChunk.HeightSize.x; m++)
			{
				float value4 = terrainChunkAtIndex2.AssetData.ComputedHeights[m];
				request.Job.Heights[m + request.TerrainChunk.HeightSize.y * num] = value4;
			}
		}
		else
		{
			for (int n = 0; n < request.TerrainChunk.HeightSize.x; n++)
			{
				float value5 = terrainChunkAtIndex.AssetData.ComputedHeights[n + (request.TerrainChunk.HeightSize.y - 1) * request.TerrainChunk.HeightSize.x];
				request.Job.Heights[n + request.TerrainChunk.HeightSize.y * num] = value5;
			}
		}
		if (terrainChunkAtIndex4 != null)
		{
			float value6 = terrainChunkAtIndex4.AssetData.ComputedHeights[0];
			request.Job.Heights[request.TerrainChunk.HeightSize.x + request.TerrainChunk.HeightSize.y * num] = value6;
		}
		else
		{
			float value7 = terrainChunkAtIndex.AssetData.ComputedHeights[request.TerrainChunk.HeightSize.x - 1 + (request.TerrainChunk.HeightSize.y - 1) * request.TerrainChunk.HeightSize.x];
			request.Job.Heights[request.TerrainChunk.HeightSize.x + request.TerrainChunk.HeightSize.y * num] = value7;
		}
		terrainChunkAtIndex.IsTerrainFootprintTextureDirty = true;
		request.Handle = request.Job.Schedule(num3, InnerloopBatchCount);
	}

	protected override bool IsCompleted(CreateTerrainMeshRequest request)
	{
		return request.Handle.IsCompleted;
	}
}
