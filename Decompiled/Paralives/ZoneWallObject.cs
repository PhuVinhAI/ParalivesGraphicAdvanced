using System.Collections.Generic;

public class ZoneWallObject : ZoneObject
{
	public List<ZoneWallPlatformObject> Platforms = new List<ZoneWallPlatformObject>();

	public float LastTimeEdited;

	public override SegmentTypes SegmentType => SegmentTypes.Wall;

	private void OnDestroy()
	{
		foreach (ZoneWallPlatformObject platform in Platforms)
		{
			foreach (ItemObjectRoot itemsOnThi in platform.ItemsOnThis)
			{
				ItemManager.Instance.DirtyItemOnFloor.AddUnique(itemsOnThi);
			}
		}
	}

	public override int GetPrice()
	{
		int num = 0;
		foreach (ZoneWallPlatformObject platform in Platforms)
		{
			if (!platform.IsCeiling && platform.Height > 0)
			{
				num += MoneyManager.GetPlatformCost(SurfaceArea);
			}
		}
		return num;
	}
}
