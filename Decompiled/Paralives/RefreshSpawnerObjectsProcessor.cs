using System.Collections.Generic;

public class RefreshSpawnerObjectsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.ItemSpawnerGroup == 0L)
		{
			return _errorResult;
		}
		Dictionary<ulong, List<ItemObjectRoot>> spawnersBySpawnGroup = ItemManager.Instance.SpawnersBySpawnGroup;
		if (spawnersBySpawnGroup.ContainsKey(outcome.ItemSpawnerGroup))
		{
			return _normalResult;
		}
		foreach (ItemObjectSpawner spawnerObject in ItemManager.Instance.SpawnerObjects)
		{
			ItemObjectRoot root = spawnerObject.Item.Root;
			if (root.ItemSpawnerGroupGUID == outcome.ItemSpawnerGroup)
			{
				if (!spawnersBySpawnGroup.ContainsKey(outcome.ItemSpawnerGroup))
				{
					spawnersBySpawnGroup.Add(outcome.ItemSpawnerGroup, new List<ItemObjectRoot>());
				}
				spawnersBySpawnGroup[outcome.ItemSpawnerGroup].Add(root);
			}
		}
		foreach (ItemObjectSpawner spawnerObject2 in ItemManager.Instance.SpawnerObjects)
		{
			ItemManager.Instance.DirtySpawnerObjects.Add(spawnerObject2);
		}
		return _normalResult;
	}
}
