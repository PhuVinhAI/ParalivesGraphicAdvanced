public class CatalogueItemMeshPartSetter : SetterAdHoc
{
	public CatalogueItemMeshPartSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetMeshReferenceIndex(int meshReferenceIndex)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshReferenceIndex", typeof(int), -1, 0uL));
		Setter.SetFieldValue(meshReferenceIndex);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetIconOverrideGUID(ulong iconOverrideGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IconOverrideGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(iconOverrideGUID);
	}

	public void SetAlternateMeshGroup(ulong alternateMeshGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlternateMeshGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(alternateMeshGroup);
	}

	public void SetUsesIndexOfAnotherMeshGroup(bool usesIndexOfAnotherMeshGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesIndexOfAnotherMeshGroup", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesIndexOfAnotherMeshGroup);
	}

	public void SetIndexOfAnotherMeshGroup(int indexOfAnotherMeshGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IndexOfAnotherMeshGroup", typeof(int), -1, 0uL));
		Setter.SetFieldValue(indexOfAnotherMeshGroup);
	}
}
