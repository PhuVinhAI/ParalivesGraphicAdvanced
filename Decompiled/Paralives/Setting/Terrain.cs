using System;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

public class Terrain : SettingBase
{
	[Header("Terrain 3D Meshes")]
	public Terrain3DMeshItem[] Terrain3DMeshItems;

	[AssetInspector(AssetType.Texture)]
	public ulong Terrain3DMeshesTexture;

	public bool DEBUG_DisableTerrain3DMeshesHidding;

	public float2 WindMovementSpeed = new float2(10f, 0f);

	[Tooltip("If set, the terrain 3D meshes will be rendered with a shadow. This can be expensive. If you have performance issues, disable this option.")]
	public bool CastShadows;

	[Header("Terrain Height Brush")]
	public float DefaultHeightBrushRadius;

	public float MinHeightBrushRadius;

	public float MaxHeightBrushRadius;

	public float DefaultBrushIntensity;

	public float MinBrushIntensity;

	public float MaxBrushIntensity;

	public ParaAnimationCurve BrushCurve;

	[Header("Terrain Material Brush")]
	public float DefaultMaterialBrushRadius;

	public float MinMaterialBrushRadius;

	public float MaxMaterialBrushRadius;

	[Tooltip("When drawing a line, the distance between each point. The lower the value, the more points will be drawn and the smoother the line will be. The higher the value, the less points will be drawn and the more jagged the line will be. This value is used when the brush is small.")]
	public float SplatMapDrawLineMinStep;

	[Tooltip("The maximum distance between each point when drawing a line. The lower the value, the more points will be drawn and the smoother the line will be. The higher the value, the less points will be drawn and the more jagged the line will be. This value is used when the brush is large.")]
	public float SplatMapDrawLineMaxStep;

	[Tooltip("When drawing a line, the distance between each point. The lower the value, the more points will be drawn and the smoother the line will be. The higher the value, the less points will be drawn and the more jagged the line will be. This value is used when the brush is small.")]
	public float Terrain3DMeshDrawLineMinStep;

	[Tooltip("The maximum distance between each point when drawing a line. The lower the value, the more points will be drawn and the smoother the line will be. The higher the value, the less points will be drawn and the more jagged the line will be. This value is used when the brush is large.")]
	public float Terrain3DMeshDrawLineMaxStep;

	[Tooltip("The number of points around the brush center that are transparent.")]
	public int SplatBrushSoftnessBorderSize;

	public int SplatBrushEraseOverBorderOffset;

	[Header("New Game Terrain")]
	public float NewGamePointSpacing = 0.6f;

	public int NewGamePointCountByChunk = 64;

	public int Terrain3DMeshPointCountByChunk = 64;

	public int2 NewGameChunkCount = new int2(2, 2);

	public int NewGameSplatMapPixels = 128;

	[Header("Fansy stuff")]
	[Tooltip("The minimum height of the terrain in meters.")]
	public int TerrainMinHeight = -100;

	[Tooltip("The maximum height of the terrain in meters.")]
	public int TerrainMaxHeight = 100;

	[Tooltip("How much in meters the terrain is offseted to reduce issues of seeing terrain grass through the floor.")]
	public float TerrainOffsetForFloorAlphaMask = 0.07f;

	public int TerrainFootprintResolution = 256;

	[Header("Tool Import Terrain")]
	[AssetInspector(AssetType.Mesh)]
	public ulong MeshToLoadTerrainFrom;

	public float MeshLoadingDistanceThreshold = 0.2f;

	public Action LoadTerrainHeightFromMesh;

	public Action ValidateTerrainHeightFromMeshFile;

	[Header("Performance And Quality")]
	public Terrain3DMeshRenderingQuality[] GrassAndTerrain3DMeshRenderingQualities;

	[Header("Debug")]
	[Dangerous(false, 0f)]
	public bool EnableUpdateItemOnTerrain3DMeshPainting = true;

	public override void Start()
	{
		LoadTerrainHeightFromMesh = TerrainManager.Instance.LoadTerrainHeightFromMesh;
		ValidateTerrainHeightFromMeshFile = TerrainManager.Instance.ValidateTerrainHeightFromMeshFile;
	}

	public override void UpdateWhenDirty()
	{
		TerrainManager instance = TerrainManager.Instance;
		if (!instance.Inited)
		{
			return;
		}
		foreach (TerrainChunkItem chunk in instance.Chunks)
		{
			chunk.Chunk.MeshRenderer.sharedMaterial.SetFloat("_TerrainOffsetForFloorAlphaMask", TerrainOffsetForFloorAlphaMask);
			chunk.Chunk.MeshRenderer.sharedMaterial.SetVector("_TerrainHeightMinMax", new Vector2(TerrainMinHeight, TerrainMaxHeight));
		}
	}

	public Terrain3DMeshItem GetTerrain3DMeshByGUID(byte guid)
	{
		Terrain3DMeshItem[] terrain3DMeshItems = Terrain3DMeshItems;
		foreach (Terrain3DMeshItem terrain3DMeshItem in terrain3DMeshItems)
		{
			if (terrain3DMeshItem.UniqueByteIdentifier == guid)
			{
				return terrain3DMeshItem;
			}
		}
		return null;
	}

	public Terrain3DMeshRenderingQuality GetTerrain3DMeshRenderingQualityByGUID(ulong guid)
	{
		Terrain3DMeshRenderingQuality[] grassAndTerrain3DMeshRenderingQualities = GrassAndTerrain3DMeshRenderingQualities;
		foreach (Terrain3DMeshRenderingQuality terrain3DMeshRenderingQuality in grassAndTerrain3DMeshRenderingQualities)
		{
			if (terrain3DMeshRenderingQuality.GUID == guid)
			{
				return terrain3DMeshRenderingQuality;
			}
		}
		return null;
	}

	public (float Min, float Max) GetBrushRadiusRange(TerrainTools tool)
	{
		return tool switch
		{
			TerrainTools.Height => (Min: MinHeightBrushRadius, Max: MaxHeightBrushRadius), 
			TerrainTools.Terrain3DMesh => (Min: MinMaterialBrushRadius, Max: MaxMaterialBrushRadius), 
			_ => throw new NotImplementedException(), 
		};
	}
}
