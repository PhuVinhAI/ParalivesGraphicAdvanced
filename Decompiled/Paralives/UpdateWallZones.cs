using System;
using System.Collections.Generic;

public class UpdateWallZones : ParaSystemBase
{
	public override void Update()
	{
		if (ZoneManager.Instance.DirtyWallZones.Count == 0)
		{
			return;
		}
		Dictionary<SegmentObject, List<int>> dictionary = new Dictionary<SegmentObject, List<int>>();
		List<int> list = new List<int>();
		foreach (ZoneWallObject dirtyWallZone in ZoneManager.Instance.DirtyWallZones)
		{
			dirtyWallZone.Position = dirtyWallZone.Segments[0].FirstNode.Position;
			list.Clear();
			foreach (ZoneWallPlatformObject platform in dirtyWallZone.Platforms)
			{
				int num = (platform.IsCeiling ? (-1) : platform.Height);
				if (num >= 0 && platform.gameObject.activeInHierarchy)
				{
					list.Add(num);
				}
				ZoneManager.Instance.DirtyPlatformMeshes.Add(platform);
			}
			foreach (ZoneSegment segment in dirtyWallZone.Segments)
			{
				if (!dictionary.ContainsKey(segment.Segment))
				{
					dictionary.Add(segment.Segment, new List<int>());
				}
				for (int i = 0; i < list.Count; i++)
				{
					dictionary[segment.Segment].Add(list[i]);
				}
			}
		}
		foreach (KeyValuePair<SegmentObject, List<int>> item in dictionary)
		{
			SegmentObject key = item.Key;
			SegmentWallObject segmentWallObject = key as SegmentWallObject;
			List<int> list2 = segmentWallObject.WallSectionHeights.Copy();
			segmentWallObject.WallSectionHeights.Clear();
			foreach (int item2 in item.Value)
			{
				if (!segmentWallObject.WallSectionHeights.Contains(item2))
				{
					segmentWallObject.WallSectionHeights.Add(item2);
				}
			}
			bool flag = list2.Count == segmentWallObject.WallSectionHeights.Count;
			if (flag)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					if (segmentWallObject.WallSectionHeights[j] != list2[j])
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				SegmentManager.Instance.DirtyVerticalSections.Add(key);
			}
		}
		ZoneManager.Instance.DirtyWallZones.Clear();
	}
}
