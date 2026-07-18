using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ResetItemSpawners : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.Day <= ParaTime.LastDay || !SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return;
		}
		ItemSpawnerGroups itemSpawnerGroups = Settings.Get<ItemSpawnerGroups>();
		ItemManager instance = ItemManager.Instance;
		ItemSpawnerGroup[] allItemSpawnerGroups = itemSpawnerGroups.AllItemSpawnerGroups;
		foreach (ItemSpawnerGroup itemSpawnerGroup in allItemSpawnerGroups)
		{
			if (itemSpawnerGroup.SpawnGroupType != ItemSpawnerGroupType.SpawnNumberOfItems)
			{
				continue;
			}
			Random.InitState((int)itemSpawnerGroup.GUID % int.MaxValue + ParaTime.Day);
			instance.SpawnersBySpawnGroup.Clear();
			foreach (ItemObjectSpawner spawnerObject in ItemManager.Instance.SpawnerObjects)
			{
				ItemObjectRoot root = spawnerObject.Item.Root;
				if (root.ItemSpawnerGroupGUID == itemSpawnerGroup.GUID)
				{
					if (!instance.SpawnersBySpawnGroup.ContainsKey(itemSpawnerGroup.GUID))
					{
						instance.SpawnersBySpawnGroup.Add(itemSpawnerGroup.GUID, new List<ItemObjectRoot>());
					}
					instance.SpawnersBySpawnGroup[itemSpawnerGroup.GUID].Add(root);
				}
			}
			if (instance.SpawnersBySpawnGroup.ContainsKey(itemSpawnerGroup.GUID))
			{
				while (instance.SpawnersBySpawnGroup[itemSpawnerGroup.GUID].Count > itemSpawnerGroup.NumberToSpawn)
				{
					instance.SpawnersBySpawnGroup[itemSpawnerGroup.GUID].RemoveAt(Random.Range(0, instance.SpawnersBySpawnGroup[itemSpawnerGroup.GUID].Count));
				}
			}
		}
		Random.InitState(ParaTime.DateTimeNowTicks);
		foreach (ItemObjectSpawner spawnerObject2 in ItemManager.Instance.SpawnerObjects)
		{
			if (spawnerObject2.SpawnedItem != null)
			{
				ItemManager.Instance.DestroyItem(spawnerObject2.SpawnedItem);
				spawnerObject2.SpawnedItem = null;
			}
			ItemManager.Instance.DirtySpawnerObjects.Add(spawnerObject2);
		}
		SavedGameManager.Instance.CurrentSavedGame.Data.SpawnersCollectedToday.Clear();
	}
}
