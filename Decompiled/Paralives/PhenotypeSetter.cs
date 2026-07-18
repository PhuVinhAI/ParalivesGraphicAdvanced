using Setting;

public class PhenotypeSetter : SetterAdHoc
{
	public PhenotypeSetter Reset()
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

	public ColorAndGuidSetter ExtraColorsForAlgorithm_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraColorsForAlgorithm", typeof(ColorAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraColorsForAlgorithm", typeof(ColorAndGuid), index, guid));
		return new ColorAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ExtraColorsForAlgorithm_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraColorsForAlgorithm", typeof(ColorAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ExtraColorsForAlgorithm_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraColorsForAlgorithm", typeof(ColorAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetEquipmentTag(ulong equipmentTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(equipmentTag);
	}

	public void SetIsPresent(bool isPresent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsPresent", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isPresent);
	}

	public void SetIsGenetic(bool isGenetic)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGenetic", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGenetic);
	}

	public UsedAlleleSetter UsedAlleles_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsedAlleles", typeof(UsedAllele[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsedAlleles", typeof(UsedAllele), index, guid));
		return new UsedAlleleSetter
		{
			Setter = Setter
		};
	}

	public void UsedAlleles_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsedAlleles", typeof(UsedAllele[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void UsedAlleles_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsedAlleles", typeof(UsedAllele[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
