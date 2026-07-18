using Setting;

public class DeformationRangeLimiterSetter : SetterAdHoc
{
	public DeformationRangeLimiterSetter Reset()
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

	public void SetCharacterModelGUID(ulong characterModelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModelGUID);
	}

	public RangeLimiterReferencedDeformationSetter RangeLimiterReferencedDeformations_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiterReferencedDeformations", typeof(RangeLimiterReferencedDeformation[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiterReferencedDeformations", typeof(RangeLimiterReferencedDeformation), index, guid));
		return new RangeLimiterReferencedDeformationSetter
		{
			Setter = Setter
		};
	}

	public void RangeLimiterReferencedDeformations_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiterReferencedDeformations", typeof(RangeLimiterReferencedDeformation[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RangeLimiterReferencedDeformations_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RangeLimiterReferencedDeformations", typeof(RangeLimiterReferencedDeformation[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
