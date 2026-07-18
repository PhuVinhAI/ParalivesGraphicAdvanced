public class OutfitTypeSetter : SetterAdHoc
{
	public OutfitTypeSetter Reset()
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

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public void SetCharacterRequirement(ulong characterRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterRequirement);
	}

	public UlongAndGuidSetter Tags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Tags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Tags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
