using System.Collections.Generic;
using UnityEngine.AI;

internal class DirtyNavmeshLists
{
	public List<NavMeshSurface> Surfaces = new List<NavMeshSurface>();

	public List<TerrainChunk> TerrainChunksStiches = new List<TerrainChunk>();

	public Dictionary<ZoneWallObject, DirtyZoneWallObjectStiches> ZoneWallObjectStiches = new Dictionary<ZoneWallObject, DirtyZoneWallObjectStiches>();

	public bool IsDirty
	{
		get
		{
			if (Surfaces.Count <= 0)
			{
				return ZoneWallObjectStiches.Count > 0;
			}
			return true;
		}
	}

	public DirtyZoneWallObjectStiches GetOrAddDirtyZoneWallObject(ZoneWallObject zoneWallObject)
	{
		if (!ZoneWallObjectStiches.TryGetValue(zoneWallObject, out var value))
		{
			value = new DirtyZoneWallObjectStiches();
			ZoneWallObjectStiches.Add(zoneWallObject, value);
		}
		return value;
	}

	public void MarkDirtyTerrainChunk(TerrainChunk terrainChunk)
	{
		TerrainChunksStiches.AddUnique(terrainChunk);
		Surfaces.AddUnique(terrainChunk.NavMeshSurface);
	}

	public void AddDirty(NavMeshSurface surface)
	{
		Surfaces.AddUnique(surface);
	}
}
