using Unity.Jobs;
using UnityEngine;

public class CreateTerrainMeshRequest : RequestBase
{
	public TerrainChunk TerrainChunk;

	public Mesh NewMesh;

	public int JobStartFrame;

	public CreateTerrainMeshJob Job;

	public JobHandle Handle;

	public override void Complete()
	{
		Handle.Complete();
		NewMesh = new Mesh
		{
			name = "TerrainChunk (" + TerrainChunk.IndexCoords.x + "," + TerrainChunk.IndexCoords.y + ")",
			vertices = Job.Vertices.ToArray(),
			uv = Job.UVs.ToArray(),
			triangles = Job.Triangles.ToArray()
		};
		NewMesh.RecalculateNormals();
		NewMesh.RecalculateBounds();
		Job.Heights.Dispose();
		Job.Vertices.Dispose();
		Job.UVs.Dispose();
		Job.Triangles.Dispose();
	}
}
