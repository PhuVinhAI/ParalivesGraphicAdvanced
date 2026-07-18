using Setting;

public class ItemSpawnerGroupSetter : SetterAdHoc
{
	public ItemSpawnerGroupSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public ItemToSpawnSetter ItemsToSpawn_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsToSpawn", typeof(ItemToSpawn[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsToSpawn", typeof(ItemToSpawn), index, guid));
		return new ItemToSpawnSetter
		{
			Setter = Setter
		};
	}

	public void ItemsToSpawn_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsToSpawn", typeof(ItemToSpawn[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ItemsToSpawn_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsToSpawn", typeof(ItemToSpawn[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetItemToSpawnIfSpawnerIsOccupied(ulong itemToSpawnIfSpawnerIsOccupied)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemToSpawnIfSpawnerIsOccupied", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemToSpawnIfSpawnerIsOccupied);
	}

	public void SetHasRebate(bool hasRebate)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasRebate", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasRebate);
	}

	public void SetRebateRatio(float rebateRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RebateRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(rebateRatio);
	}

	public void SetSpawnGroupType(ItemSpawnerGroupType spawnGroupType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpawnGroupType", typeof(ItemSpawnerGroupType), -1, 0uL));
		Setter.SetFieldValue(spawnGroupType);
	}

	public void SetModulo(int modulo)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Modulo", typeof(int), -1, 0uL));
		Setter.SetFieldValue(modulo);
	}

	public void SetNumberToSpawn(int numberToSpawn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberToSpawn", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberToSpawn);
	}

	public ContextRequirementSetter ContextRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ContextRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ContextRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetInteractionGroup(ulong interactionGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionGroup);
	}

	public OutcomeSetter OutcomesWhenSpawned_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenSpawned", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenSpawned", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesWhenSpawned_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenSpawned", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesWhenSpawned_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesWhenSpawned", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
