using System.Collections.Generic;
using Setting;

public class ItemSpawnerGroupsSetter : SetterBase
{
	public ItemSpawnerGroupsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<ItemSpawnerGroups>();
		Type = typeof(ItemSpawnerGroups);
	}

	public ItemSpawnerGroupSetter AllItemSpawnerGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerGroups", typeof(ItemSpawnerGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerGroups", typeof(ItemSpawnerGroup), index, guid));
		return new ItemSpawnerGroupSetter
		{
			Setter = this
		};
	}

	public void AllItemSpawnerGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerGroups", typeof(ItemSpawnerGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllItemSpawnerGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerGroups", typeof(ItemSpawnerGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ItemSpawnerRarityLevelSetter AllItemSpawnerRarityLevels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerRarityLevels", typeof(ItemSpawnerRarityLevel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerRarityLevels", typeof(ItemSpawnerRarityLevel), index, guid));
		return new ItemSpawnerRarityLevelSetter
		{
			Setter = this
		};
	}

	public void AllItemSpawnerRarityLevels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerRarityLevels", typeof(ItemSpawnerRarityLevel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllItemSpawnerRarityLevels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllItemSpawnerRarityLevels", typeof(ItemSpawnerRarityLevel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ItemSpawnerGroupsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
