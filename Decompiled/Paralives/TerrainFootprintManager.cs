using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class TerrainFootprintManager : MonoBehaviour
{
	[NonSerialized]
	public IEnumerator ChunkUpdateEnumerable;

	[NonSerialized]
	public readonly Queue<TerrainChunkItem> TerrainChunkItemsToUpdate = new Queue<TerrainChunkItem>();

	[NonSerialized]
	public List<Rect> DirtyWorldRects = new List<Rect>();

	public Camera TerrainCamera;

	public Camera FloorCamera;

	public Camera MergeCamera;

	public MeshRenderer TerrainFootprintRenderer;

	public Material TerrainFloorMaterial;

	public Material TerrainHeightMapMaterial;

	public MeshRenderer TestOutputMeshRenderer;

	public MeshRenderer TestOutput2MeshRenderer;

	public MeshRenderer TestOutput3MeshRenderer;

	public MeshRenderer TestOutput4MeshRenderer;

	public MeshRenderer HeightMapBackground;

	private RenderTexture _terrainHeightMapMaskTexture;

	private RenderTexture _terrainMaterialMaskingTexture;

	private RenderTexture _firstFloorAboveGroundTexture;

	private RenderTexture _firstFloorUnderGroundTexture;

	private Material _terrainFloorMaterial;

	private Material[,] _terrainHeightMapMaterial;

	public static TerrainFootprintManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		_terrainFloorMaterial = new Material(TerrainFloorMaterial);
		_terrainHeightMapMaterial = new Material[3, 3];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				_terrainHeightMapMaterial[i, j] = new Material(TerrainHeightMapMaterial);
			}
		}
		HeightMapBackground.sharedMaterial = new Material(HeightMapBackground.sharedMaterial);
	}

	public void Init(float pointSpacing, int pointCountByChunk)
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		float num = pointSpacing * (float)(pointCountByChunk + 2);
		TerrainFootprintRenderer.transform.localScale = new Vector3(num, num, 1f);
		int num2 = terrain.TerrainFootprintResolution + 2;
		HeightMapBackground.transform.localScale = new Vector3(num, num, 1f);
		_terrainHeightMapMaskTexture?.Release();
		_terrainHeightMapMaskTexture = new RenderTexture(num2, num2, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
		_terrainHeightMapMaskTexture.Create();
		_terrainMaterialMaskingTexture?.Release();
		_terrainMaterialMaskingTexture = new RenderTexture(num2, num2, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
		_terrainMaterialMaskingTexture.Create();
		_firstFloorAboveGroundTexture?.Release();
		_firstFloorAboveGroundTexture = new RenderTexture(num2, num2, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
		_firstFloorAboveGroundTexture.Create();
		_firstFloorUnderGroundTexture?.Release();
		_firstFloorUnderGroundTexture = new RenderTexture(num2, num2, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
		_firstFloorUnderGroundTexture.Create();
		float orthographicSize = num / 2f;
		float farClipPlane = (float)(terrain.TerrainMaxHeight - terrain.TerrainMinHeight) + 0.2f;
		InitCamera(TerrainCamera, _terrainHeightMapMaskTexture, orthographicSize, farClipPlane);
		InitCamera(FloorCamera, _firstFloorAboveGroundTexture, orthographicSize, farClipPlane);
		TestOutputMeshRenderer.sharedMaterial = new Material(TestOutputMeshRenderer.material);
		TestOutput2MeshRenderer.sharedMaterial = new Material(TestOutput2MeshRenderer.material);
		TestOutput3MeshRenderer.sharedMaterial = new Material(TestOutput3MeshRenderer.material);
		TestOutput4MeshRenderer.sharedMaterial = new Material(TestOutput4MeshRenderer.material);
	}

	private void InitCamera(Camera camera, RenderTexture rendererTexture, float orthographicSize, float farClipPlane)
	{
		camera.farClipPlane = farClipPlane;
		camera.nearClipPlane = 0f;
		camera.orthographic = true;
		camera.orthographicSize = orthographicSize;
		camera.targetTexture = rendererTexture;
	}

	private void OnDestroy()
	{
		_terrainHeightMapMaskTexture?.Release();
		_terrainMaterialMaskingTexture?.Release();
		_firstFloorAboveGroundTexture?.Release();
		_firstFloorUnderGroundTexture?.Release();
		UnloadTerrainFootprint();
	}

	public void UnloadTerrainFootprint()
	{
		ChunkUpdateEnumerable = null;
		TerrainChunkItemsToUpdate.Clear();
	}

	public IEnumerator UpdateRenderTexture(TerrainChunkItem chunkItem)
	{
		TerrainManager instance = TerrainManager.Instance;
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		chunkItem.IsTerrain3dMeshesDirty = false;
		float num = (float)instance.Chunks.HeightMapsPointCount * instance.Chunks.HeightMapsPointSpacing;
		float x = ((float)chunkItem.AssetData.IndexCoords.x + 0.5f) * num;
		float z = ((float)chunkItem.AssetData.IndexCoords.y + 0.5f) * num;
		List<(MeshRenderer, Material[], ShadowCastingMode)> floorsMaterials = new List<(MeshRenderer, Material[], ShadowCastingMode)>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		TerrainCamera.transform.position = new Vector3(x, (float)terrain.TerrainMaxHeight + 0.1f, z);
		Material[,] array = new Material[3, 3];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				TerrainChunkItem terrainChunkItem = instance.Chunks[chunkItem.AssetData.IndexCoords + new int2(i - 1, j - 1)];
				if (terrainChunkItem != null)
				{
					array[i, j] = terrainChunkItem.Chunk.MeshRenderer.sharedMaterial;
					terrainChunkItem.Chunk.MeshRenderer.sharedMaterial = _terrainHeightMapMaterial[i, j];
					terrainChunkItem.Chunk.MeshRenderer.sharedMaterial.SetTexture("_TerrainSplatMap0", array[i, j].GetTexture("_TerrainSplatMap0"));
					terrainChunkItem.Chunk.MeshRenderer.sharedMaterial.SetVector("_SplatMapRemap", array[i, j].GetVector("_SplatMapRemap"));
					terrainChunkItem.Chunk.MeshRenderer.sharedMaterial.SetInt("_OutputHeightMap", 1);
				}
			}
		}
		TerrainCamera.targetTexture = _terrainHeightMapMaskTexture;
		TerrainCamera.Render();
		TestOutputMeshRenderer.sharedMaterial.SetTexture("_MainTex", _terrainHeightMapMaskTexture);
		HeightMapBackground.sharedMaterial.SetTexture("_MainTex", _terrainHeightMapMaskTexture);
		for (int k = 0; k < 3; k++)
		{
			for (int l = 0; l < 3; l++)
			{
				instance.Chunks[chunkItem.AssetData.IndexCoords + new int2(k - 1, l - 1)]?.Chunk.MeshRenderer.sharedMaterial.SetInt("_OutputHeightMap", 0);
			}
		}
		TerrainCamera.targetTexture = _terrainMaterialMaskingTexture;
		TerrainCamera.Render();
		TestOutput2MeshRenderer.sharedMaterial.SetTexture("_MainTex", _terrainMaterialMaskingTexture);
		for (int m = 0; m < 3; m++)
		{
			for (int n = 0; n < 3; n++)
			{
				if (array[m, n] != null)
				{
					instance.Chunks[chunkItem.AssetData.IndexCoords + new int2(m - 1, n - 1)].Chunk.MeshRenderer.sharedMaterial = array[m, n];
				}
			}
		}
		_terrainFloorMaterial.SetInt("_AboveGround", 0);
		_terrainFloorMaterial.SetTexture("_HeightMapTex", _terrainHeightMapMaskTexture);
		OverrideFloorsMaterials(floorsMaterials, _terrainFloorMaterial, topside: true);
		FloorCamera.transform.position = new Vector3(x, (float)terrain.TerrainMinHeight - 0.1f, z);
		Matrix4x4 projectionMatrix = FloorCamera.projectionMatrix;
		Matrix4x4 projectionMatrix2 = projectionMatrix * Matrix4x4.Scale(new Vector3(1f, -1f, 1f));
		FloorCamera.projectionMatrix = projectionMatrix2;
		FloorCamera.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
		FloorCamera.backgroundColor = Color.white;
		FloorCamera.targetTexture = _firstFloorUnderGroundTexture;
		HeightMapBackground.enabled = true;
		HeightMapBackground.transform.position = new Vector3(x, (float)terrain.TerrainMaxHeight - 0.001f + 0.1f, z);
		HeightMapBackground.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
		HeightMapBackground.transform.localScale = new Vector3(HeightMapBackground.transform.localScale.x, 0f - HeightMapBackground.transform.localScale.x, 1f);
		FloorCamera.Render();
		FloorCamera.projectionMatrix = projectionMatrix;
		HeightMapBackground.enabled = false;
		HeightMapBackground.transform.localScale = new Vector3(HeightMapBackground.transform.localScale.x, 0f - HeightMapBackground.transform.localScale.x, 1f);
		ReplaceMaterials(floorsMaterials);
		TestOutput3MeshRenderer.sharedMaterial.SetTexture("_MainTex", _firstFloorUnderGroundTexture);
		RenderTextureToTexture(chunkItem);
		stopwatch.Stop();
		chunkItem.IsTerrainFootprintTextureDirty = false;
		chunkItem.IsTerrain3dMeshesDirty = true;
		yield break;
	}

	private void RenderTextureToTexture(TerrainChunkItem chunkItem)
	{
		if (chunkItem.AssetData.TerrainHeightMapTexture == null)
		{
			chunkItem.AssetData.TerrainHeightMapTexture = new Texture2D(_terrainHeightMapMaskTexture.width, _terrainHeightMapMaskTexture.height, TextureFormat.RFloat, mipChain: false, linear: true);
		}
		RenderTextureToTexture(_terrainHeightMapMaskTexture, chunkItem.AssetData.TerrainHeightMapTexture);
		chunkItem.Chunk.MeshRenderer.sharedMaterial.SetTexture("_TerrainHeightMapTexture", chunkItem.AssetData.TerrainHeightMapTexture);
		if (chunkItem.AssetData.TerrainMaterialMaskingTexture == null)
		{
			chunkItem.AssetData.TerrainMaterialMaskingTexture = new Texture2D(_terrainMaterialMaskingTexture.width, _terrainMaterialMaskingTexture.height, TextureFormat.R8, mipChain: false, linear: true);
		}
		RenderTextureToTexture(_terrainMaterialMaskingTexture, chunkItem.AssetData.TerrainMaterialMaskingTexture);
		chunkItem.Chunk.MeshRenderer.sharedMaterial.SetTexture("_TerrainMaterialMaskingTexture", chunkItem.AssetData.TerrainMaterialMaskingTexture);
		if (chunkItem.AssetData.TerrainFirstFloorUnderGroundTexture == null)
		{
			chunkItem.AssetData.TerrainFirstFloorUnderGroundTexture = new Texture2D(_firstFloorUnderGroundTexture.width, _firstFloorUnderGroundTexture.height, TextureFormat.RFloat, mipChain: false, linear: true);
		}
		RenderTextureToTexture(_firstFloorUnderGroundTexture, chunkItem.AssetData.TerrainFirstFloorUnderGroundTexture);
		chunkItem.Chunk.MeshRenderer.sharedMaterial.SetTexture("_FirstFloorUnderGroundHeightTexture", chunkItem.AssetData.TerrainFirstFloorUnderGroundTexture);
	}

	private Texture2D DEBUG_DisableTerrain3DMeshesHidding(Texture2D mergedTexture)
	{
		Color[] pixels = mergedTexture.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			Color color = pixels[i];
			color.b = 1f;
			color.g = 1f;
			color.a = 0f;
			pixels[i] = color;
		}
		mergedTexture.SetPixels(pixels);
		mergedTexture.Apply();
		return mergedTexture;
	}

	private void ReplaceMaterials(List<(MeshRenderer, Material[], ShadowCastingMode)> floorsMaterials)
	{
		foreach (var floorsMaterial in floorsMaterials)
		{
			MeshRenderer item = floorsMaterial.Item1;
			Material[] item2 = floorsMaterial.Item2;
			ShadowCastingMode item3 = floorsMaterial.Item3;
			item.sharedMaterials = item2;
			item.shadowCastingMode = item3;
		}
		floorsMaterials.Clear();
	}

	private void OverrideFloorsMaterials(List<(MeshRenderer, Material[], ShadowCastingMode)> floorsMaterials, Material terrainFloorMaterial, bool topside)
	{
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!(allZone is ZoneWallObject zoneWallObject))
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in zoneWallObject.Platforms)
			{
				MeshRenderer meshRenderer = (topside ? platform.TopRenderer.MeshRenderer : platform.UndersideRenderer.MeshRenderer);
				if (!(meshRenderer == null))
				{
					floorsMaterials.Add((meshRenderer, meshRenderer.sharedMaterials, meshRenderer.shadowCastingMode));
					meshRenderer.shadowCastingMode = ShadowCastingMode.On;
					meshRenderer.sharedMaterials = new Material[1] { terrainFloorMaterial };
				}
			}
		}
	}

	private void ReplaceTerrainMaterials(List<(MeshRenderer, Material[])> materialList, Material material)
	{
		foreach (TerrainChunkItem chunk in TerrainManager.Instance.Chunks)
		{
			materialList.Add((chunk.Chunk.MeshRenderer, chunk.Chunk.MeshRenderer.sharedMaterials));
			chunk.Chunk.MeshRenderer.sharedMaterial = material;
		}
	}

	private static Texture2D RenderTextureToTexture(RenderTexture renderTexture, TextureFormat textureFormat)
	{
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, textureFormat, mipChain: false, linear: true);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		RenderTexture.active = active;
		texture2D.Apply();
		return texture2D;
	}

	private static void RenderTextureToTexture(RenderTexture renderTexture, Texture2D targetTexture)
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = renderTexture;
		targetTexture.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		RenderTexture.active = active;
		targetTexture.Apply();
	}
}
