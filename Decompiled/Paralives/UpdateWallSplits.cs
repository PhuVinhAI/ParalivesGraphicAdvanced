using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateWallSplits : ParaSystemBase
{
	public override void Update()
	{
		if (SegmentManager.Instance.DirtyVerticalSections.Count == 0)
		{
			return;
		}
		Settings.Get<Wall>();
		List<int> list = new List<int>();
		foreach (SegmentObject dirtyVerticalSection in SegmentManager.Instance.DirtyVerticalSections)
		{
			SegmentWallObject segmentWallObject = dirtyVerticalSection as SegmentWallObject;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			List<int> list2 = new List<int>();
			List<SegmentWallSectionObject> list3 = new List<SegmentWallSectionObject>();
			int height = segmentWallObject.Height;
			list2.Add(0);
			for (int i = 0; i < segmentWallObject.WallSectionHeights.Count; i++)
			{
				if (segmentWallObject.WallSectionHeights[i] != 0)
				{
					list2.Add(segmentWallObject.WallSectionHeights[i]);
				}
			}
			List<SegmentWallSectionObject> list4 = new List<SegmentWallSectionObject>();
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (!(wallSection == null) && !(wallSection.gameObject == null) && (wallSection.WasManuallySplit || HasConnectedZoneWithPlatform(segmentWallObject, wallSection.StartHeight, wallSection.EndHeight)) && (wallSection.DisabledByUser || wallSection.gameObject.activeInHierarchy))
				{
					list2.Add(wallSection.StartHeight);
				}
			}
			list2.Sort();
			for (int j = 0; j < list2.Count; j++)
			{
				int num = list2[j];
				int num2 = ((j == list2.Count - 1) ? height : list2[j + 1]);
				if (num != num2)
				{
					dictionary[num] = num2;
				}
			}
			bool flag = true;
			foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
			{
				flag = wallSection2.DisabledByUser || flag;
				list3.Add(wallSection2);
				ItemManager.Instance.DirtyItemOnWall.AddRange(wallSection2.ItemsOnThis);
				if (!dictionary.ContainsKey(wallSection2.StartHeight) || dictionary[wallSection2.StartHeight] != wallSection2.EndHeight)
				{
					Object.Destroy(wallSection2.gameObject);
					continue;
				}
				dictionary.Remove(wallSection2.StartHeight);
				list4.Add(wallSection2);
			}
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				int key = item.Key;
				int value = item.Value;
				Color[] sectionColorsA = new Color[1] { Color.white };
				Color[] sectionColorsB = new Color[1] { Color.white };
				ulong surfaceGUIDA = 0uL;
				ulong surfaceGUIDB = 0uL;
				bool isDisabled = flag;
				bool isFence = false;
				ulong fenceGUID = 0uL;
				Color[] fenceColors = new Color[1] { Color.white };
				List<MoldingData> list5 = new List<MoldingData>();
				foreach (SegmentWallSectionObject item2 in list3)
				{
					SegmentWallSectionObject segmentWallSectionObject = item2;
					if (key != segmentWallSectionObject.StartHeight && value != segmentWallSectionObject.EndHeight)
					{
						continue;
					}
					sectionColorsA = segmentWallSectionObject.ColorsSideA;
					sectionColorsB = segmentWallSectionObject.ColorsSideB;
					surfaceGUIDA = segmentWallSectionObject.SurfaceSideAGUID;
					surfaceGUIDB = segmentWallSectionObject.SurfaceSideBGUID;
					isFence = segmentWallSectionObject.IsFence;
					fenceGUID = segmentWallSectionObject.FenceGUID;
					fenceColors = segmentWallSectionObject.FenceColors;
					isDisabled = !item2.gameObject.activeInHierarchy || item2.DisabledByUser;
					if (list3.Count < dictionary.Count && key == item2.StartHeight)
					{
						isDisabled = false;
					}
					foreach (MoldingObject molding in item2.Moldings)
					{
						if (!list5.Contains(molding.Data))
						{
							Settings.Get<Moldings>().GetMoldingByGUID(molding.Data.MoldingSettingGUID);
							list5.Add(molding.Data);
							list5.Add(molding.Data);
							MoldingManager.Instance.DestroyMolding(molding);
						}
					}
				}
				SegmentWallSectionObject segmentWallSectionObject2 = SegmentManager.Instance.CreateWallSection(segmentWallObject, key, value, segmentWallObject.Layer, sectionColorsA, sectionColorsB, surfaceGUIDA, surfaceGUIDB, isDisabled);
				if (value == height)
				{
					segmentWallSectionObject2.IsFence = isFence;
					segmentWallSectionObject2.FenceGUID = fenceGUID;
					segmentWallSectionObject2.FenceColors = fenceColors;
				}
				list4.Add(segmentWallSectionObject2);
				for (int k = 0; k < list5.Count; k++)
				{
					MoldingManager.Instance.CreateMolding(segmentWallSectionObject2, list5[k]);
				}
			}
			list4.Sort((SegmentWallSectionObject a, SegmentWallSectionObject b) => a.StartHeight.CompareTo(b.StartHeight));
			segmentWallObject.WallSections.Clear();
			segmentWallObject.WallSections = list4;
			SegmentManager.Instance.DirtyMeshes.AddUnique(dirtyVerticalSection);
			list.Add(segmentWallObject.Cluster);
			ItemManager.Instance.CheckStairs(ItemManager.Instance.GetItemsInOwnLots(), dirtyVerticalSection);
		}
		foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
		{
			if (zonesInOwnLot.IsGlobal || zonesInOwnLot.SegmentType != SegmentTypes.Wall || !list.Contains(zonesInOwnLot.Cluster))
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (zonesInOwnLot as ZoneWallObject).Platforms)
			{
				foreach (ItemObjectRoot itemsOnThi in platform.ItemsOnThis)
				{
					List<Object> children = itemsOnThi.GetChildren<ItemObjectFitToRoomHeight>();
					if (children.Count > 0)
					{
						ItemManager.Instance.DirtyFitToRooms.AddUnique((ItemObjectFitToRoomHeight)children[0]);
					}
				}
			}
		}
		SegmentManager.Instance.DirtyVerticalSections.Clear();
	}

	private bool HasConnectedZoneWithPlatform(SegmentWallObject wall, int startHeight, int endHeight)
	{
		List<ZoneObject> zonesInOwnLots = ZoneManager.Instance.GetZonesInOwnLots();
		int num = 0;
		foreach (ZoneObject item in zonesInOwnLots)
		{
			if (item.IsGlobal || item.SegmentType != SegmentTypes.Wall || item.Cluster != wall.Cluster)
			{
				continue;
			}
			foreach (ZoneSegment segment in item.Segments)
			{
				if (segment.Segment == wall)
				{
					num++;
					break;
				}
			}
		}
		if (num <= 1)
		{
			return false;
		}
		foreach (ZoneObject item2 in zonesInOwnLots)
		{
			if (item2.IsGlobal || item2.SegmentType != SegmentTypes.Wall || item2.Cluster != wall.Cluster)
			{
				continue;
			}
			bool flag = false;
			foreach (ZoneSegment segment2 in item2.Segments)
			{
				if (segment2.Segment == wall)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (item2 as ZoneWallObject).Platforms)
			{
				if (platform.gameObject.activeInHierarchy)
				{
					if (platform.Height == startHeight && startHeight != 0)
					{
						return true;
					}
					if (platform.Height == endHeight && endHeight != wall.Height)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
