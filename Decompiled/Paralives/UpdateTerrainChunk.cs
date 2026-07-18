public class UpdateTerrainChunk : ParaSystemBase
{
	public override void Update()
	{
		TerrainManager instance = TerrainManager.Instance;
		if (!instance.CanLoadTerrain)
		{
			return;
		}
		foreach (TerrainChunkItem chunk2 in instance.Chunks)
		{
			TerrainChunk chunk = chunk2.Chunk;
			if (chunk2.IsTerrainMeshDirty && !chunk.HasPendingMeshCreationRequest)
			{
				chunk2.IsTerrainMeshDirty = false;
				chunk.CurrentMeshCreationRequest = TerrainMeshCreationManager.Instance.CreateRequest(chunk);
			}
			if (chunk.HasPendingMeshCreationRequest)
			{
				CreateTerrainMeshRequest results = TerrainMeshCreationManager.Instance.GetResults(chunk.CurrentMeshCreationRequest);
				if (results != null)
				{
					chunk.SetMesh(results.NewMesh);
					chunk.CurrentMeshCreationRequest = -1;
				}
			}
		}
	}
}
