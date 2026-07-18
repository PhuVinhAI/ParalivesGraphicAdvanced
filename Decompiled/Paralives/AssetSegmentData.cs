using System;
using System.Collections.Generic;

[Serializable]
public class AssetSegmentData
{
	public List<AssetSegmentDataNode> Nodes = new List<AssetSegmentDataNode>();

	public List<AssetSegmentDataSegment> Segments = new List<AssetSegmentDataSegment>();

	public List<AssetSegmentDataZone> Zones = new List<AssetSegmentDataZone>();
}
