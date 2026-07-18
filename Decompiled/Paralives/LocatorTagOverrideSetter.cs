using Setting;

public class LocatorTagOverrideSetter : SetterAdHoc
{
	public ConstraintLocatorSetter OriginalLocator
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OriginalLocator", typeof(ConstraintLocator), -1, 0uL));
			return new ConstraintLocatorSetter
			{
				Setter = Setter
			};
		}
	}

	public ConstraintLocatorSetter OverrideLocator
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLocator", typeof(ConstraintLocator), -1, 0uL));
			return new ConstraintLocatorSetter
			{
				Setter = Setter
			};
		}
	}

	public LocatorTagOverrideSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}
}
