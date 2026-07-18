using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Setting;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

public class TerrainManager : MonoBehaviour
{
	public struct SetHeightsInCircleHeightFunctionParams
	{
		public TerrainChunkCollections.TerrainChunkItemAndLocalCoord ChunkItemAndLocalCoord;

		public int2 HeightMapPosition;

		public float DistanceRatio;
	}

	public TerrainChunk TerrainChunkModel;

	private bool _saveDirty;

	public static TerrainManager Instance { get; private set; }

	public TerrainChunkCollections Chunks { get; private set; } = new TerrainChunkCollections();

	public AssetTerrainData TerrainData { get; private set; }

	public bool CanLoadTerrain { get; set; }

	public bool Inited => TerrainData != null;

	private void Awake()
	{
		Instance = this;
		TerrainChunkModel.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (_saveDirty)
		{
			TownManager.Instance.CurrentTown.Terrain.IsSaveDirty = true;
			_saveDirty = false;
		}
	}

	private void LateUpdate()
	{
		UpdateSplatMaps();
	}

	private void UpdateSplatMaps()
	{
		foreach (TerrainChunkItem chunk in Chunks)
		{
			for (int i = 0; i < chunk.IsSplatMapDirty.Length; i++)
			{
				if (chunk.IsSplatMapDirty[i])
				{
					chunk.IsSplatMapDirty[i] = false;
					if (!(chunk.AssetData.SplatMaps[i] == null))
					{
						UpdateSplatMap(chunk.AssetData.IndexCoords, i);
					}
				}
			}
		}
	}

	public void LoadTerrain(AssetTerrainData terrain)
	{
		UnloadTerrain();
		TerrainData = terrain;
		Chunks.HeightMapsPointCount = terrain.PointCountByChunk;
		Chunks.HeightMapsPointSpacing = terrain.PointSpacing;
		Chunks.SplatMapPixels = terrain.SplatMapPixels;
		Chunks.Terrain3DMeshPointCountByChunk = terrain.Terrain3DMeshPointCountByChunk;
		if (terrain.Chunks == null || terrain.Chunks.Count == 0)
		{
			UnityEngine.Debug.LogError("No terrain chunks to load");
			return;
		}
		foreach (AssetTerrainChunkData chunk in terrain.Chunks)
		{
			CreateNewTerrainChunk(chunk);
		}
		TerrainFootprintManager.Instance?.Init(terrain.PointSpacing, terrain.PointCountByChunk);
	}

	public static AssetTerrainChunkData CreateNewTerrainChunkData(int2 coords, int heightMapsPointCount)
	{
		int num = heightMapsPointCount * heightMapsPointCount;
		AssetTerrainChunkData assetTerrainChunkData = new AssetTerrainChunkData
		{
			IndexCoords = new int2(coords.x, coords.y),
			Height = new float[num],
			SplatMaps = new Texture2D[4],
			ComputedHeights = new NativeArray<float>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			HeightsSourceData = new NativeArray<HeightSourceData>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
			TerrainMaterial = new byte[num],
			TerrainMaterialData = new NativeArray<int>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory)
		};
		for (int i = 0; i < num; i++)
		{
			assetTerrainChunkData.HeightsSourceData[i] = new HeightSourceData
			{
				BaseHeight = 0f
			};
			assetTerrainChunkData.ComputedHeights[i] = 0f;
			assetTerrainChunkData.TerrainMaterialData[i] = 0;
		}
		return assetTerrainChunkData;
	}

	public void CreateAndAddTerrainChunkAtCoords(int2 coords)
	{
		if (!Chunks.ContainsIndexCoords(coords))
		{
			AssetTerrainChunkData assetTerrainChunkData = CreateNewTerrainChunkData(coords, Chunks.HeightMapsPointCount);
			TerrainData.Chunks.Add(assetTerrainChunkData);
			CreateNewTerrainChunk(assetTerrainChunkData).NavMeshSurface.BuildNavMesh();
			TerrainChunkItem terrainChunkAtIndex = Chunks.GetTerrainChunkAtIndex(new int2(coords.x - 1, coords.y));
			if (terrainChunkAtIndex != null)
			{
				terrainChunkAtIndex.IsTerrainMeshDirty = true;
			}
			TerrainChunkItem terrainChunkAtIndex2 = Chunks.GetTerrainChunkAtIndex(new int2(coords.x, coords.y - 1));
			if (terrainChunkAtIndex2 != null)
			{
				terrainChunkAtIndex2.IsTerrainMeshDirty = true;
			}
			TerrainChunkItem terrainChunkAtIndex3 = Chunks.GetTerrainChunkAtIndex(new int2(coords.x - 1, coords.y - 1));
			if (terrainChunkAtIndex3 != null)
			{
				terrainChunkAtIndex3.IsTerrainMeshDirty = true;
			}
			_saveDirty = true;
		}
	}

	public void SetAllTerrain3DMeshesDirty()
	{
		foreach (TerrainChunkItem chunk in Chunks)
		{
			chunk.IsTerrain3dMeshesDirty = true;
			chunk.IsTerrainFootprintTextureDirty = true;
		}
		_saveDirty = true;
	}

	public bool IsOneChunkDirty()
	{
		foreach (TerrainChunkItem chunk in Chunks)
		{
			if (chunk.IsTerrain3dMeshesDirty || chunk.IsTerrainFootprintTextureDirty)
			{
				return true;
			}
		}
		return false;
	}

	private TerrainChunk CreateNewTerrainChunk(AssetTerrainChunkData chunkData)
	{
		if (Chunks.ContainsIndexCoords(chunkData.IndexCoords))
		{
			UnityEngine.Debug.LogError($"Trying to add a terrain chunk at coords {chunkData.IndexCoords} but there is already a chunk there");
			return null;
		}
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		TerrainChunk terrainChunk = UnityEngine.Object.Instantiate(TerrainChunkModel, base.transform);
		terrainChunk.Init(chunkData.IndexCoords, Chunks.HeightMapsPointCount, Chunks.HeightMapsPointSpacing, TerrainData.SplatMapPixels);
		terrainChunk.MeshRenderer.sharedMaterial.SetFloat("_TerrainOffsetForFloorAlphaMask", terrain.TerrainOffsetForFloorAlphaMask);
		terrainChunk.MeshRenderer.sharedMaterial.SetVector("_TerrainHeightMinMax", new Vector2(terrain.TerrainMinHeight, terrain.TerrainMaxHeight));
		terrainChunk.gameObject.SetActive(value: true);
		for (int i = 0; i < chunkData.SplatMaps.Length; i++)
		{
			terrainChunk.LoadSplatMapToChunk(i, chunkData.SplatMaps[i]);
		}
		TerrainChunkItem value = new TerrainChunkItem(chunkData, terrainChunk)
		{
			IsTerrainMeshDirty = true
		};
		Chunks[chunkData.IndexCoords] = value;
		return terrainChunk;
	}

	private void OnDestroy()
	{
		UnloadTerrain();
	}

	public void UnloadTerrain()
	{
		if (TerrainData == null)
		{
			return;
		}
		foreach (TerrainChunkItem chunk in Chunks)
		{
			chunk.AssetData.DisposeNativeArrays();
			UnityEngine.Object.Destroy(chunk.Chunk.gameObject);
		}
		Chunks = new TerrainChunkCollections();
		TerrainData = null;
		Terrain3dMeshesManager.Instance?.ClearTerrain3DMeshVisuals();
	}

	public void UpdateLotTerrain(ulong lotGUID)
	{
		if (lotGUID == 0L)
		{
			return;
		}
		Vector3[] array = null;
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter && allZone is LotPerimeterZoneObject lotPerimeterZoneObject && lotPerimeterZoneObject.RealLotGUID == lotGUID)
			{
				array = new Vector3[lotPerimeterZoneObject.Segments.Count];
				for (int i = 0; i < lotPerimeterZoneObject.Segments.Count; i++)
				{
					array[i] = lotPerimeterZoneObject.Segments[i].FirstNode.Position;
				}
			}
		}
		if (array == null)
		{
			return;
		}
		Rect boundingRectOfPointsXZ = MathExtensions.GetBoundingRectOfPointsXZ(array);
		foreach (TerrainChunkItem item in Chunks.GetTerrainChunksWorldRect(boundingRectOfPointsXZ))
		{
			item.IsTerrainFootprintTextureDirty = true;
			PathfindingManager.Instance.SetTerrainChunkDirty(item.Chunk);
		}
	}

	public (bool IsInsideLots, int2 position) GetTerrainCursorHeightMapPosition(Player player)
	{
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetTerrainCursor.GUID);
		Vector3 position = widget.Transform.position;
		position.y = 0f;
		return new ValueTuple<bool, int2>(item2: Chunks.WorldPositionToHeightMapPosition(position), item1: widget.MeshRenderer.isVisible);
	}

	public (bool inBounds, float height) GetInBoundsAndHeightAtWorldPosition(Vector3 position)
	{
		if (Chunks.GetTerrainChunkAtWorldPosition(position) == null)
		{
			return (inBounds: false, height: 0f);
		}
		return (inBounds: true, height: GetHeightAtWorldPosition(position));
	}

	public float GetHeightAtWorldPosition(Vector3 position)
	{
		if (Chunks.GetTerrainChunkAtWorldPosition(position) == null)
		{
			return 0f;
		}
		float heightMapsPointSpacing = Chunks.HeightMapsPointSpacing;
		float num = position.x / heightMapsPointSpacing;
		float num2 = position.z / heightMapsPointSpacing;
		int num3 = Mathf.FloorToInt(num);
		int num4 = Mathf.FloorToInt(num2);
		int x = Mathf.CeilToInt(num);
		int y = Mathf.CeilToInt(num2);
		float t = num - (float)num3;
		float t2 = num2 - (float)num4;
		float heightAtHeightMapPosition = GetHeightAtHeightMapPosition(num3, num4);
		float heightAtHeightMapPosition2 = GetHeightAtHeightMapPosition(x, num4);
		float heightAtHeightMapPosition3 = GetHeightAtHeightMapPosition(num3, y);
		float heightAtHeightMapPosition4 = GetHeightAtHeightMapPosition(x, y);
		float a = Mathf.Lerp(heightAtHeightMapPosition, heightAtHeightMapPosition2, t);
		float b = Mathf.Lerp(heightAtHeightMapPosition3, heightAtHeightMapPosition4, t);
		return Mathf.Lerp(a, b, t2);
	}

	public float GetHeightAtHeightMapPosition(int x, int y)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem == null)
		{
			return 0f;
		}
		return terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.ComputedHeights[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex];
	}

	public void IncrementHeightAtHeightMapPosition(int x, int y, float value)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem != null)
		{
			HeightSourceData heightSourceData = terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.HeightsSourceData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex];
			heightSourceData.BaseHeight += value;
			terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.HeightsSourceData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex] = heightSourceData;
			SetHeightDirty(terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem, terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex, heightSourceData);
		}
	}

	public void SetHeightAtHeightMapPosition(int x, int y, float value)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem != null)
		{
			HeightSourceData heightSourceData = terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.HeightsSourceData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex];
			heightSourceData.BaseHeight = value;
			terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.HeightsSourceData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex] = heightSourceData;
			SetHeightDirty(terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem, terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex, heightSourceData);
		}
	}

	public void SetStampedHeightAtHeightMapPosition(int x, int y, float value, float strength)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem != null)
		{
			HeightSourceData heightSourceData = terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.HeightsSourceData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex];
			heightSourceData.StampedHeight = value;
			heightSourceData.StampedHeightStrength = strength;
			terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.HeightsSourceData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex] = heightSourceData;
			SetHeightDirty(terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem, terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex, heightSourceData);
		}
	}

	private void SetHeightDirty(TerrainChunkItem chunkItem, int index, HeightSourceData heightSourceData)
	{
		chunkItem.AssetData.ComputedHeights[index] = heightSourceData.GetComputedHeight();
		chunkItem.IsTerrainMeshDirty = true;
		_saveDirty = true;
		ItemManager.Instance.UpdateItemsOnTerrain();
	}

	public IEnumerable<SetHeightsInCircleHeightFunctionParams> GetPointsInCircleInHeight(int2 center, int radius)
	{
		BoundInt2D drawBounds = new BoundInt2D(center, center).Grow(radius);
		drawBounds = Chunks.HeightMapPointsBound.Intersect(drawBounds);
		for (int i = drawBounds.Left; i <= drawBounds.Right; i++)
		{
			for (int j = drawBounds.Bottom; j <= drawBounds.Top; j++)
			{
				int2 int5 = new int2(i, j);
				if (!(math.distance(center, int5) > (float)radius))
				{
					yield return new SetHeightsInCircleHeightFunctionParams
					{
						ChunkItemAndLocalCoord = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(i, j),
						HeightMapPosition = int5,
						DistanceRatio = math.clamp(math.distance(center, int5) / (float)radius, 0f, 1f)
					};
				}
			}
		}
	}

	public IEnumerable<SetHeightsInCircleHeightFunctionParams> GetPointsInCircleInHeight2(int2 center, int radius)
	{
		BoundInt2D drawBounds = new BoundInt2D(center, center).Grow(radius);
		drawBounds = Chunks.HeightMapPointsBound.Intersect(drawBounds);
		for (int y = drawBounds.Bottom; y <= drawBounds.Top; y++)
		{
			TerrainChunkItem terrainChunkItem = null;
			for (int x = drawBounds.Left; x <= drawBounds.Right; x++)
			{
				if (terrainChunkItem == null || x % Chunks.HeightMapsPointCount == 0)
				{
					terrainChunkItem = Chunks.GetTerrainChunkAtHeightMapPosition(x, y);
				}
				int2 int5 = new int2(x, y);
				if (!(math.distance(center, int5) > (float)radius))
				{
					int2 localCoord = new int2(x - terrainChunkItem.AssetData.IndexCoords.x * Chunks.HeightMapsPointCount, y - terrainChunkItem.AssetData.IndexCoords.y * Chunks.HeightMapsPointCount);
					int localIndex = localCoord.x + localCoord.y * Chunks.HeightMapsPointCount;
					yield return new SetHeightsInCircleHeightFunctionParams
					{
						ChunkItemAndLocalCoord = new TerrainChunkCollections.TerrainChunkItemAndLocalCoord(terrainChunkItem, localCoord, localIndex),
						HeightMapPosition = int5,
						DistanceRatio = math.clamp(math.distance(center, int5) / (float)radius, 0f, 1f)
					};
				}
			}
		}
	}

	private void LoadSplatMapToChunk(TerrainChunkItem chunkItem, int splatMapIndex, Texture2D texture2D)
	{
		chunkItem.AssetData.SplatMaps[splatMapIndex] = texture2D;
		chunkItem.IsSplatMapDirty[splatMapIndex] = true;
		chunkItem.Chunk.LoadSplatMapToChunk(splatMapIndex, texture2D);
	}

	public static Texture2D CreateSplatMapTexture(int splatMapPixels, bool fill)
	{
		Texture2D texture2D = new Texture2D(splatMapPixels + 2, splatMapPixels + 2, TextureFormat.RGBA32, mipChain: false)
		{
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp
		};
		if (fill)
		{
			Color[] array = new Color[texture2D.width * texture2D.height];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Color(0f, 0f, 0f, 0f);
			}
			texture2D.SetPixels(array);
			texture2D.Apply();
		}
		return texture2D;
	}

	public void UpdateSplatMap(int2 indexCoords, int splatMapIndex)
	{
		TerrainChunkItem terrainChunkAtIndex = Chunks.GetTerrainChunkAtIndex(indexCoords);
		if (terrainChunkAtIndex == null)
		{
			return;
		}
		Texture2D texture2D = terrainChunkAtIndex.AssetData.SplatMaps[splatMapIndex];
		if (texture2D == null)
		{
			return;
		}
		terrainChunkAtIndex.AssetData.SplatMapsWasModified[splatMapIndex] = true;
		TerrainChunkItem terrainChunkAtIndex2 = Chunks.GetTerrainChunkAtIndex(new int2(indexCoords.x, indexCoords.y + 1));
		TerrainChunkItem terrainChunkAtIndex3 = Chunks.GetTerrainChunkAtIndex(new int2(indexCoords.x, indexCoords.y - 1));
		TerrainChunkItem terrainChunkAtIndex4 = Chunks.GetTerrainChunkAtIndex(new int2(indexCoords.x - 1, indexCoords.y));
		TerrainChunkItem terrainChunkAtIndex5 = Chunks.GetTerrainChunkAtIndex(new int2(indexCoords.x + 1, indexCoords.y));
		Color[] pixels = texture2D.GetPixels();
		if (terrainChunkAtIndex2 != null)
		{
			Texture2D texture2D2 = terrainChunkAtIndex2.AssetData.SplatMaps[splatMapIndex];
			if (texture2D2 != null)
			{
				for (int i = 0; i < texture2D.width; i++)
				{
					Color pixel = texture2D2.GetPixel(i, 1);
					pixels[i + (texture2D.height - 1) * texture2D.width] = pixel;
				}
			}
		}
		if (terrainChunkAtIndex3 != null)
		{
			Texture2D texture2D3 = terrainChunkAtIndex3.AssetData.SplatMaps[splatMapIndex];
			if (texture2D3 != null)
			{
				for (int j = 0; j < texture2D.width; j++)
				{
					Color pixel2 = texture2D3.GetPixel(j, texture2D.height - 2);
					pixels[j] = pixel2;
				}
			}
		}
		if (terrainChunkAtIndex4 != null)
		{
			Texture2D texture2D4 = terrainChunkAtIndex4.AssetData.SplatMaps[splatMapIndex];
			if (texture2D4 != null)
			{
				for (int k = 0; k < texture2D.height; k++)
				{
					Color pixel3 = texture2D4.GetPixel(texture2D.width - 2, k);
					pixels[k * texture2D.width] = pixel3;
				}
			}
		}
		if (terrainChunkAtIndex5 != null)
		{
			Texture2D texture2D5 = terrainChunkAtIndex5.AssetData.SplatMaps[splatMapIndex];
			if (texture2D5 != null)
			{
				for (int l = 0; l < texture2D.height; l++)
				{
					Color pixel4 = texture2D5.GetPixel(1, l);
					pixels[texture2D.width - 1 + l * texture2D.width] = pixel4;
				}
			}
		}
		texture2D.SetPixels(pixels);
		texture2D.Apply();
	}

	public float GetSplatMapPixel(int x, int y, int textureIndex)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtSplatMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtSplatMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem == null)
		{
			return 0f;
		}
		Texture2D texture2D = terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem.AssetData.SplatMaps[Mathf.FloorToInt((float)textureIndex / 4f)];
		if (texture2D == null)
		{
			return 0f;
		}
		Color pixel = texture2D.GetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y);
		int index = textureIndex % 4;
		return pixel[index];
	}

	public float[] GetSplatMapPixels(int x, int y)
	{
		float[] array = new float[15];
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtSplatMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtSplatMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem == null)
		{
			return array;
		}
		for (int i = 0; i < 4; i++)
		{
			Texture2D texture2D = terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem.AssetData.SplatMaps[i];
			if (texture2D != null)
			{
				Color pixel = texture2D.GetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y);
				array[i * 4] = pixel.r;
				array[i * 4 + 1] = pixel.g;
				array[i * 4 + 2] = pixel.b;
				if (i < 3)
				{
					array[i * 4 + 3] = pixel.a;
				}
			}
		}
		return array;
	}

	public void SetTerrainPaintPixels(int x, int y, float[] alpha)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtSplatMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtSplatMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem == null)
		{
			UnityEngine.Debug.Log($"No chunk found at {x},{y}");
			return;
		}
		terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem.IsTerrainFootprintTextureDirty = true;
		for (int i = 0; i < 4; i++)
		{
			bool createIfMissing = ((alpha[i * 4] > 0f) | (alpha[i * 4 + 1] > 0f) | (alpha[i * 4 + 2] > 0f)) || (i < 3 && alpha[i * 4 + 3] > 0f);
			Texture2D splatMap = GetSplatMap(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, i, createIfMissing);
			if (!(splatMap == null))
			{
				Color clear = Color.clear;
				clear.r = alpha[i * 4];
				clear.g = alpha[i * 4 + 1];
				clear.b = alpha[i * 4 + 2];
				if (i < 3)
				{
					clear.a = alpha[i * 4 + 3];
				}
				splatMap.SetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y, clear);
				SetSplatMapDirty(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, i, x, y);
			}
		}
	}

	private void SetSplatMapDirty(TerrainChunkItem chunkItem, int splatMapIndex, int splatPixelX, int splatPixelY)
	{
		chunkItem.IsSplatMapDirty[splatMapIndex] = true;
		if (splatPixelX == 0)
		{
			TerrainChunkItem terrainChunkAtIndex = Chunks.GetTerrainChunkAtIndex(chunkItem.AssetData.IndexCoords + new int2(-1, 0));
			if (terrainChunkAtIndex != null)
			{
				terrainChunkAtIndex.IsSplatMapDirty[splatMapIndex] = true;
			}
		}
		if (splatPixelX == Chunks.SplatMapPixels - 1)
		{
			TerrainChunkItem terrainChunkAtIndex2 = Chunks.GetTerrainChunkAtIndex(chunkItem.AssetData.IndexCoords + new int2(1, 0));
			if (terrainChunkAtIndex2 != null)
			{
				terrainChunkAtIndex2.IsSplatMapDirty[splatMapIndex] = true;
			}
		}
		if (splatPixelY == 0)
		{
			TerrainChunkItem terrainChunkAtIndex3 = Chunks.GetTerrainChunkAtIndex(chunkItem.AssetData.IndexCoords + new int2(0, -1));
			if (terrainChunkAtIndex3 != null)
			{
				terrainChunkAtIndex3.IsSplatMapDirty[splatMapIndex] = true;
			}
		}
		if (splatPixelY == Chunks.SplatMapPixels - 1)
		{
			TerrainChunkItem terrainChunkAtIndex4 = Chunks.GetTerrainChunkAtIndex(chunkItem.AssetData.IndexCoords + new int2(0, 1));
			if (terrainChunkAtIndex4 != null)
			{
				terrainChunkAtIndex4.IsSplatMapDirty[splatMapIndex] = true;
			}
		}
	}

	public void SetTerrainTallMeshPixel(int x, int y, float value, bool isTall)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtSplatMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtSplatMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem != null)
		{
			int2 localCoord = terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord;
			Texture2D splatMap = GetSplatMap(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, 0, createIfMissing: true);
			Color pixel = splatMap.GetPixel(localCoord.x, localCoord.y);
			if (isTall)
			{
				pixel.r = Mathf.Max(pixel.r, value);
			}
			else
			{
				pixel.r = Mathf.Min(pixel.r, 1f - value);
			}
			splatMap.SetPixel(localCoord.x, localCoord.y, pixel);
			SetSplatMapDirty(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, 0, localCoord.x, localCoord.y);
			terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem.IsTerrain3dMeshesDirty = true;
			terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem.IsTerrainFootprintTextureDirty = true;
		}
	}

	public void SetTerrainPaintPixel(int x, int y, float alpha, float eraceBorder, int textureIndex)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtSplatMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtSplatMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem == null)
		{
			return;
		}
		int num = Mathf.FloorToInt((float)textureIndex / 4f);
		bool flag = false;
		Texture2D texture2D = null;
		for (int i = 0; i < 4; i++)
		{
			Texture2D splatMap = GetSplatMap(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, i, i == num);
			if (splatMap == null)
			{
				continue;
			}
			Color pixel = splatMap.GetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y);
			for (int j = 0; j < 4; j++)
			{
				int num2 = i * 4 + j;
				if (num2 == textureIndex)
				{
					pixel[j] = Mathf.Max(pixel[j], alpha);
					texture2D = splatMap;
				}
				else if (num2 > textureIndex)
				{
					flag |= pixel[j] > 0.99f;
					pixel[j] = Mathf.Min(pixel[j], eraceBorder);
				}
			}
			splatMap.SetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y, pixel);
			SetSplatMapDirty(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, i, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y);
		}
		if (flag && textureIndex > 0)
		{
			Color pixel2 = texture2D.GetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y);
			pixel2[textureIndex % 4] = 1f;
			texture2D.SetPixel(terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y, pixel2);
			SetSplatMapDirty(terrainChunkAndLocalCoordAtSplatMapPosition.ChunkItem, num, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.x, terrainChunkAndLocalCoordAtSplatMapPosition.LocalCoord.y);
		}
	}

	public Texture2D GetSplatMap(TerrainChunkItem chunkItem, int splatMapIndex, bool createIfMissing)
	{
		Texture2D texture2D = chunkItem.AssetData.SplatMaps[splatMapIndex];
		if (createIfMissing && texture2D == null)
		{
			texture2D = CreateSplatMapTexture(Chunks.SplatMapPixels, fill: true);
			LoadSplatMapToChunk(chunkItem, splatMapIndex, texture2D);
		}
		return texture2D;
	}

	public Terrain3DMeshItem GetTerrainMaterial3DMeshAtWorldPosition(Vector3 worldPosition)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtWorldPosition = Chunks.GetTerrainChunkAndLocalCoordAtWorldPosition(worldPosition);
		if (terrainChunkAndLocalCoordAtWorldPosition.ChunkItem == null)
		{
			return null;
		}
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		int num = terrainChunkAndLocalCoordAtWorldPosition.ChunkItem.AssetData.TerrainMaterialData[terrainChunkAndLocalCoordAtWorldPosition.LocalIndex];
		return terrain.GetTerrain3DMeshByGUID((byte)num);
	}

	public int GetTerrainMaterialtAt(int x, int y)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem == null)
		{
			return 0;
		}
		return terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.TerrainMaterialData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex];
	}

	public void SetTerrainMaterialAt(int x, int y, int materialGUID)
	{
		TerrainChunkCollections.TerrainChunkItemAndLocalCoord terrainChunkAndLocalCoordAtHeightMapPosition = Chunks.GetTerrainChunkAndLocalCoordAtHeightMapPosition(x, y);
		if (terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem != null)
		{
			terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.TerrainMaterial[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex] = (byte)materialGUID;
			terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.AssetData.TerrainMaterialData[terrainChunkAndLocalCoordAtHeightMapPosition.LocalIndex] = materialGUID;
			terrainChunkAndLocalCoordAtHeightMapPosition.ChunkItem.IsTerrain3dMeshesDirty = true;
			_saveDirty = true;
		}
	}

	public void LoadTerrainHeightFromMesh()
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		if (terrain.MeshToLoadTerrainFrom == 0L)
		{
			UnityEngine.Debug.LogError("Field MeshToLoadTerrainFrom should'nt be empty in Terrain Settings.");
			return;
		}
		if (!Inited)
		{
			UnityEngine.Debug.LogError("Terrain is not inited");
			return;
		}
		AssetMesh assetMesh = (AssetMesh)AssetManager.Instance.GetAsset(terrain.MeshToLoadTerrainFrom);
		if (assetMesh == null)
		{
			UnityEngine.Debug.LogError($"Could not load terrain from mesh. Mesh with GUID {terrain.MeshToLoadTerrainFrom} does not exist.");
			return;
		}
		assetMesh.AsyncLoad = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Vector3[] vertices = assetMesh.Mesh.vertices;
		foreach (TerrainChunkItem chunk in Chunks)
		{
			float num = (float)(chunk.AssetData.IndexCoords.x * Chunks.HeightMapsPointCount) * Chunks.HeightMapsPointSpacing;
			float num2 = (float)(chunk.AssetData.IndexCoords.y * Chunks.HeightMapsPointCount) * Chunks.HeightMapsPointSpacing;
			List<Vector3> list = new List<Vector3>();
			float num3 = num - (float)Chunks.HeightMapsPointCount * Chunks.HeightMapsPointSpacing;
			float num4 = num2 - (float)Chunks.HeightMapsPointCount * Chunks.HeightMapsPointSpacing;
			float num5 = num + (float)(Chunks.HeightMapsPointCount + 1) * Chunks.HeightMapsPointSpacing;
			float num6 = num2 + (float)(Chunks.HeightMapsPointCount + 1) * Chunks.HeightMapsPointSpacing;
			Vector3[] array = vertices;
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 item = array[i];
				if (item.x >= num3 && item.x <= num5 && item.z >= num4 && item.z <= num6)
				{
					list.Add(item);
				}
			}
			_ = chunk.AssetData.HeightsSourceData;
			for (int j = 0; j < Chunks.HeightMapsPointCount; j++)
			{
				for (int k = 0; k < Chunks.HeightMapsPointCount; k++)
				{
					int index = j + k * Chunks.HeightMapsPointCount;
					float num7 = num + (float)j * Chunks.HeightMapsPointSpacing;
					float num8 = num2 + (float)k * Chunks.HeightMapsPointSpacing;
					foreach (Vector3 item2 in list)
					{
						if (Mathf.Abs(item2.x - num7) <= terrain.MeshLoadingDistanceThreshold && Mathf.Abs(item2.z - num8) <= terrain.MeshLoadingDistanceThreshold)
						{
							HeightSourceData value = chunk.AssetData.HeightsSourceData[index];
							value.BaseHeight = item2.y;
							chunk.AssetData.HeightsSourceData[index] = value;
							chunk.AssetData.ComputedHeights[index] = value.GetComputedHeight();
							break;
						}
					}
				}
			}
			_saveDirty = true;
			chunk.IsTerrainMeshDirty = true;
		}
		ItemManager.Instance.UpdateItemsOnTerrain();
		stopwatch.Stop();
		UnityEngine.Debug.Log($"Loaded terrain {assetMesh.FileName} from mesh in {stopwatch.ElapsedMilliseconds}ms");
	}

	public void ValidateTerrainHeightFromMeshFile()
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		if (terrain.MeshToLoadTerrainFrom == 0L)
		{
			UnityEngine.Debug.LogError("Field MeshToLoadTerrainFrom should'nt be empty in Terrain Settings.");
			return;
		}
		if (!Inited)
		{
			UnityEngine.Debug.LogError("Terrain is not inited");
			return;
		}
		AssetMesh assetMesh = (AssetMesh)AssetManager.Instance.GetAsset(terrain.MeshToLoadTerrainFrom);
		if (assetMesh == null)
		{
			UnityEngine.Debug.LogError($"Could not load terrain from mesh. Mesh with GUID {terrain.MeshToLoadTerrainFrom} does not exist.");
			return;
		}
		assetMesh.AsyncLoad = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Vector3[] vertices = assetMesh.Mesh.vertices;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		float num2 = terrain.MeshLoadingDistanceThreshold / Chunks.HeightMapsPointSpacing;
		Vector3[] array = vertices;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = array[i];
			float num3 = vector.x / Chunks.HeightMapsPointSpacing;
			if (Mathf.Abs(num3 - Mathf.Round(num3)) > num2)
			{
				stringBuilder.Append($"Vertix at {vector} has x difference of {Mathf.Abs(num3 - Mathf.Round(num3))} and should be less than {num2}.\n");
				num++;
				continue;
			}
			float num4 = vector.z / Chunks.HeightMapsPointSpacing;
			if (Mathf.Abs(num4 - Mathf.Round(num4)) > num2)
			{
				stringBuilder.Append($"Vertix at {vector} has z difference of {Mathf.Abs(num4 - Mathf.Round(num4))} and should be less than {num2}.\n");
				num++;
			}
		}
		string text = stringBuilder.ToString();
		stopwatch.Stop();
		if (text == "")
		{
			UnityEngine.Debug.Log($"Terrain file {assetMesh.FileName} with threshold of {terrain.MeshLoadingDistanceThreshold} is <b>VALIDE</b>. Took {stopwatch.ElapsedMilliseconds}ms");
			return;
		}
		UnityEngine.Debug.LogError($"Terrain file {assetMesh.FileName} with threshold of {terrain.MeshLoadingDistanceThreshold} is <b>INVALIDE</b> with {num} invalid vertices. Took {stopwatch.ElapsedMilliseconds}ms\n{text}");
	}
}
