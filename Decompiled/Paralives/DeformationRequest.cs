using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class DeformationRequest : RequestBase
{
	public List<Mesh> OriginalMeshes;

	public NativeArray<Vector2> LocatorUVs;

	public List<int> MeshesSplits;

	public List<(ulong, float, float, ulong, bool)> DeformationMaps;

	public bool IsTest;

	public CharacterModel CharacterModel;

	public bool Async;

	public bool IsRunning;

	public int JobStartFrame;

	public List<Mesh> NewMeshes;

	public List<Vector3> DeformedLocators;

	public MeshDeformerJob Job;

	public JobHandle Handle;

	public NativeArray<Vector3> Vertices;

	public NativeArray<Vector2> UVs;

	public NativeArray<Color> Colors;

	public NativeArray<float3> DeformationPoints;

	public AssetMeshDeformationTarget DeformationMetaData;

	public NativeArray<DeformationMapData> JobData;

	public NativeArray<DeformationMapData> AlternateJobData;

	public NativeArray<bool> UsesAlternateDeformations;

	public bool Aborted { get; set; }

	public override void Complete()
	{
		IsRunning = false;
		if (Aborted)
		{
			return;
		}
		Handle.Complete();
		Job.Vertices.CopyTo(Vertices);
		DeformedLocators = Job.DeformedLocators.ToList();
		Job.DeformedLocators.Dispose();
		int num = 0;
		int num2 = 0;
		foreach (Mesh newMesh in NewMeshes)
		{
			newMesh.vertices = Vertices.Skip(num).Take(MeshesSplits[num2]).ToArray();
			newMesh.RecalculateBounds();
			newMesh.RecalculateNormals();
			num += MeshesSplits[num2];
			num2++;
		}
		LocatorUVs.Dispose();
		JobData.Dispose();
		AlternateJobData.Dispose();
		Vertices.Dispose();
		UVs.Dispose();
		Colors.Dispose();
		UsesAlternateDeformations.Dispose();
	}
}
