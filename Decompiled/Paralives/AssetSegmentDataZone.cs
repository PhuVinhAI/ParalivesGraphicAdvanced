using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AssetSegmentDataZone
{
	public int InstanceID;

	public Vector3 AveragePosition;

	public float SurfaceArea;

	public List<AssetSegmentDataZoneSegment> SegmentInstanceIDs;

	public AssetSegmentDataLotSegmentZone LotData;
}
