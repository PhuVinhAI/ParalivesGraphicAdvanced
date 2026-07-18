using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SpawnItemOnItemSpawners : ParaSystemBase
{
	private ContextData _contextData;

	private OutcomeData _outcomeData;

	private List<ulong> _spawnedGroups = new List<ulong>();

	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		if (instance.DirtySpawnerObjects.Count == 0 || instance.DirtyItemOnTerrain.Count > 0 || instance.ItemOnTerrainInitialize.Count > 0)
		{
			return;
		}
		AssetSavedGameData data = SavedGameManager.Instance.CurrentSavedGame.Data;
		ItemSpawnerGroups itemSpawnerGroups = Settings.Get<ItemSpawnerGroups>();
		ItemStates itemStateSettings = Settings.Get<ItemStates>();
		Surfaces surfacesSettings = Settings.Get<Surfaces>();
		ItemAutoTiling autoTilingSettings = Settings.Get<ItemAutoTiling>();
		Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
		_spawnedGroups.Clear();
		foreach (ItemObjectSpawner dirtySpawnerObject in instance.DirtySpawnerObjects)
		{
			ItemObjectRoot root = dirtySpawnerObject.Item.Root;
			if (root.ItemSpawnerGroupGUID == 0L)
			{
				continue;
			}
			int instanceID = root.InstanceID;
			if (dirtySpawnerObject.SpawnedItem != null && data.SpawnersCollectedToday.Contains(instanceID))
			{
				instance.DestroyItem(dirtySpawnerObject.SpawnedItem);
			}
			else
			{
				if (dirtySpawnerObject.SpawnedItem != null || data.SpawnersCollectedToday.Contains(instanceID))
				{
					continue;
				}
				ItemSpawnerGroup spawnerGroupByGUID = itemSpawnerGroups.GetSpawnerGroupByGUID(root.ItemSpawnerGroupGUID);
				if (spawnerGroupByGUID == null || spawnerGroupByGUID.ItemsToSpawn == null || spawnerGroupByGUID.ItemsToSpawn.Length == 0)
				{
					continue;
				}
				Random.InitState(instanceID + ParaTime.Day);
				if ((spawnerGroupByGUID.SpawnGroupType == ItemSpawnerGroupType.Modulo && spawnerGroupByGUID.Modulo > 1 && (instanceID + Random.Range(0, 1000)) % spawnerGroupByGUID.Modulo != 0) || (spawnerGroupByGUID.SpawnGroupType == ItemSpawnerGroupType.SpawnNumberOfItems && (!instance.SpawnersBySpawnGroup.ContainsKey(spawnerGroupByGUID.GUID) || !instance.SpawnersBySpawnGroup[spawnerGroupByGUID.GUID].Contains(root))))
				{
					continue;
				}
				_contextData.ItemReference = root;
				if (spawnerGroupByGUID.ContextRequirements != null && !ContextEvaluationManager.Instance.Evaluate(spawnerGroupByGUID.ContextRequirements, _contextData))
				{
					continue;
				}
				if (spawnerGroupByGUID.ItemToSpawnIfSpawnerIsOccupied != 0L)
				{
					dirtySpawnerObject.SpawnedItem = instance.SpawnItemGeneric(spawnerGroupByGUID.ItemToSpawnIfSpawnerIsOccupied, 0uL);
				}
				else
				{
					ulong itemToSpawn = instance.GetItemToSpawn(spawnerGroupByGUID.GUID);
					if (itemToSpawn == 0L)
					{
						continue;
					}
					dirtySpawnerObject.SpawnedItem = instance.SpawnItemGeneric(itemToSpawn, 0uL);
				}
				if (dirtySpawnerObject.SpawnedItem == null)
				{
					continue;
				}
				dirtySpawnerObject.SpawnedItem.InstanceID = InstanceIDManager.Get();
				dirtySpawnerObject.SpawnedItem.transform.position = (dirtySpawnerObject.SpawnedItem.CubeTransform.LocalPosition = dirtySpawnerObject.transform.position);
				dirtySpawnerObject.SpawnedItem.transform.localEulerAngles = (dirtySpawnerObject.SpawnedItem.CubeTransform.LocalRotation = dirtySpawnerObject.transform.localEulerAngles);
				dirtySpawnerObject.SpawnedItem.SpawnedBy = root;
				dirtySpawnerObject.SpawnedItem.LotPlacedOnGUID = root.LotPlacedOnGUID;
				dirtySpawnerObject.SpawnedItem.Layer = root.Layer;
				dirtySpawnerObject.SpawnedItem.PlacedOnTerrain = root.PlacedOnTerrain;
				dirtySpawnerObject.SpawnedItem.PathfindingImpact = PathfindingImpact.None;
				dirtySpawnerObject.SpawnedItem.ItemOffset = root.ItemOffset;
				List<Object> children = dirtySpawnerObject.SpawnedItem.GetChildren<ItemMeshReference>();
				if (children != null)
				{
					foreach (ItemMeshReference item in children)
					{
						instance.UpdateItemMaterial(item, itemStateSettings, surfacesSettings, autoTilingSettings, player);
					}
				}
				foreach (ulong key in dirtySpawnerObject.SpawnedItem.StateValues.Keys)
				{
					instance.DirtyStates.AddUnique((dirtySpawnerObject.SpawnedItem, key, ItemStateEvent.OnEnter, 0f, true, true));
				}
				if (spawnerGroupByGUID.OutcomesWhenSpawned != null && !_spawnedGroups.Contains(spawnerGroupByGUID.GUID))
				{
					Outcome[] outcomesWhenSpawned = spawnerGroupByGUID.OutcomesWhenSpawned;
					foreach (Outcome outcome in outcomesWhenSpawned)
					{
						OutcomeManager.Instance.ProcessOutcome(outcome, _outcomeData);
					}
					_spawnedGroups.Add(spawnerGroupByGUID.GUID);
				}
			}
		}
		Random.InitState(ParaTime.DateTimeNowTicks);
		instance.DirtySpawnerObjects.Clear();
	}
}
