public class SettingClassSetter : SetterAdHoc
{
	public SettingClassSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetClassName(string className)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ClassName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(className);
	}

	public StringAndGuidSetter FieldsToExclude_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FieldsToExclude", typeof(StringAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FieldsToExclude", typeof(StringAndGuid), index, guid));
		return new StringAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void FieldsToExclude_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FieldsToExclude", typeof(StringAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void FieldsToExclude_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FieldsToExclude", typeof(StringAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
