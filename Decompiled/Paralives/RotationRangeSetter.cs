public class RotationRangeSetter : SetterAdHoc
{
	public RotationRangeSetter Reset()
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

	public void SetMinAngle(float minAngle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinAngle", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minAngle);
	}

	public void SetMaxAngle(float maxAngle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxAngle", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maxAngle);
	}
}
