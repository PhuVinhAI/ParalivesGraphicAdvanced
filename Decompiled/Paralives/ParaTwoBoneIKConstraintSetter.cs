using Setting;

public class ParaTwoBoneIKConstraintSetter : SetterAdHoc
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

	public ConstraintLocatorSetter HintLocator
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HintLocator", typeof(ConstraintLocator), -1, 0uL));
			return new ConstraintLocatorSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaTwoBoneIKConstraintSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetRootBoneName(string rootBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RootBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(rootBoneName);
	}

	public void SetMidBoneName(string midBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MidBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(midBoneName);
	}

	public void SetTipBoneName(string tipBoneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TipBoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(tipBoneName);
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

	public void SetTargetPositionWeight(float targetPositionWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetPositionWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(targetPositionWeight);
	}

	public void SetTargetRotationWeight(float targetRotationWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetRotationWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(targetRotationWeight);
	}

	public void SetHintWeight(float hintWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HintWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(hintWeight);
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
