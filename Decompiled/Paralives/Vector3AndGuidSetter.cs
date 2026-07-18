using UnityEngine;

public class Vector3AndGuidSetter : SetterAdHoc
{
	public Vector3AndGuidSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(Vector3 value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
