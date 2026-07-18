using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public class AssetTerrainChunkData
{
	public int2 IndexCoords;

	public float[] Height;

	public byte[] TerrainMaterial;

	[NonSerialized]
	public NativeArray<float> ComputedHeights;

	[NonSerialized]
	public NativeArray<HeightSourceData> HeightsSourceData;

	[NonSerialized]
	public NativeArray<int> TerrainMaterialData;

	[NonSerialized]
	public Texture2D TerrainHeightMapTexture;

	[NonSerialized]
	public Texture2D TerrainMaterialMaskingTexture;

	[NonSerialized]
	public Texture2D TerrainFirstFloorUnderGroundTexture;

	[NonSerialized]
	public bool[] SplatMapsWasModified = new bool[4];

	public Texture2D[] SplatMaps { get; set; } = new Texture2D[4];

	public void DisposeNativeArrays()
	{
		if (ComputedHeights.IsCreated)
		{
			ComputedHeights.Dispose();
		}
		if (HeightsSourceData.IsCreated)
		{
			HeightsSourceData.Dispose();
		}
		if (TerrainMaterialData.IsCreated)
		{
			TerrainMaterialData.Dispose();
		}
	}
}
