public class RemoveSpawnedItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null || itemRoot.SpawnedBy == null)
		{
			return _errorResult;
		}
		SavedGameManager.Instance.CurrentSavedGame.Data.SpawnersCollectedToday.Add(itemRoot.SpawnedBy.InstanceID);
		ItemManager.Instance.DirtySpawnerObjects.AddRange(ItemManager.Instance.SpawnerObjects);
		return _normalResult;
	}
}
