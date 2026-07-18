using System.Collections.Generic;

internal class DirtyZoneWallObjectStiches
{
	public List<ZoneWallPlatformObject> ZoneWallPlatformObject = new List<ZoneWallPlatformObject>();

	public bool AllPlaformDirty;

	public List<SegmentWallObject> SegmentWallObject = new List<SegmentWallObject>();

	public bool AllSegmentDirty;
}
