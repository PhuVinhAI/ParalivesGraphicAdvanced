using System.Linq;
using UnityEngine;

public class UpdateTerrainFootprint : ParaSystemBase
{
	public override void Update()
	{
		if (Terrain3dMeshesManager.Instance.IsTerrain3dMeshesHidden || !TerrainManager.Instance.CanLoadTerrain)
		{
			return;
		}
		TerrainManager instance = TerrainManager.Instance;
		TerrainFootprintManager instance2 = TerrainFootprintManager.Instance;
		if (GameLoadingManager.State == State.Loading)
		{
			foreach (TerrainChunkItem item in TerrainManager.Instance.Chunks.Where((TerrainChunkItem chunkItem) => chunkItem.IsTerrainFootprintTextureDirty && !chunkItem.Chunk.HasPendingMeshCreationRequest))
			{
				instance2.UpdateRenderTexture(item).MoveNext();
			}
		}
		else if (instance2.ChunkUpdateEnumerable == null)
		{
			CreateUpdateEnumerableOnFirstDirtyChunk(instance2);
		}
		else if (!instance2.ChunkUpdateEnumerable.MoveNext())
		{
			instance2.ChunkUpdateEnumerable = null;
		}
		foreach (Rect dirtyWorldRect in instance2.DirtyWorldRects)
		{
			MarkChunksFootPrintDirty(instance, dirtyWorldRect);
		}
		instance2.DirtyWorldRects.Clear();
	}

	private void CreateUpdateEnumerableOnFirstDirtyChunk(TerrainFootprintManager terrainFootprintManager)
	{
		if (terrainFootprintManager.TerrainChunkItemsToUpdate.Count == 0)
		{
			foreach (TerrainChunkItem item in TerrainManager.Instance.Chunks.Where((TerrainChunkItem chunkItem) => chunkItem.IsTerrainFootprintTextureDirty && !chunkItem.Chunk.HasPendingMeshCreationRequest))
			{
				terrainFootprintManager.TerrainChunkItemsToUpdate.Enqueue(item);
			}
		}
		if (terrainFootprintManager.TerrainChunkItemsToUpdate.Count != 0)
		{
			terrainFootprintManager.ChunkUpdateEnumerable = terrainFootprintManager.UpdateRenderTexture(terrainFootprintManager.TerrainChunkItemsToUpdate.Dequeue());
		}
	}

	private static void MarkChunksFootPrintDirty(TerrainManager terrainManager, Rect worldBoundingBox)
	{
		foreach (TerrainChunkItem item in terrainManager.Chunks.GetTerrainChunksWorldRect(worldBoundingBox))
		{
			item.IsTerrainFootprintTextureDirty = true;
		}
	}
}
