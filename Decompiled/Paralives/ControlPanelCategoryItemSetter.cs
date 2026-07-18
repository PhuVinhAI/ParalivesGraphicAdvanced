using Setting;

public class ControlPanelCategoryItemSetter : SetterAdHoc
{
	public ControlPanelCategoryItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCategoryName(string categoryName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CategoryName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(categoryName);
	}

	public void SetIconTextureGUID(ulong iconTextureGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IconTextureGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(iconTextureGUID);
	}

	public SettingItemSetter Items_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(SettingItem[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(SettingItem), index, guid));
		return new SettingItemSetter
		{
			Setter = Setter
		};
	}

	public void Items_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(SettingItem[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Items_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(SettingItem[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
