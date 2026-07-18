using Setting;

public class ParaChainIKConstraintSetter : SetterAdHoc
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

	public ParaChainIKConstraintSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetTipBoneName(string tipBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TipBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(tipBoneName);
	}

	public void SetRootBoneName(string rootBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RootBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(rootBoneName);
	}

	public void SetMaintainTargetPositionOffset(bool maintainTargetPositionOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaintainTargetPositionOffset", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(maintainTargetPositionOffset);
	}

	public void SetMaintainTargetRotationOffset(bool maintainTargetRotationOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaintainTargetRotationOffset", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(maintainTargetRotationOffset);
	}

	public void SetChainPositionWeight(float chainPositionWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChainPositionWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(chainPositionWeight);
	}

	public void SetTipRotationWeight(float tipRotationWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TipRotationWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(tipRotationWeight);
	}

	public void SetMaxIterations(int maxIterations)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxIterations", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxIterations);
	}

	public void SetTolerance(float tolerance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tolerance", typeof(float), -1, 0uL));
		Setter.SetFieldValue(tolerance);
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
