namespace Setting;

[GenerateSettingAPI]
public class ItemSpawnerGroups : SettingBase
{
	public ItemSpawnerGroup[] AllItemSpawnerGroups;

	public ItemSpawnerRarityLevel[] AllItemSpawnerRarityLevels;

	private void SetItemNames()
	{
		Items items = Settings.Get<Items>();
		if (AllItemSpawnerGroups == null)
		{
			return;
		}
		ItemSpawnerGroup[] allItemSpawnerGroups = AllItemSpawnerGroups;
		foreach (ItemSpawnerGroup itemSpawnerGroup in allItemSpawnerGroups)
		{
			if (itemSpawnerGroup.ItemsToSpawn == null)
			{
				continue;
			}
			ItemToSpawn[] itemsToSpawn = itemSpawnerGroup.ItemsToSpawn;
			foreach (ItemToSpawn itemToSpawn in itemsToSpawn)
			{
				CatalogueItem itemByGUID = items.GetItemByGUID(itemToSpawn.ItemGUID);
				if (itemByGUID == null)
				{
					itemToSpawn.DisplayName = "NULL";
				}
				else
				{
					itemToSpawn.DisplayName = itemByGUID.DisplayName;
				}
			}
		}
	}

	public override void Start()
	{
		SetItemNames();
	}

	public override void UpdateWhenDirty()
	{
		SetItemNames();
	}

	public ItemSpawnerGroup GetSpawnerGroupByGUID(ulong guid)
	{
		ItemSpawnerGroup[] allItemSpawnerGroups = AllItemSpawnerGroups;
		foreach (ItemSpawnerGroup itemSpawnerGroup in allItemSpawnerGroups)
		{
			if (itemSpawnerGroup.GUID == guid)
			{
				return itemSpawnerGroup;
			}
		}
		return null;
	}

	public int GetSpawnerWeightByGUID(ulong guid)
	{
		ItemSpawnerRarityLevel[] allItemSpawnerRarityLevels = AllItemSpawnerRarityLevels;
		foreach (ItemSpawnerRarityLevel itemSpawnerRarityLevel in allItemSpawnerRarityLevels)
		{
			if (itemSpawnerRarityLevel.GUID == guid)
			{
				return itemSpawnerRarityLevel.Weight;
			}
		}
		return 0;
	}
}
