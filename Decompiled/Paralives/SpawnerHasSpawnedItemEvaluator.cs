using Setting;

public class SpawnerHasSpawnedItemEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.ItemSpawnerGroup == 0L)
		{
			return false;
		}
		foreach (ItemObjectSpawner spawnerObject in ItemManager.Instance.SpawnerObjects)
		{
			if (spawnerObject.Item.Root.ItemSpawnerGroupGUID == requirement.ItemSpawnerGroup && spawnerObject.SpawnedItem != null)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "...";
		if (requirement.ItemSpawnerGroup != 0L)
		{
			ItemSpawnerGroup spawnerGroupByGUID = Settings.Get<ItemSpawnerGroups>().GetSpawnerGroupByGUID(requirement.ItemSpawnerGroup);
			text = ((spawnerGroupByGUID != null) ? spawnerGroupByGUID.DisplayName : "NULL");
		}
		return "At least one spawner of type [" + text + "] has an item spawned";
	}
}
