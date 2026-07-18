using System;
using System.Collections.Generic;

[Serializable]
public class AssetLotDataZone : AssetSegmentDataZone
{
	public int Layer;

	public float LastTimeEdited;

	public List<AssetLotDataZonePlatform> ZonePlatforms;
}
