using System.Collections.Generic;

public class DirtyObjectsLists
{
	public List<BoundingBox> BoundingBoxOnNavmesh = new List<BoundingBox>();

	public List<ItemObjectRoot> ItemOnNavmesh = new List<ItemObjectRoot>();

	public List<SegmentObject> SegmentOnNavmesh = new List<SegmentObject>();

	public List<ZoneWallObject> ZoneWalls = new List<ZoneWallObject>();

	public void AddDirty(BoundingBox boundingBox)
	{
		BoundingBoxOnNavmesh.AddUnique(boundingBox);
	}

	public void AddDirty(ItemObjectRoot itemObject)
	{
		ItemOnNavmesh.AddUnique(itemObject);
	}

	public void AddDirty(SegmentObject segment)
	{
		SegmentOnNavmesh.AddUnique(segment);
	}

	public void AddDirty(ZoneWallObject zoneWall)
	{
		ZoneWalls.AddUnique(zoneWall);
	}

	public int TotalDirty()
	{
		return BoundingBoxOnNavmesh.Count + ItemOnNavmesh.Count + SegmentOnNavmesh.Count + ZoneWalls.Count;
	}

	public bool IsDone()
	{
		return TotalDirty() == 0;
	}

	internal void ClearAllDirtyList()
	{
		BoundingBoxOnNavmesh.Clear();
		ItemOnNavmesh.Clear();
		SegmentOnNavmesh.Clear();
		ZoneWalls.Clear();
	}
}
