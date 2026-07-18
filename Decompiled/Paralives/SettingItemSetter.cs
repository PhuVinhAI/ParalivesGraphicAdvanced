using Setting;

public class SettingItemSetter : SetterAdHoc
{
	public SettingItemSetter Reset()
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

	public void SetIconTextureGUID(ulong iconTextureGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IconTextureGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(iconTextureGUID);
	}

	public SettingClassSetter ClassesToInclude_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ClassesToInclude", typeof(SettingClass[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ClassesToInclude", typeof(SettingClass), index, guid));
		return new SettingClassSetter
		{
			Setter = Setter
		};
	}

	public void ClassesToInclude_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ClassesToInclude", typeof(SettingClass[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ClassesToInclude_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ClassesToInclude", typeof(SettingClass[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
