using Setting;

public class SwatchSetter : SetterAdHoc
{
	public SwatchSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCustomModGUID(ulong customModGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomModGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(customModGUID);
	}

	public SwatchColorSetter SwatchColors_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchColors", typeof(SwatchColor[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchColors", typeof(SwatchColor), index, guid));
		return new SwatchColorSetter
		{
			Setter = Setter
		};
	}

	public void SwatchColors_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchColors", typeof(SwatchColor[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SwatchColors_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchColors", typeof(SwatchColor[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSwatchGroup(ulong swatchGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchGroup);
	}

	public void SetPattern(ulong pattern)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Pattern", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(pattern);
	}

	public void SetPhenotype(ulong phenotype)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Phenotype", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(phenotype);
	}

	public void SetUserCreated(bool userCreated)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UserCreated", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(userCreated);
	}
}
