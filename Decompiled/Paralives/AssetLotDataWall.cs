using System;
using System.Collections.Generic;

[Serializable]
public class AssetLotDataWall : AssetSegmentDataSegment
{
	public int Height;

	public int Thickness;

	public int Layer;

	public int PlacedAtHeight;

	public List<AssetLotDataWallSection> WallSections;

	public bool AlwaysMergedWithImpostor;
}
