public class TerrainChunkItem
{
	public AssetTerrainChunkData AssetData;

	public TerrainChunk Chunk;

	public bool[] IsSplatMapDirty { get; set; } = new bool[4];

	public bool IsTerrainMeshDirty { get; set; }

	public bool IsTerrainFootprintTextureDirty { get; set; }

	public bool IsTerrain3dMeshesDirty { get; set; }

	public bool IsMeshesVisiblityDirty { get; set; }

	public TerrainChunkItem(AssetTerrainChunkData assetData, TerrainChunk chunk = null)
	{
		Chunk = chunk;
		AssetData = assetData;
	}
}
