using Setting;
using Unity.Mathematics;

public class ParaMultiAimConstraintSetter : SetterAdHoc
{
	public ConstraintLocatorSetter TargetLocator
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetLocator", typeof(ConstraintLocator), -1, 0uL));
			return new ConstraintLocatorSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaMultiAimConstraintSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetConstrainedBoneName(string constrainedBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstrainedBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(constrainedBoneName);
	}

	public void SetAimAxis(ParaAxis aimAxis)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AimAxis", typeof(ParaAxis), -1, 0uL));
		Setter.SetFieldValue(aimAxis);
	}

	public void SetUpAxis(ParaAxis upAxis)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UpAxis", typeof(ParaAxis), -1, 0uL));
		Setter.SetFieldValue(upAxis);
	}

	public void SetWorldUpType(ParaWorldUpType worldUpType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WorldUpType", typeof(ParaWorldUpType), -1, 0uL));
		Setter.SetFieldValue(worldUpType);
	}

	public void SetWorldUpAxis(ParaAxis worldUpAxis)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WorldUpAxis", typeof(ParaAxis), -1, 0uL));
		Setter.SetFieldValue(worldUpAxis);
	}

	public void SetWorldUpObject(string worldUpObject)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WorldUpObject", typeof(string), -1, 0uL));
		Setter.SetFieldValue(worldUpObject);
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

	public void SetSourceObjectWeight(float sourceObjectWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SourceObjectWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(sourceObjectWeight);
	}

	public void SetMaintainRotationOffset(bool maintainRotationOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaintainRotationOffset", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(maintainRotationOffset);
	}

	public void SetOffset(float3 offset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Offset", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(offset);
	}

	public void SetConstrainedAxes(bool3 constrainedAxes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstrainedAxes", typeof(bool3), -1, 0uL));
		Setter.SetFieldValue(constrainedAxes);
	}

	public void SetMinLimit(int minLimit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinLimit", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minLimit);
	}

	public void SetMaxLimit(int maxLimit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxLimit", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxLimit);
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
