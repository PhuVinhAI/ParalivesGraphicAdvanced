using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class BedDeformationRequest : RequestBase
{
	public Transform ObjectTransform;

	public Mesh DeformedMesh;

	public VerticeData[] VerticeData;

	public bool Async;

	public float[] DeformationValues;

	public float[] HeightFactors;

	public Vector3 MaximumVector;

	public Vector3 MinimumVector;

	public JobHandle Handle;

	public BedDeformationJob Job;

	public NativeArray<Vector3> BodyLocatorPositions;

	public NativeArray<VerticeData> OriginalVertices;

	public NativeArray<VerticeData> DeformedVertices;

	public bool Aborted { get; set; }

	public override void Complete()
	{
		if (!Aborted)
		{
			Handle.Complete();
			DeformedMesh.SetVertexBufferData(DeformedVertices, 0, 0, OriginalVertices.Length);
			DeformedMesh.RecalculateBounds();
			OriginalVertices.Dispose();
			DeformedVertices.Dispose();
			BodyLocatorPositions.Dispose();
		}
	}
}
