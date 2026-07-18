using Setting;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class DeformationMapCreationManager : RequestManagerBase<DeformationMapCreationRequest>
{
	public int InnerloopBatchCount;

	public static DeformationMapCreationManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public int CreateRequest(Mesh sourceMesh, Mesh deformedMesh, int2 textureDimensions, bool autoCrop, ulong characterModelGUID)
	{
		DeformationMapCreationRequest deformationMapCreationRequest = CreateRequest();
		deformationMapCreationRequest.SourceMesh = sourceMesh;
		deformationMapCreationRequest.DeformedMesh = deformedMesh;
		deformationMapCreationRequest.TextureDimensions = textureDimensions;
		deformationMapCreationRequest.AutoCrop = autoCrop;
		deformationMapCreationRequest.CharacterModelGUID = characterModelGUID;
		return deformationMapCreationRequest.RequestID;
	}

	protected override void UpdateRequest(DeformationMapCreationRequest request)
	{
		if (request.Phase == DeformationMapCreationPhase.Started)
		{
			DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
			CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(request.CharacterModelGUID);
			request.StartTime = Time.realtimeSinceStartup;
			request.StartFrame = Time.frameCount;
			request.Phase = DeformationMapCreationPhase.GetPoints;
			request.SourceMeshVertices = new NativeArray<Vector3>(request.SourceMesh.vertices, Allocator.TempJob);
			request.SourceMeshUVs = new NativeArray<Vector2>(request.SourceMesh.uv, Allocator.TempJob);
			request.DeformedMeshVertices = new NativeArray<Vector3>(request.DeformedMesh.vertices, Allocator.TempJob);
			request.ComputedDeformationPoints = new NativeArray<DeformationPoint>(request.SourceMesh.vertices.Length, Allocator.TempJob);
			request.GetDeformationPointsJob = default(GetDeformationPointsJob);
			request.GetDeformationPointsJob.SourceMeshVertices = request.SourceMeshVertices;
			request.GetDeformationPointsJob.SourceMeshUVs = request.SourceMeshUVs;
			request.GetDeformationPointsJob.DeformedMeshVertices = request.DeformedMeshVertices;
			request.GetDeformationPointsJob.TextureDimensions = new NativeArray<int>(new int[2]
			{
				request.TextureDimensions.x,
				request.TextureDimensions.y
			}, Allocator.TempJob);
			request.GetDeformationPointsJob.MinConsideredDeformationMagnitude = Settings.Get<DeformationSliders>().MinConsideredDeformationMagnitude;
			request.GetDeformationPointsJob.ComputedDeformationPoints = request.ComputedDeformationPoints;
			request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude = new NativeArray<float>(5, Allocator.TempJob);
			request.GetDeformationPointsJob.CharacterModelReferenceTextureSize = modelByGUID.ReferenceTextureSize;
			request.GetDeformationPointsJob.Padding = deformationSliders.DeformationTexturePadding;
			request.HandleGetDeformationPoints = request.GetDeformationPointsJob.Schedule();
		}
		else if (request.Phase == DeformationMapCreationPhase.GetPoints && request.HandleGetDeformationPoints.IsCompleted)
		{
			request.HandleGetDeformationPoints.Complete();
			request.TextureDimensions = new int2(request.GetDeformationPointsJob.TextureDimensions[0], request.GetDeformationPointsJob.TextureDimensions[1]);
			request.Phase = DeformationMapCreationPhase.CreateTextureMap;
			if (request.AutoCrop)
			{
				request.DeformationBounds = default(Rect);
				request.DeformationBounds.xMin = math.max(0f, request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude[0]);
				request.DeformationBounds.yMin = math.max(0f, request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude[1]);
				request.DeformationBounds.xMax = math.min(request.TextureDimensions.x, request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude[2]);
				request.DeformationBounds.yMax = math.min(request.TextureDimensions.y, request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude[3]);
			}
			else
			{
				request.DeformationBounds = new Rect(0f, 0f, request.TextureDimensions.x, request.TextureDimensions.y);
			}
			request.MaxDeformationMagnitude = request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude[4];
			request.ComputedDeformationPointsForJob2 = new NativeArray<DeformationPoint>(request.ComputedDeformationPoints.Length, Allocator.TempJob);
			request.ComputedDeformationPoints.CopyTo(request.ComputedDeformationPointsForJob2);
			request.SourceMeshVertices.Dispose();
			request.SourceMeshUVs.Dispose();
			request.DeformedMeshVertices.Dispose();
			request.ComputedDeformationPoints.Dispose();
			request.GetDeformationPointsJob.DeformationBoundsAndMaxMagnitude.Dispose();
			request.GetDeformationPointsJob.TextureDimensions.Dispose();
		}
		else if (request.Phase == DeformationMapCreationPhase.CreateTextureMap)
		{
			CharacterModel modelByGUID2 = Settings.Get<CharacterModels>().GetModelByGUID(request.CharacterModelGUID);
			float x = (float)request.GetDeformationPointsJob.CharacterModelReferenceTextureSize.x / (float)request.TextureDimensions.x;
			float y = (float)request.GetDeformationPointsJob.CharacterModelReferenceTextureSize.y / (float)request.TextureDimensions.y;
			request.ContraintColors = new NativeArray<Color>(modelByGUID2.GetUVZonesPixels(), Allocator.TempJob);
			request.ComputedTextureMap = new NativeArray<float3>(request.TextureDimensions.x * request.TextureDimensions.y, Allocator.TempJob);
			request.CreateTextureMapJob.ComputedTextureMap = request.ComputedTextureMap;
			request.CreateTextureMapJob.ComputedDeformationPoints = request.ComputedDeformationPointsForJob2;
			request.CreateTextureMapJob.TextureRect = new Rect(0f, 0f, request.TextureDimensions.x, request.TextureDimensions.y);
			request.CreateTextureMapJob.MinConsideredDeformationMagnitude = Settings.Get<DeformationSliders>().MinConsideredDeformationMagnitude;
			request.CreateTextureMapJob.ContraintColors = request.ContraintColors;
			request.CreateTextureMapJob.Ratio = new float2(x, y);
			request.HandleCreateTextureMap = request.CreateTextureMapJob.Schedule(request.ComputedTextureMap.Length, InnerloopBatchCount);
			request.HandleCreateTextureMap.Complete();
			request.Phase = DeformationMapCreationPhase.CompleteCreateTextureMap;
		}
		else
		{
			if (request.Phase != DeformationMapCreationPhase.CompleteCreateTextureMap)
			{
				return;
			}
			request.Phase = DeformationMapCreationPhase.Ended;
			Rect deformationBounds = request.DeformationBounds;
			request.ResultingCroppedDeformationMap = new Vector3[(int)(deformationBounds.width * deformationBounds.height)];
			for (int i = (int)deformationBounds.yMin; (float)i < deformationBounds.yMax; i++)
			{
				for (int j = (int)deformationBounds.xMin; (float)j < deformationBounds.xMax; j++)
				{
					int index = i * request.TextureDimensions.x + j;
					float3 float5 = request.CreateTextureMapJob.ComputedTextureMap[index];
					int num = i - (int)deformationBounds.yMin;
					int num2 = j - (int)deformationBounds.xMin;
					int num3 = num * (int)deformationBounds.width + num2;
					if (num3 >= request.ResultingCroppedDeformationMap.Length)
					{
						MonoBehaviour.print("Oops");
					}
					else
					{
						request.ResultingCroppedDeformationMap[num3] = float5;
					}
				}
			}
			request.ContraintColors.Dispose();
			request.CreateTextureMapJob.ComputedTextureMap.Dispose();
			request.ComputedDeformationPointsForJob2.Dispose();
			Debug.Log($"Successfully Generated Deformation Map {request.DeformedMesh.name} in {Time.unscaledTime - request.StartTime} seconds.");
		}
	}

	protected override bool IsCompleted(DeformationMapCreationRequest request)
	{
		return request.Phase == DeformationMapCreationPhase.Ended;
	}
}
