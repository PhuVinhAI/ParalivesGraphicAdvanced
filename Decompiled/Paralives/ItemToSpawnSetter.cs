public class ItemToSpawnSetter : SetterAdHoc
{
	public ItemToSpawnSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetItemGUID(ulong itemGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemGUID);
	}

	public void SetRarity(ulong rarity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rarity", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(rarity);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}
}
