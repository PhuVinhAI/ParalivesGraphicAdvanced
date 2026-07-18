using System;
using System.Collections.Generic;

[Serializable]
public class AssetTerrainData
{
	public float PointSpacing;

	public int SplatMapPixels;

	public int PointCountByChunk;

	public int Terrain3DMeshPointCountByChunk;

	public List<AssetTerrainChunkData> Chunks = new List<AssetTerrainChunkData>();
}
