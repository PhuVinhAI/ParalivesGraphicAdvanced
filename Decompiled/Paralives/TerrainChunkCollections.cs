using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class TerrainChunkCollections : IEnumerable<TerrainChunkItem>, IEnumerable
{
	public struct TerrainChunkItemAndLocalCoord(TerrainChunkItem chunk, int2 localCoord, int localIndex)
	{
		public TerrainChunkItem ChunkItem = chunk;

		public int2 LocalCoord = localCoord;

		public int LocalIndex = localIndex;

		public void Deconstruct(out TerrainChunkItem chunkItem, out int2 localCoord, out int localIndex)
		{
			chunkItem = ChunkItem;
			localCoord = LocalCoord;
			localIndex = LocalIndex;
		}
	}

	public Dictionary<int2, TerrainChunkItem> _chunks = new Dictionary<int2, TerrainChunkItem>();

	public int HeightMapsPointCount;

	public float HeightMapsPointSpacing;

	public int SplatMapPixels;

	public int Terrain3DMeshPointCountByChunk;

	public BoundInt2D TerrainChunkIndexesBound { get; private set; }

	public BoundInt2D HeightMapPointsBound => new BoundInt2D(TerrainChunkIndexesBound.min.x * HeightMapsPointCount, TerrainChunkIndexesBound.min.y * HeightMapsPointCount, (TerrainChunkIndexesBound.max.x + 1) * HeightMapsPointCount, (TerrainChunkIndexesBound.max.y + 1) * HeightMapsPointCount);

	public BoundInt2D SplatMapPointsBound => new BoundInt2D(TerrainChunkIndexesBound.min.x * SplatMapPixels, TerrainChunkIndexesBound.min.y * SplatMapPixels, (TerrainChunkIndexesBound.max.x + 1) * SplatMapPixels, (TerrainChunkIndexesBound.max.y + 1) * SplatMapPixels);

	public Bounds TerrainBounds
	{
		get
		{
			if (_chunks.Count == 0)
			{
				return new Bounds(Vector3.zero, Vector3.zero);
			}
			float num = (float)TerrainChunkIndexesBound.min.x * HeightMapsPointSpacing * (float)HeightMapsPointCount;
			float num2 = (float)TerrainChunkIndexesBound.min.y * HeightMapsPointSpacing * (float)HeightMapsPointCount;
			float num3 = (float)(TerrainChunkIndexesBound.max.x + 1) * HeightMapsPointSpacing * (float)HeightMapsPointCount;
			float num4 = (float)(TerrainChunkIndexesBound.max.y + 1) * HeightMapsPointSpacing * (float)HeightMapsPointCount;
			return new Bounds(new Vector3((num3 + num) / 2f, 0f, (num4 + num2) / 2f), new Vector3(num3 - num, 0f, num4 - num2));
		}
	}

	public float SplatMapToHeightMapFactor => HeightMapsPointSpacing * (float)HeightMapsPointCount / (float)SplatMapPixels;

	public TerrainChunkItem this[int2 key]
	{
		get
		{
			if (!_chunks.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}
		set
		{
			Add(key, value);
		}
	}

	public IEnumerable<TerrainChunkItem> GetChunksEnumerator()
	{
		foreach (TerrainChunkItem value in _chunks.Values)
		{
			yield return value;
		}
	}

	public void Add(int2 key, TerrainChunkItem value)
	{
		_chunks.Add(key, value);
		TerrainChunkIndexesBound = TerrainChunkIndexesBound.Encapsulate(key);
	}

	public void Add(TerrainChunkItem value)
	{
		_chunks.Add(value.AssetData.IndexCoords, value);
		TerrainChunkIndexesBound = TerrainChunkIndexesBound.Encapsulate(value.AssetData.IndexCoords);
	}

	public int2 WorldPositionToHeightMapPositionInBounds(Vector3 worldPosition)
	{
		int x = (int)math.floor(worldPosition.x / HeightMapsPointSpacing);
		int y = (int)math.floor(worldPosition.z / HeightMapsPointSpacing);
		return HeightMapPointsBound.CoordsInBounds(new int2(x, y));
	}

	public int2 WorldPositionToHeightMapPosition(Vector3 worldPosition)
	{
		int x = Mathf.RoundToInt(worldPosition.x / HeightMapsPointSpacing);
		int y = Mathf.RoundToInt(worldPosition.z / HeightMapsPointSpacing);
		return new int2(x, y);
	}

	public int2 WorldPositionToChunkIndex(Vector3 worldPosition)
	{
		return new int2((int)math.floor(worldPosition.x / HeightMapsPointSpacing / (float)HeightMapsPointCount), (int)math.floor(worldPosition.z / HeightMapsPointSpacing / (float)HeightMapsPointCount));
	}

	public int2 HeightMapPositionToChunkIndex(int2 heightMapPosition)
	{
		return new int2((int)math.floor((float)heightMapPosition.x / (float)HeightMapsPointCount), (int)math.floor((float)heightMapPosition.y / (float)HeightMapsPointCount));
	}

	public int2 WorldPositionToSplatMapPosition(Vector3 worldPosition)
	{
		int x = Mathf.RoundToInt(worldPosition.x / SplatMapToHeightMapFactor);
		int y = Mathf.RoundToInt(worldPosition.z / SplatMapToHeightMapFactor);
		return new int2(x, y);
	}

	public int2 SplatMapPositionToChunkIndex(int2 splatMapPosition)
	{
		int x = (int)math.floor((float)splatMapPosition.x / (float)SplatMapPixels);
		int y = (int)math.floor((float)splatMapPosition.y / (float)SplatMapPixels);
		return new int2(x, y);
	}

	public Vector3 SplatMapPositionToWorldPosition(int2 splatMapPosition)
	{
		int num = splatMapPosition.x * HeightMapsPointCount / SplatMapPixels;
		int num2 = splatMapPosition.y * HeightMapsPointCount / SplatMapPixels;
		return new Vector3(num, 0f, num2);
	}

	public TerrainChunkItem GetTerrainChunkAtIndex(int2 index)
	{
		if (_chunks.TryGetValue(index, out var value))
		{
			return value;
		}
		return null;
	}

	public TerrainChunkItem GetTerrainChunkAtWorldPosition(Vector3 worldPosition)
	{
		int2 int5 = WorldPositionToHeightMapPosition(worldPosition);
		return GetTerrainChunkAtHeightMapPosition(int5.x, int5.y);
	}

	public TerrainChunkItem GetTerrainChunkAtHeightMapPosition(int x, int y)
	{
		int2 key = HeightMapPositionToChunkIndex(new int2(x, y));
		if (_chunks.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public TerrainChunkItemAndLocalCoord GetTerrainChunkAndLocalCoordAtSplatMapPosition(int x, int y)
	{
		int2 key = SplatMapPositionToChunkIndex(new int2(x, y));
		if (_chunks.TryGetValue(key, out var value))
		{
			int2 localCoord = new int2(x - value.AssetData.IndexCoords.x * SplatMapPixels + 1, y - value.AssetData.IndexCoords.y * SplatMapPixels + 1);
			int localIndex = localCoord.x + localCoord.y * (SplatMapPixels + 2);
			return new TerrainChunkItemAndLocalCoord(value, localCoord, localIndex);
		}
		return new TerrainChunkItemAndLocalCoord(null, new int2(-1, -1), -1);
	}

	public TerrainChunkItemAndLocalCoord GetTerrainChunkAndLocalCoordAtHeightMapPosition(int x, int y)
	{
		int2 key = HeightMapPositionToChunkIndex(new int2(x, y));
		if (_chunks.TryGetValue(key, out var value))
		{
			int2 localCoord = new int2(x - value.AssetData.IndexCoords.x * HeightMapsPointCount, y - value.AssetData.IndexCoords.y * HeightMapsPointCount);
			int localIndex = localCoord.x + localCoord.y * HeightMapsPointCount;
			return new TerrainChunkItemAndLocalCoord(value, localCoord, localIndex);
		}
		return new TerrainChunkItemAndLocalCoord(null, new int2(-1, -1), -1);
	}

	public TerrainChunkItemAndLocalCoord GetTerrainChunkAndLocalCoordAtWorldPosition(Vector3 position)
	{
		int2 int5 = WorldPositionToHeightMapPosition(position);
		return GetTerrainChunkAndLocalCoordAtHeightMapPosition(int5.x, int5.y);
	}

	public List<TerrainChunkItem> GetTerrainChunksWorldRect(Rect rect)
	{
		int2 int5 = HeightMapPositionToChunkIndex(WorldPositionToHeightMapPosition(new Vector3(rect.min.x, 0f, rect.min.y)));
		int2 int6 = HeightMapPositionToChunkIndex(WorldPositionToHeightMapPositionInBounds(new Vector3(rect.max.x, 0f, rect.max.y)));
		List<TerrainChunkItem> list = new List<TerrainChunkItem>();
		for (int i = int5.x; i <= int6.x; i++)
		{
			for (int j = int5.y; j <= int6.y; j++)
			{
				TerrainChunkItem terrainChunkAtIndex = GetTerrainChunkAtIndex(new int2(i, j));
				if (terrainChunkAtIndex != null)
				{
					list.Add(terrainChunkAtIndex);
				}
			}
		}
		return list;
	}

	public bool ContainsIndexCoords(int2 coords)
	{
		return _chunks.ContainsKey(coords);
	}

	public bool IsInBounds(int x, int y)
	{
		if (x >= 0 && x < HeightMapsPointCount && y >= 0)
		{
			return y < HeightMapsPointCount;
		}
		return false;
	}

	public IEnumerator<TerrainChunkItem> GetEnumerator()
	{
		return _chunks.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Remove(int2 coords)
	{
		if (_chunks.TryGetValue(coords, out var value))
		{
			value.AssetData.DisposeNativeArrays();
			Object.Destroy(value.Chunk.gameObject);
			_chunks.Remove(coords);
		}
	}
}
