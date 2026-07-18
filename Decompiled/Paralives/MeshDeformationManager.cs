using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class MeshDeformationManager : RequestManagerBase<DeformationRequest>
{
	public int InnerloopBatchCount;

	public static MeshDeformationManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public int CreateRequestAsync(List<Mesh> originalMeshes, List<(ulong, float, float, ulong, bool)> deformationItems, CharacterModel characterModel, List<Vector2> locatorUVs, bool isTest = false)
	{
		DeformationRequest deformationRequest = CreateRequest();
		deformationRequest.DeformationMaps = deformationItems;
		deformationRequest.OriginalMeshes = originalMeshes;
		deformationRequest.LocatorUVs = new NativeArray<Vector2>(locatorUVs.ToArray(), Allocator.TempJob);
		deformationRequest.Async = true;
		deformationRequest.IsTest = isTest;
		deformationRequest.CharacterModel = characterModel;
		return deformationRequest.RequestID;
	}

	public DeformationRequest CreateRequest(Mesh originalMesh, List<(ulong, float, float, ulong, bool)> deformationItems, CharacterModel characterModel, List<Vector2> locatorUVs, bool isTest = false)
	{
		return CreateRequest(new List<Mesh> { originalMesh }, deformationItems, characterModel, locatorUVs, isTest);
	}

	public DeformationRequest CreateRequest(List<Mesh> originalMeshes, List<(ulong, float, float, ulong, bool)> deformationItems, CharacterModel characterModel, List<Vector2> locatorUVs, bool isTest = false)
	{
		DeformationRequest deformationRequest = CreateRequest();
		deformationRequest.DeformationMaps = deformationItems;
		deformationRequest.OriginalMeshes = originalMeshes;
		deformationRequest.LocatorUVs = new NativeArray<Vector2>(locatorUVs.ToArray(), Allocator.TempJob);
		deformationRequest.Async = false;
		deformationRequest.IsTest = isTest;
		deformationRequest.CharacterModel = characterModel;
		ForceRunRequest(deformationRequest.RequestID);
		return deformationRequest;
	}

	private DeformationMapData FillEntry(CharacterModel characterModel, ulong deformationMapGUID, float deformationSliderValue, float deformationMultiplier)
	{
		AssetMeshDeformationTarget assetMeshDeformationTarget = (AssetMeshDeformationTarget)AssetManager.Instance.GetAsset(deformationMapGUID);
		int croppedWidth = assetMeshDeformationTarget.DeformationMapMaxX - assetMeshDeformationTarget.DeformationMapMinX;
		int croppedHeight = assetMeshDeformationTarget.DeformationMapMaxY - assetMeshDeformationTarget.DeformationMapMinY;
		return new DeformationMapData
		{
			StartingIndex = characterModel.DeformationBeginnings[deformationMapGUID],
			SliderValue = deformationSliderValue,
			DeformationMultiplier = deformationMultiplier,
			Width = assetMeshDeformationTarget.DeformationMapDimensionX,
			Height = assetMeshDeformationTarget.DeformationMapDimensionY,
			CroppedWidth = croppedWidth,
			CroppedHeight = croppedHeight,
			MinX = assetMeshDeformationTarget.DeformationMapMinX,
			MinY = assetMeshDeformationTarget.DeformationMapMinY,
			MaxX = assetMeshDeformationTarget.DeformationMapMaxX,
			MaxY = assetMeshDeformationTarget.DeformationMapMaxY
		};
	}

	protected override void RunRequest(DeformationRequest request)
	{
		if (request.OriginalMeshes == null || request.OriginalMeshes.Count == 0)
		{
			request.Aborted = true;
			return;
		}
		request.DeformationPoints = request.CharacterModel.GetAllDeformationPoints(request.IsTest);
		NativeArray<DeformationMapData> jobData = new NativeArray<DeformationMapData>(request.DeformationMaps.Count, Allocator.TempJob);
		NativeArray<DeformationMapData> alternateJobData = new NativeArray<DeformationMapData>(request.DeformationMaps.Count, Allocator.TempJob);
		NativeArray<bool> usesAlternateDeformations = new NativeArray<bool>(request.DeformationMaps.Count, Allocator.TempJob);
		for (int i = 0; i < request.DeformationMaps.Count; i++)
		{
			(ulong, float, float, ulong, bool) tuple = request.DeformationMaps[i];
			ulong item = tuple.Item1;
			float item2 = tuple.Item2;
			float item3 = tuple.Item3;
			ulong item4 = tuple.Item4;
			bool item5 = tuple.Item5;
			jobData[i] = FillEntry(request.CharacterModel, item, item2, item3);
			if (item4 != 0L)
			{
				alternateJobData[i] = FillEntry(request.CharacterModel, item4, item2, item3);
			}
			usesAlternateDeformations[i] = item5;
		}
		if (request.DeformationPoints.Length == 0)
		{
			request.Aborted = true;
			return;
		}
		request.JobStartFrame = Time.frameCount;
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Color> list3 = new List<Color>();
		request.NewMeshes = new List<Mesh>();
		request.DeformedLocators = new List<Vector3>();
		request.MeshesSplits = new List<int>();
		foreach (Mesh originalMesh in request.OriginalMeshes)
		{
			if (originalMesh.vertexCount != 0)
			{
				request.NewMeshes.Add(Object.Instantiate(originalMesh));
				Mesh mesh = request.NewMeshes.Last();
				list.AddRange(mesh.vertices);
				list2.AddRange((mesh.uv2 == null || mesh.uv2.Length == 0) ? mesh.uv : mesh.uv2);
				list3.AddRange(mesh.colors);
				request.MeshesSplits.Add(mesh.vertices.Length);
			}
		}
		request.Vertices = new NativeArray<Vector3>(list.ToArray(), Allocator.TempJob);
		request.UVs = new NativeArray<Vector2>(list2.ToArray(), Allocator.TempJob);
		request.Colors = new NativeArray<Color>(list3.ToArray(), Allocator.TempJob);
		request.Job = default(MeshDeformerJob);
		request.Job.DeformedLocators = new NativeArray<Vector3>(request.LocatorUVs.Length, Allocator.TempJob);
		request.Job.Vertices = request.Vertices;
		request.Job.UVs = request.UVs;
		request.Job.Colors = request.Colors;
		request.JobData = jobData;
		request.AlternateJobData = alternateJobData;
		request.UsesAlternateDeformations = usesAlternateDeformations;
		request.Job.LocatorUVs = request.LocatorUVs;
		request.Job.DeformationPoints = request.DeformationPoints;
		request.Job.DeformationData = request.JobData;
		request.Job.AlternateDeformationData = request.AlternateJobData;
		request.Job.UsesAlternateDeformations = request.UsesAlternateDeformations;
		request.Handle = request.Job.Schedule(request.Vertices.Length, InnerloopBatchCount);
		if (!request.Async)
		{
			request.Handle.Complete();
		}
	}

	protected override bool IsCompleted(DeformationRequest request)
	{
		if (!request.Aborted)
		{
			return request.Handle.IsCompleted;
		}
		return true;
	}
}
