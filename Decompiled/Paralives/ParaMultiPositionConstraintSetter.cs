using Setting;
using Unity.Mathematics;

public class ParaMultiPositionConstraintSetter : SetterAdHoc
{
	public ParaMultiPositionConstraintSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetConstrainedBoneName(string constrainedBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstrainedBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(constrainedBoneName);
	}

	public void SetConstrainedAxes(bool3 constrainedAxes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstrainedAxes", typeof(bool3), -1, 0uL));
		Setter.SetFieldValue(constrainedAxes);
	}

	public ConstraintLocatorSetter SourceObjects_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SourceObjects", typeof(ConstraintLocator[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SourceObjects", typeof(ConstraintLocator), index, guid));
		return new ConstraintLocatorSetter
		{
			Setter = Setter
		};
	}

	public void SourceObjects_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SourceObjects", typeof(ConstraintLocator[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SourceObjects_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SourceObjects", typeof(ConstraintLocator[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetMaintainPositionOffset(bool maintainPositionOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaintainPositionOffset", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(maintainPositionOffset);
	}

	public void SetOffset(float3 offset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Offset", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(offset);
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

	public void SetWeight(float weight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Weight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(weight);
	}
}
