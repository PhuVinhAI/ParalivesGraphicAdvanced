using System.IO;
using Unity.Collections;
using UnityEngine;

public class AssetTerrain : AssetJSONBase<AssetTerrainData>
{
	public const string TerrainFileExtension = "terrain";

	public override AssetType AssetType => AssetType.Terrain;

	public override bool LoadAtStart => true;

	public override void TriggerSave()
	{
		base.TriggerSave();
		foreach (AssetTerrainChunkData chunk in Data.Chunks)
		{
			for (int i = 0; i < chunk.SplatMaps.Length; i++)
			{
				if (!(chunk.SplatMaps[i] == null) && chunk.SplatMapsWasModified[i])
				{
					chunk.SplatMapsWasModified[i] = false;
					byte[] bytes = chunk.SplatMaps[i].EncodeToPNG();
					File.WriteAllBytes($"{base.FilePath}.terrainchunk{chunk.IndexCoords.x}_{chunk.IndexCoords.y}splat{i}", bytes);
				}
			}
		}
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		foreach (AssetTerrainChunkData chunk in Data.Chunks)
		{
			for (int i = 0; i < chunk.SplatMaps.Length; i++)
			{
				string path = $"{base.FilePath}.terrainchunk{chunk.IndexCoords.x}_{chunk.IndexCoords.y}splat{i}";
				if (File.Exists(path))
				{
					Texture2D texture2D = TerrainManager.CreateSplatMapTexture(Data.SplatMapPixels, fill: false);
					byte[] data = File.ReadAllBytes(path);
					texture2D.LoadImage(data);
					chunk.SplatMaps[i] = texture2D;
				}
			}
			_ = Data.Terrain3DMeshPointCountByChunk;
			int num = Data.PointCountByChunk * Data.PointCountByChunk;
			chunk.ComputedHeights = new NativeArray<float>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			chunk.HeightsSourceData = new NativeArray<HeightSourceData>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			chunk.TerrainMaterialData = new NativeArray<int>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int j = 0; j < num; j++)
			{
				chunk.HeightsSourceData[j] = new HeightSourceData
				{
					BaseHeight = chunk.Height[j]
				};
				chunk.ComputedHeights[j] = chunk.Height[j];
				chunk.TerrainMaterialData[j] = ((chunk.TerrainMaterial != null && j < chunk.TerrainMaterial.Length) ? chunk.TerrainMaterial[j] : 0);
			}
		}
	}
}
