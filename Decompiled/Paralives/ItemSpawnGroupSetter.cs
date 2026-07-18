using Setting;

public class ItemSpawnGroupSetter : SetterAdHoc
{
	public ItemSpawnGroupSetter Reset()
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

	public ItemSpawnGroupUnitSetter Items_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ItemSpawnGroupUnit[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ItemSpawnGroupUnit), index, guid));
		return new ItemSpawnGroupUnitSetter
		{
			Setter = Setter
		};
	}

	public void Items_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ItemSpawnGroupUnit[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Items_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ItemSpawnGroupUnit[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
