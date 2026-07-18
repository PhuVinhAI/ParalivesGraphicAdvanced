using System.Collections.Generic;
using Setting;
using UnityEngine;

public class WallHeightManager : MonoBehaviour
{
	public Dictionary<(ulong lotGUID, int clusterID), Dictionary<int, int>> WallHeights;

	public Dictionary<(ulong lotGUID, int clusterID), (int lowestLayer, int wallHeight)> PlacedOnHeights;

	private Wall wallSetting;

	public static WallHeightManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		Reset();
		wallSetting = Settings.Get<Wall>();
	}

	private void Update()
	{
		wallSetting = Settings.Get<Wall>();
	}

	public void Reset()
	{
		WallHeights = new Dictionary<(ulong, int), Dictionary<int, int>>();
		PlacedOnHeights = new Dictionary<(ulong, int), (int, int)>();
	}

	public void SetWallHeight(ulong lotGUID, int clusterID, int layer, int height)
	{
		if (layer != -1)
		{
			height = Mathf.Clamp(height, wallSetting.MinHeightSteps, wallSetting.MaxHeightSteps);
		}
		if (!WallHeights.ContainsKey((lotGUID, clusterID)))
		{
			WallHeights[(lotGUID, clusterID)] = new Dictionary<int, int>();
		}
		WallHeights[(lotGUID, clusterID)][layer] = height;
	}

	public void SetPlacedOnHeight(ulong lotGUID, int clusterID, int layer, int height)
	{
		if (!PlacedOnHeights.ContainsKey((lotGUID, clusterID)))
		{
			PlacedOnHeights.Add((lotGUID, clusterID), (layer, 0));
		}
		if (PlacedOnHeights[(lotGUID, clusterID)].lowestLayer >= layer)
		{
			PlacedOnHeights[(lotGUID, clusterID)] = (layer, height);
		}
	}

	public float GetLowestPlacedOnHeight(ulong lotGUID)
	{
		float num = float.MaxValue;
		bool flag = false;
		foreach (KeyValuePair<(ulong, int), (int, int)> placedOnHeight in PlacedOnHeights)
		{
			if (placedOnHeight.Key.Item1 == lotGUID)
			{
				flag = true;
				int item = placedOnHeight.Value.Item2;
				if ((float)item * wallSetting.StepHeight < num)
				{
					num = (float)item * wallSetting.StepHeight;
				}
			}
		}
		if (!flag)
		{
			return 0f;
		}
		return num;
	}

	public int GetPlacedOnHeight(ulong lotGUID, int clusterID)
	{
		if (PlacedOnHeights.ContainsKey((lotGUID, clusterID)))
		{
			return PlacedOnHeights[(lotGUID, clusterID)].wallHeight;
		}
		return 0;
	}

	public int GetPlacedOnHeight(ulong lotGUID)
	{
		foreach (KeyValuePair<(ulong, int), (int, int)> placedOnHeight in PlacedOnHeights)
		{
			if (placedOnHeight.Key.Item1 == lotGUID)
			{
				return placedOnHeight.Value.Item2;
			}
		}
		return 0;
	}

	public int GetWallHeight(ulong lotGUID, int clusterID, int layer)
	{
		if (WallHeights.ContainsKey((lotGUID, clusterID)) && WallHeights[(lotGUID, clusterID)].ContainsKey(layer))
		{
			return WallHeights[(lotGUID, clusterID)][layer];
		}
		return wallSetting.DefaultWallHeightSteps;
	}

	public void RemoveWallHeight(ulong lotGUID, int clusterID, int layer)
	{
		if (WallHeights.ContainsKey((lotGUID, clusterID)) && WallHeights[(lotGUID, clusterID)].ContainsKey(layer))
		{
			WallHeights.Remove((lotGUID, clusterID));
		}
	}

	public int GetFloorHeight(ulong lotGUID, int clusterID, int layer)
	{
		int num = GetPlacedOnHeight(lotGUID, clusterID);
		for (int i = 0; i < layer; i++)
		{
			num = ((!WallHeights.ContainsKey((lotGUID, clusterID)) || !WallHeights[(lotGUID, clusterID)].ContainsKey(i)) ? (num + wallSetting.DefaultWallHeightSteps) : (num + WallHeights[(lotGUID, clusterID)][i]));
		}
		return num;
	}

	public int GetFloorHeight(ulong lotGUID, int layer)
	{
		int num = GetPlacedOnHeight(lotGUID);
		for (int i = 0; i < layer; i++)
		{
			bool flag = false;
			foreach (KeyValuePair<(ulong, int), Dictionary<int, int>> wallHeight in WallHeights)
			{
				if (wallHeight.Key.Item1 == lotGUID && wallHeight.Value.ContainsKey(i))
				{
					flag = true;
					num += wallHeight.Value[i];
					break;
				}
			}
			if (!flag)
			{
				num += wallSetting.DefaultWallHeightSteps;
			}
		}
		return num;
	}

	public bool LotHasLayers(ulong lotGUID)
	{
		foreach (KeyValuePair<(ulong, int), Dictionary<int, int>> wallHeight in WallHeights)
		{
			if (wallHeight.Key.Item1 == lotGUID)
			{
				return true;
			}
		}
		return false;
	}

	public float GetFloorWorldY(ulong lotGUID, int layer)
	{
		return (float)GetFloorHeight(lotGUID, layer) * wallSetting.StepHeight;
	}

	public float GetFloorWorldY(ulong lotGUID, int clusterID, int layer)
	{
		return (float)GetFloorHeight(lotGUID, clusterID, layer) * wallSetting.StepHeight;
	}

	public bool CanMergeClusters(ulong lotGUID1, int cluster1, ulong lotGUID2, int cluster2)
	{
		if (!WallHeights.ContainsKey((lotGUID1, cluster1)) || !WallHeights.ContainsKey((lotGUID2, cluster2)))
		{
			return true;
		}
		if (PlacedOnHeights.ContainsKey((lotGUID1, cluster1)) && PlacedOnHeights.ContainsKey((lotGUID2, cluster2)))
		{
			(int, int) tuple = PlacedOnHeights[(lotGUID1, cluster1)];
			(int, int) tuple2 = PlacedOnHeights[(lotGUID2, cluster2)];
			if (tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2)
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, int> item in WallHeights[(lotGUID1, cluster1)])
		{
			if (WallHeights[(lotGUID2, cluster2)].ContainsKey(item.Key) && WallHeights[(lotGUID2, cluster2)][item.Key] != item.Value)
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, int> item2 in WallHeights[(lotGUID2, cluster2)])
		{
			if (WallHeights[(lotGUID1, cluster1)].ContainsKey(item2.Key) && WallHeights[(lotGUID1, cluster1)][item2.Key] != item2.Value)
			{
				return false;
			}
		}
		return true;
	}
}
