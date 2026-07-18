using Unity.Mathematics;

public class CompanySetter : SetterAdHoc
{
	public CompanySetter Reset()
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

	public UlongAndGuidSetter CompanyTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompanyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompanyTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void CompanyTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompanyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void CompanyTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompanyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetNumberOfOffersToRandomizeRange(int2 numberOfOffersToRandomizeRange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfOffersToRandomizeRange", typeof(int2), -1, 0uL));
		Setter.SetFieldValue(numberOfOffersToRandomizeRange);
	}

	public void SetIsRabbitHole(bool isRabbitHole)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsRabbitHole", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isRabbitHole);
	}
}
