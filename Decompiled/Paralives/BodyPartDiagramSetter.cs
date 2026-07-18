using Setting;

public class BodyPartDiagramSetter : SetterAdHoc
{
	public BodyPartDiagramSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDiagramTexture(ulong diagramTexture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DiagramTexture", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(diagramTexture);
	}

	public void SetCharacterCreatorTag(ulong characterCreatorTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterCreatorTag);
	}

	public DiagramHandleSetter Handles_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Handles", typeof(DiagramHandle[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Handles", typeof(DiagramHandle), index, guid));
		return new DiagramHandleSetter
		{
			Setter = Setter
		};
	}

	public void Handles_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Handles", typeof(DiagramHandle[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Handles_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Handles", typeof(DiagramHandle[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultSelectedIndexInDropdown(int defaultSelectedIndexInDropdown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultSelectedIndexInDropdown", typeof(int), -1, 0uL));
		Setter.SetFieldValue(defaultSelectedIndexInDropdown);
	}
}
