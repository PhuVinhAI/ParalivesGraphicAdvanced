using Setting;

public class ParaExtractTransformConstraintSetter : SetterAdHoc
{
	public ConstraintLocatorSetter OffsetReferenceBodyTarget
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OffsetReferenceBodyTarget", typeof(ConstraintLocator), -1, 0uL));
			return new ConstraintLocatorSetter
			{
				Setter = Setter
			};
		}
	}

	public ConstraintLocatorSetter OffsetCurrentTarget
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OffsetCurrentTarget", typeof(ConstraintLocator), -1, 0uL));
			return new ConstraintLocatorSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaExtractTransformConstraintSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetBoneName(string boneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(boneName);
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
